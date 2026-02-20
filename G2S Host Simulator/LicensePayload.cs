using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Xml;
using System.Windows.Forms;

namespace G2S_Host_Simulator
{
    /// <summary>
    /// ### UPDATING EXPIRED CERTIFICATES ### (Contact for issues as of 4/25/20205 is Kevin Wei)
    /// 1. Copy "sbX Dev Cert (2048-bit)(exp xx-xx-20xx).zip" from "https://igt-casinosystems.atlassian.net/wiki/spaces/PPA/pages/28114993/License+Support+Files"
    /// 2. Install PFX onto computer by double clicking and following instructions; Choose "Local Machine", make exportable; password in txt file in zip
    /// 3. Using certmgr.msc, find "sbX Signing Certificate (Dev FYxx)", right-click, all tasks, export .CER file as DER encoded binary X.509; use same name as current license;
    /// 4. Update password in certPass variable in SignDocument() in LicensePayload.cs
    /// 5. Update licensing instructions document with the new password.
    /// 6. Place .cer, .pfx (the original pfx file used to create the certificate), and instructions in "files" directory of host simulator
    /// </summary>
    /// 
    class LicensePayload
    {
        #region Public Fields

        /// <summary>
        /// Dictionary of licenses.
        /// </summary>
        public Dictionary<string, string> LicenseIds = new Dictionary<string, string>();

        /// <summary>
        /// Path of the license file.
        /// </summary>
        public string FileLicenses = Path.Combine(Directory.GetParent(Application.ExecutablePath).FullName, "G2S_Game_LicenseID.xml");

        #endregion Public Fields

        #region Private Fields

        /// <summary>
        /// RegEx for testing base64Binary strings
        /// </summary>
        private readonly Regex base64BinaryPattern = new Regex("[^a-zA-Z0-9+/=]");
        
        /// <summary>
        /// Path of the certificate file.
        /// </summary>
        private readonly string fileCer = Path.Combine(Application.StartupPath, "files/IGT_Licensing_TestCer.cer");

        /// <summary>
        /// Path of the PFX file.
        /// </summary>
        private readonly string filePfx = Path.Combine(Application.StartupPath, "files/IGT_Licensing_TestCer.pfx");

        /// <summary>
        /// Namespace prefix.
        /// </summary>
        private const string NsPrefix = "igtLicensingSecurityData";

        #endregion Private Fields

        #region Public Methods

        /// <summary>
        /// Encode XML doc into base64
        /// </summary>
        /// <param name="xmlPayload"></param>
        /// <returns></returns>
        public string EncodePayload(XmlDocument xmlPayload)
        {
            var signedXml = new XmlDocument();
            SignDocument(xmlPayload);
            return !VerifyDocument(xmlPayload) 
                ? ("ERROR") 
                : (Base64EncodeString(signedXml.OuterXml));
        }

        /// <summary>
        /// Decode XML doc from base64
        /// </summary>
        /// <param name="strPayload"></param>
        /// <returns></returns>
        public XmlDocument DecodePayload(string strPayload)
        {
            string decodedPayload = Base64DecodeBinary(strPayload);
            var decodedXml = new XmlDocument();
            decodedXml.LoadXml(decodedPayload);
            return (decodedXml);
        }


