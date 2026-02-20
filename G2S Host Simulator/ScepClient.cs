using System;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;

// Bibliography:
//  Cisco SCEP protocol:    http://www.cisco.com/c/en/us/support/docs/security-vpn/public-key-infrastructure-pki/116167-technote-scep-00.html
//  IETF SCEP protocol:     https://tools.ietf.org/html/draft-nourse-scep-23
//  PKCS#7 using .NET:      https://msdn.microsoft.com/en-us/library/ms180961%28v=vs.80%29.aspx
//  DER encoding:           https://msdn.microsoft.com/en-us/library/windows/desktop/bb648640%28v=vs.85%29.aspx
//  ASN.1 Type System:      https://msdn.microsoft.com/en-us/library/windows/desktop/bb540789%28v=vs.85%29.aspx

// ScepOids:
//     * 1.2.840.113549.1.7.6 = data
//     * 1.2.840.113549.1.7.1 = digestedData
//     * 1.2.840.113549.1.7.5 = encryptedData
//     * 1.2.840.113549.1.7.6 = envelopedData
//     * 1.2.840.113549.1.7.3 = hashedData
//     * 1.2.840.113549.1.7.5 = signedAndEnvelopedData
//     * 1.2.840.113549.1.7.4 = signedData
// Source: https://msdn.microsoft.com/en-us/library/2cfes5ff.aspx

// Configuring the Challenge Password behaviour of the Microsoft MSCEP Network Device Enrollment Service
//  The service uses the registry to store configuration settings. All settings are stored under one Registry key.
//  HKEY_LOCAL_MACHINE\Software\Microsoft\Cryptography\MSCEP
//  If the key is not present, the service will use the hard-coded default value from the following table.
//  This table defines the registry keys and their associated values.
//  Key\Value or Value                  Type	Default	    Usage
//  EnforcePassword\EnforcePassword	    DWORD	1	        1 = MSCEP requires a password for enrollment requests.
//                                                          0 = Passwords are not enforced.

// PKCS#10 requests should be generated using OpenSSL. See SCEP Tools directory in this project. I tried and tried and tried to get
// Windows Certreq.exe to create a PKCS#10 request with a valid challenge password attribute/extension but it just wouldn't play.

namespace G2S_Host_Simulator {
    public class ScepClient {
        private X509Certificate2Collection caChain;
        // Include trailing slash here
        private readonly string scepUrl;

        // This is the subject of the certificate used to sign the PKCS#7 request envelope
        private readonly string localSigningCertSubject;

        public ScepClient(string scepUrl, string localSigningCertSubject) {
            this.scepUrl = scepUrl;
            this.localSigningCertSubject = localSigningCertSubject;
        }

        public byte[] SubmitPkcs10ToScep(string pkcs10) {
            var webClient = new WebClient();

            caChain = GetScepCaChain(webClient);

            var encryptedMessageData = CreateEnvelopedDataPkcs7(pkcs10, caChain);

            var signerCert = GetSignerCert();

            var encodedMessage = CreateSignedDataPkcs7(encryptedMessageData, signerCert);

            byte[] data = SubmitRequestToScep(webClient, encodedMessage);

            return ParseScepResponse(caChain, data);
        }

        private X509Certificate2Collection GetScepCaChain(WebClient webClient) {
            byte[] caCertData = webClient.DownloadData(string.Concat(scepUrl, "?operation=GetCACert&message=ignored"));

            var caCertChain = new X509Certificate2Collection();
            caCertChain.Import(caCertData);

            return caCertChain;
        }

        private byte[] CreateEnvelopedDataPkcs7(string pkcs10RequestData, X509Certificate2Collection caChain) {
            X509Certificate2 recipientCert = null;
            foreach (X509Certificate2 certificate in caChain) {
                foreach (X509Extension extension in certificate.Extensions) {
                    if (extension.Oid.FriendlyName == "Key Usage") {
                        X509KeyUsageExtension keyUsageExtention = (X509KeyUsageExtension)extension;
                        if (keyUsageExtention.KeyUsages == X509KeyUsageFlags.KeyEncipherment) {
                            recipientCert = certificate;
                        }
                    }
                }
            }

            if (recipientCert == null) { return null; }
            var recipient = new CmsRecipient(recipientCert);

            var envelopedContent = new ContentInfo(new Oid(ScepOids.Pkcs7.EncryptedData, "envelopedData"), Convert.FromBase64String(pkcs10RequestData));
            var envelopedMessage = new EnvelopedCms(envelopedContent);
            envelopedMessage.Encrypt(recipient);
            var encryptedMessageData = envelopedMessage.Encode();

            return encryptedMessageData;
        }

        private byte[] CreateSignedDataPkcs7(byte[] encryptedMessageData, X509Certificate2 localPrivateKey) {
            // Create the outer envelope, signed with the local private key
            var signer = new CmsSigner(localPrivateKey) {
                DigestAlgorithm = new Oid(ScepOids.Pkcs.MD5, "digestAlorithm")
            };

            // Message Type (messageType): https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.2
            // PKCS#10 request = PKCSReq (19)
            var messageType = new AsnEncodedData(ScepOids.Scep.MessageType, ScepDerEncoding.EncodePrintableString("19"));
            signer.SignedAttributes.Add(messageType);

            // Tranaction ID (transId): https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.1
            var sha = new SHA512Managed();
            var hashedKey = sha.ComputeHash(localPrivateKey.GetPublicKey());
            var hashedKeyString = Convert.ToBase64String(hashedKey);
            var transactionId = new Pkcs9AttributeObject(ScepOids.Scep.TransactionId, ScepDerEncoding.EncodePrintableString(hashedKeyString));
            signer.SignedAttributes.Add(transactionId);

            // Sender Nonce (senderNonce): https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.5
            var nonceBytes = new byte[16];
            RNGCryptoServiceProvider.Create().GetBytes(nonceBytes);
            var nonce = new Pkcs9AttributeObject(ScepOids.Scep.SenderNonce, ScepDerEncoding.EncodeOctet(nonceBytes));
            signer.SignedAttributes.Add(nonce);

            // Seems that the oid is not needed for this envelope
            var signedContent = new ContentInfo(encryptedMessageData); //new Oid("1.2.840.113549.1.7.1", "data"), encryptedMessageData);
            var signedMessage = new SignedCms(signedContent);
            signedMessage.ComputeSignature(signer);

            var encodedMessage = signedMessage.Encode();
            return encodedMessage;
        }

        private X509Certificate2 GetSignerCert() {
            // Get a local private key for sigining the outer envelope 
            var certStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            certStore.Open(OpenFlags.ReadOnly);

            var signerCert = certStore
                .Certificates
                .Find(X509FindType.FindBySubjectName, localSigningCertSubject, false)
                .Cast<X509Certificate2>()
                .Single();

            certStore.Close();
            return signerCert;
        }

        private byte[] SubmitRequestToScep(WebClient webClient, byte[] encodedMessage) {
            var message = Convert.ToBase64String(encodedMessage);
            var urlEncodedMessage = Uri.EscapeDataString(message);
            byte[] data = webClient.DownloadData(string.Concat(scepUrl, "?operation=PKIOperation&message=", urlEncodedMessage));
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="caChain"></param>
        /// <param name="data"></param>
        /// <returns> CMS byte array containing certificate collection </returns>
        private static byte[] ParseScepResponse(X509Certificate2Collection caChain, byte[] data) {
            var signedResponse = new SignedCms();
            signedResponse.Decode(data);

            signedResponse.CheckSignature(caChain, true);

            var attributes = signedResponse
                .SignerInfos
                .Cast<SignerInfo>()
                .SelectMany(si => si.SignedAttributes.Cast<CryptographicAttributeObject>());

            var status = attributes
                .Single(att => att.Oid.Value.Equals(ScepOids.Scep.PkiStatus))
                .Values[0];

            // Any errors then return null
            if (attributes.Any(att => att.Oid.Value.Equals(ScepOids.Scep.FailInfo))) {
                return null;
            }

            var envelopedCmsResponse = new EnvelopedCms();
            envelopedCmsResponse.Decode(signedResponse.ContentInfo.Content);
            envelopedCmsResponse.Decrypt();

            return envelopedCmsResponse.ContentInfo.Content;
        }

    }
}