        /// <summary>
        /// Digitally sign XML
        /// </summary>
        /// <param name="signThisXml">Xml document to sign.</param>
        public void SignDocument(XmlDocument signThisXml)
        {
            string certPass = "D1071CCN";
            string insertAfterNode = NsPrefix + ":nonce";

            #region strip Signature nodes

            if(signThisXml.GetElementsByTagName("Signature").Count > 0)
            {
                XmlNode removeSig = signThisXml.GetElementsByTagName("Signature")[0];
                removeSig.ParentNode.RemoveChild(removeSig);
            }
            signThisXml.LoadXml(FormatXml2(signThisXml.InnerXml.ToString()));

            #endregion strip Signature nodes

            #region add certificate chain

            XmlNodeList temp = signThisXml.GetElementsByTagName(NsPrefix + ":certificate");
            if(temp.Count > 0)
            {
                if(temp[0].HasChildNodes && temp[0].ChildNodes[0].Value == "autofill")
                {
                    bool first = true;
                    X509Certificate2 signingCert = new X509Certificate2(filePfx, certPass);
                    X509Chain rawChain = getCertificateChain(signingCert, certPass);
                    foreach(X509ChainElement element in rawChain.ChainElements)
                    {
                        string certificateValue = Convert.ToBase64String(element.Certificate.GetRawCertData());
                        if(first)
                        {
                            temp[0].FirstChild.Value = certificateValue;
                            first = false;
                        }
                        else
                        {
                            XmlNode certElement = signThisXml.CreateElement(temp[0].Name, temp[0].NamespaceURI);
                            certElement.AppendChild(signThisXml.CreateTextNode(certificateValue));
                            temp[0].ParentNode.AppendChild(certElement);
                        }
                    }
                }
            }

            #endregion add certificate chain

            #region signingCertificate

            // For licenseResponsePayload only, add new signingCertificate after nonce node
            /*
            if (signThisXml.GetElementsByTagName(nsPrefix + ":licenseResponsePayload").Count > 0)
            {
                insertAfterNode = nsPrefix + ":signingCertificate";
                if (signThisXml.GetElementsByTagName(insertAfterNode).Count == 0)
                {
                    XmlNode signCert = signThisXml.CreateElement(nsPrefix, "signingCertificate", "http://g2s.igt.com/licensing/securityData/v1.0.0");
                    signCert.AppendChild(signThisXml.CreateTextNode(getPublicCert(true)));
                    signThisXml.DocumentElement.InsertAfter(signCert, signThisXml.GetElementsByTagName(nsPrefix + ":nonce")[0]);
                }
                else if (signThisXml.GetElementsByTagName(insertAfterNode)[0].HasChildNodes)
                    signThisXml.GetElementsByTagName(nsPrefix + ":signingCertificate")[0].FirstChild.Value = getPublicCert(true);
                else
                    signThisXml.GetElementsByTagName(nsPrefix + ":signingCertificate")[0].AppendChild(signThisXml.CreateTextNode(getPublicCert(true)));
            }
            */

            #endregion signingCertificate

            // Import certificate info from PKCS#12 file
            X509Certificate2 cert = new X509Certificate2();
            Byte[] rawData = ReadFile(filePfx);
            cert.Import(rawData, certPass, X509KeyStorageFlags.DefaultKeySet);

            // Create a SignedXml object using licenseDoc and private key from certificate
            var signedXml = new SignedXml(signThisXml) { SigningKey = cert.PrivateKey };

            // Add key info to signedXml so that it will be included in the signed doc
            X509Certificate2 public_cert = new X509Certificate2();
            Byte[] rawData2 = ReadFile(fileCer);
            public_cert.Import(rawData2);
            KeyInfo keyInfo = new KeyInfo();
            keyInfo.AddClause(new KeyInfoX509Data(public_cert));
            signedXml.KeyInfo = keyInfo;

            // Set canonicalization method
            signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
            signedXml.SignedInfo.SignatureMethod = SignedXml.XmlDsigRSASHA1Url;

            // Create a reference to be signed.
            Reference reference = new Reference { Uri = "" };

            // Add an enveloped transformation to the reference.
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());

            // Add the reference to the SignedXml object.
            signedXml.AddReference(reference);
            signedXml.ComputeSignature();

            // Get the XML representation of the signature and save it to an XmlElement object
            XmlNode xmlDigitalSignature = signedXml.GetXml();

            // Insert Signature node after nonce or signingCertificate
            if(signThisXml.DocumentElement != null)
            {
                var importNode = signThisXml.ImportNode(xmlDigitalSignature, true);
                var firstNode = signThisXml.GetElementsByTagName(insertAfterNode)[0];
                firstNode.ParentNode.InsertAfter(importNode, firstNode);
            }
        }

        /// <summary>
        /// Verify signed XML is valid.
        /// </summary>
        /// <param name="signThisXml">Xml document to verify.</param>
        /// <returns>Boolean result.</returns>
        public bool VerifyDocument(XmlDocument signThisXml)
        {
            // Get public certificate
            X509Certificate2 cert = new X509Certificate2();
            Byte[] rawData = ReadFile(fileCer);
            cert.Import(rawData);

            // Load the Signature node as SignedXml	
            SignedXml signedXml = new SignedXml(signThisXml);
            XmlNodeList nodeList = signThisXml.GetElementsByTagName("Signature");
            if(nodeList.Count < 1)
            {
                throw new CryptographicException("Verification failed: No Signature was found in the document.");
            }
            signedXml.LoadXml((XmlElement)(nodeList[0]));

            // Check signature
            return (signedXml.CheckSignature(cert, true));
        }

        /// <summary>
        /// Convert from binary to human readable.
        /// </summary>
        /// <param name="binaryText">A string in base64Binary.</param>
        /// <returns>The decoded string.</returns>
        public string Base64DecodeBinary(string binaryText)
        {
            try
            {
                // ERROR CHECK - Verify base64Binary string contains valid characters
                if(binaryText == null || base64BinaryPattern.IsMatch(binaryText))
                {
                    return ("Error");
                }

                // Decode string from base64 binary
                byte[] encodedDataAsBytes = Convert.FromBase64String(binaryText);
                return (System.Text.Encoding.ASCII.GetString(encodedDataAsBytes));
            }
            catch(Exception)
            {
                return ("Error");
            }
        }

        /// <summary>
        /// Get base64Binary encoded string from an input string.
        /// </summary>
        /// <param name="inputStr">Input string.</param>
        /// <returns>base64Binary encoded version of input string.</returns>
        public string Base64EncodeString(string inputStr)
        {
            try
            {
                // Encode string into base64 binary
                byte[] toEncodeAsBytes = System.Text.Encoding.ASCII.GetBytes(inputStr);
                return (Convert.ToBase64String(toEncodeAsBytes));
            }
            catch(Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// Read file into byte array.
        /// </summary>
        /// <param name="fileName">The file to read.</param>
        /// <returns>The byte array of the read file.</returns>
        public byte[] ReadFile(string fileName)
        {
            byte[] data;
            using(var f = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                int size = (int)f.Length;
                data = new byte[size];
                f.Read(data, 0, size);
                f.Close();
            }
            return data;
        }

        /// <summary>
        /// Format XML string.
        /// </summary>
        /// <param name="inputXml"></param>
        /// <returns></returns>
        public string FormatXml(string inputXml)
        {
            // Not sure why this is here, it's not used.
            /*var document = new XmlDocument();
            document.Load(new StringReader(inputXml));
            var builder = new System.Text.StringBuilder();
            using (var writer = new XmlTextWriter(new StringWriter(builder)))
            {
                writer.Formatting = Formatting.Indented;
                document.Save(writer);
            }*/
            return inputXml.Replace("utf-16", "UTF-8");
        }

        /// <summary>
        /// Format XML string.
        /// </summary>
        /// <param name="inputXml">The partial xml string.</param>
        /// <returns>A full xml document in string form.</returns>
        public string FormatXml2(string inputXml)
        {
            var document = new XmlDocument();
            try
            {
                document.Load(new StringReader(inputXml));
                var builder = new System.Text.StringBuilder();
                using(var writer = new XmlTextWriter(new StringWriter(builder)))
                {
                    writer.Formatting = Formatting.Indented;
                    document.Save(writer);
                }
                return builder.ToString().Replace("utf-16", "UTF-8");
            }
            catch(Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Get public certificate as a string.
        /// </summary>
        /// <param name="removeWhitespace">Boolean flag to remove whitespace.</param>
        /// <returns>The certificate string.</returns>
        public string getPublicCert(bool removeWhitespace)
        {
            Byte[] rawData2 = ReadFile(fileCer);
            var enc = new System.Text.ASCIIEncoding();
            var str = enc.GetString(rawData2)
                .Replace("-----BEGIN CERTIFICATE-----", "")
                .Replace("-----END CERTIFICATE-----", "")
                .Trim();
            if(removeWhitespace)
            {
                str = str.Replace("\r", "").Replace("\n", "");
            }
            return (str);
        }

        /// <summary>
        /// Get certificate chain from pfx file.
        /// </summary>
        /// <param name="source">Certificate object.</param>
        /// <param name="password">Certificate password.</param>
        /// <returns>The security chain.</returns>
        static X509Chain getCertificateChain(X509Certificate2 source, string password)
        {
            var retChain = new X509Chain();
            var certCollection = new X509Certificate2Collection();

            // Gets everything minus private key
            byte[] certs = source.GetRawCertData();
            certCollection.Import(certs, password, X509KeyStorageFlags.DefaultKeySet);

            retChain.ChainPolicy.ExtraStore.AddRange(certCollection);
            retChain.ChainPolicy.RevocationMode = X509RevocationMode.Offline;
            retChain.Build(source);

            return retChain;
        }

        #endregion Public Methods
    }

    #region Helper Class

    /// <summary>
    /// This class uses a symmetric key algorithm (Rijndael/AES) to encrypt and 
    /// decrypt data. As long as encryption and decryption routines use the same
    /// parameters to generate the keys, the keys are guaranteed to be the same.
    /// The class uses static functions with duplicate code to make it easier to
    /// demonstrate encryption and decryption logic. In a real-life application, 
    /// this may not be the most efficient way of handling encryption, so - as
    /// soon as you feel comfortable with it - you may want to redesign this class.
    /// </summary>
    internal class DispatcherUtility
    {
        /// <summary>
        /// Encrypts specified plaintext using AES symmetric key algorithm and returns a base64-encoded result.
        /// </summary>
        /// <param name="plainText">Plaintext value to be encrypted.</param>
        public static string Encrypt(string plainText)
        {
            // initialization vector (aggreed on by AVP and SB)
            byte[] initVectorBytes = System.Text.Encoding.ASCII.GetBytes("!1BLcVe4M5s6g798");
            byte[] keyBytes = Convert.FromBase64String("NTU9cf9bttnNxwP9eRg9Og==");

            // Let us assume that plaintext contains UTF8-encoded characters.
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);

            // Create uninitialized AES encryption object.
            RijndaelManaged symmetricKey = new RijndaelManaged();

            // It is reasonable to set encryption mode to Cipher Block Chaining (CBC). Use default options 
            // for other symmetric key parameters.
            symmetricKey.Mode = CipherMode.CBC;
            symmetricKey.KeySize = 128;

            // Generate encryptor from the existing key bytes and initialization vector. Key size will 
            // be defined based on the number of the key bytes.
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);

            // Define memory stream which will be used to hold encrypted data.
            MemoryStream memoryStream = new MemoryStream();

            // Define cryptographic stream (always use Write mode for encryption).
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            // Start encrypting.
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);

            // Finish encrypting.
            cryptoStream.FlushFinalBlock();

            // Convert our encrypted data from a memory stream into a byte array.
            byte[] cipherTextBytes = memoryStream.ToArray();

            // Close both streams.
            memoryStream.Close();
            memoryStream.Dispose();
            cryptoStream.Close();
            cryptoStream.Dispose();

            // Convert encrypted data into a base64-encoded string.
            string cipherText = Convert.ToBase64String(cipherTextBytes);

            // Return encrypted string.
            return cipherText;
        }

        /// <summary>
        /// Decrypts specified ciphertext using Rijndael symmetric key algorithm.
        /// </summary>
        /// <param name="cipherText">Base64-formatted ciphertext value.</param>
        /// <returns>Decrypted string value.</returns>
        /// <remarks>
        /// Most of the logic in this function is similar to the Encrypt logic. In order for decryption to 
        /// work, all parameters of this function - except cipherText value - must match the corresponding 
        /// parameters of the Encrypt function which was called to generate the ciphertext.
        /// </remarks>
        public static string Decrypt(string cipherText)
        {
            // initialization vector (aggreed on by AVP and SB)
            byte[] initVectorBytes = System.Text.Encoding.ASCII.GetBytes("!1BLcVe4M5s6g798");
            byte[] keyBytes = Convert.FromBase64String("NTU9cf9bttnNxwP9eRg9Og==");

            // Convert our ciphertext into a byte array.
            byte[] cipherTextBytes = Convert.FromBase64String(cipherText);

            // Create uninitialized Rijndael encryption object.
            RijndaelManaged symmetricKey = new RijndaelManaged();

            // It is reasonable to set encryption mode to Cipher Block Chaining
            // (CBC). Use default options for other symmetric key parameters.
            symmetricKey.Mode = CipherMode.CBC;

            // Generate decryptor from the existing key bytes and initialization vector.
            // Key size will be defined based on the number of the key bytes.
            ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes);

            // Define memory stream which will be used to hold encrypted data.
            MemoryStream memoryStream = new MemoryStream(cipherTextBytes);

            // Define cryptographic stream (always use Read mode for encryption).
            CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);

            // Since at this point we don't know what the size of decrypted data will be, allocate 
            // the buffer long enough to hold ciphertext; plaintext is never longer than ciphertext.
            byte[] plainTextBytes = new byte[cipherTextBytes.Length];

            // Start decrypting.
            int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);

            // Close both streams.
            memoryStream.Close();
            memoryStream.Dispose();
            cryptoStream.Close();
            cryptoStream.Dispose();

            // Convert decrypted data into a string. Assume that the original plaintext string was UTF8-encoded.
            string plainText = System.Text.Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);

            // Return decrypted string.   
            return plainText;
        }
    }

    #endregion Helper Class
}
