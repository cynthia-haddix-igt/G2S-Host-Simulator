using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.Crypto.Parameters;
using System.IO;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.OpenSsl;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;

namespace G2S_Host_Simulator {
    class SecurityHelper {
        public class Csr {
            public RSA PrivateKey { get; set; }
            public RSA PublicKey { get; set; }
            public string Request { get; set; }
        }

        public enum RsaKeyLength {
            Length1024Bits = 1024, Length2048Bits = 2048, Length3072Bits = 3072, Length4096Bits = 4096
        }

        public enum SignatureAlgorithm {
            SHA1, SHA256, SHA512
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subjectName"></param>
        /// <returns></returns>
        public static X509Certificate2 GenerateCertificate(string subjectName) {
            RsaKeyPairGenerator kpgen = new RsaKeyPairGenerator();

            kpgen.Init(new KeyGenerationParameters(new SecureRandom(new CryptoApiRandomGenerator()), 1024));

            AsymmetricCipherKeyPair kp = kpgen.GenerateKeyPair();

            X509V3CertificateGenerator gen = new X509V3CertificateGenerator();

            X509Name certName = new X509Name("CN=" + subjectName);
            BigInteger serialNo = BigInteger.ProbablePrime(120, new Random());

            gen.SetSerialNumber(serialNo);
            gen.SetSubjectDN(certName);
            gen.SetIssuerDN(certName);
            gen.SetNotAfter(DateTime.Now.AddYears(100));
            gen.SetNotBefore(DateTime.Now.Subtract(new TimeSpan(7, 0, 0, 0)));
            gen.SetPublicKey(kp.Public);
            KeyPurposeID[] keyPurposeID = new KeyPurposeID[1];

            gen.AddExtension(
                X509Extensions.AuthorityKeyIdentifier.Id,
                false,
                new AuthorityKeyIdentifier(
                    SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(kp.Public),
                    new GeneralNames(new GeneralName(certName)),
                    serialNo));

            gen.AddExtension(
                X509Extensions.ExtendedKeyUsage.Id,
                false,
                new ExtendedKeyUsage(new KeyPurposeID[] { KeyPurposeID.IdKPServerAuth }));

            var newCert = gen.Generate(new Asn1SignatureFactory(SignatureAlgorithmToString(SignatureAlgorithm.SHA1), kp.Private));

            X509Certificate2 systemCert = new X509Certificate2(DotNetUtilities.ToX509Certificate(newCert)) {
                PrivateKey = DotNetUtilities.ToRSA(kp.Private as RsaPrivateCrtKeyParameters)
            };
            return systemCert;
        }

        /// <summary>
        /// Generate CSR(certificate signing request)
        /// </summary>
        /// <param name="cn"></param>
        /// <param name="ou"></param>
        /// <param name="challengePassword"></param>
        /// <param name="keySize"></param>
        /// <param name="signatureAlgorithm"></param>
        /// <returns></returns>
        public static Csr GenerateCSR(string cn, string ou, string challengePassword, RsaKeyLength keySize, SignatureAlgorithm signatureAlgorithm) {
            Csr csr = new Csr();

            #region Generate Keypair

            RsaKeyPairGenerator kpgen = new RsaKeyPairGenerator();
            kpgen.Init(new KeyGenerationParameters(new SecureRandom(new CryptoApiRandomGenerator()), (int)keySize));
            AsymmetricCipherKeyPair pair = kpgen.GenerateKeyPair();

            #endregion Generate Keypair

            #region Attributes

            var subjDictionary = new Dictionary<DerObjectIdentifier, string> {
                { X509Name.CN, cn },
                { X509Name.O, ou},
            };
            X509Name subject = new X509Name(subjDictionary.Keys.ToList(), subjDictionary);

            DerSet attrSet = null;
            if (challengePassword != null) {
                AttributePkcs attribute = new AttributePkcs(PkcsObjectIdentifiers.Pkcs9AtChallengePassword, new DerSet(new DerPrintableString(challengePassword)));
                attrSet = new DerSet(attribute);
            }

            #endregion Attributes

            // Create PKCS10 cert request and then write it to PEM container
            #region Generate CSR

            Pkcs10CertificationRequest pkcs10;
            pkcs10 = new Pkcs10CertificationRequest(new Asn1SignatureFactory(SignatureAlgorithmToString(signatureAlgorithm), pair.Private),
                    subject, pair.Public, attrSet);

            #endregion Generate CSR

            #region Write PEM

            //StringBuilder privateKeyStrBuilder = new StringBuilder();
            //PemWriter privateKeyPemWriter = new PemWriter(new StringWriter(privateKeyStrBuilder));
            //privateKeyPemWriter.WriteObject(pair.Private);
            //privateKeyPemWriter.Writer.Flush();

            //csr.PrivateKey = privateKeyStrBuilder.ToString();
            csr.PrivateKey = DotNetUtilities.ToRSA(pair.Private as RsaPrivateCrtKeyParameters);

            //StringBuilder publicKeyStrBuilder = new StringBuilder();
            //PemWriter publicKeyPemWriter = new PemWriter(new StringWriter(publicKeyStrBuilder));
            //publicKeyPemWriter.WriteObject(pair.Public);
            //publicKeyPemWriter.Writer.Flush();

            //csr.PublicKey = publicKeyStrBuilder.ToString();
            csr.PublicKey = DotNetUtilities.ToRSA(pair.Public as RsaKeyParameters);

            StringBuilder csrStrBuilder = new StringBuilder();
            PemWriter csrPemWriter = new PemWriter(new StringWriter(csrStrBuilder));
            csrPemWriter.WriteObject(pkcs10);
            csrPemWriter.Writer.Flush();

            csr.Request = csrStrBuilder.ToString();

            #endregion Write PEM

            return csr;
        }

        /// <summary>
        /// Saves certificate to Windows Certificate Store
        /// </summary>
        /// <param name="certificate"></param>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static bool SaveCertToStore(X509Certificate2 certificate, StoreName storeName, StoreLocation storeLocation) {
            X509Store certStore = new X509Store(storeName, storeLocation);
            if (certificate != null) {
                certStore.Open(OpenFlags.ReadWrite);
                certStore.Add(certificate);
                certStore.Close();
                return true;
            } else {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="thumbprint"></param>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static bool RemoveCertFromStoreByThumbprint(string thumbprint, StoreName storeName, StoreLocation storeLocation) {
            bool found = true;
            X509Store certStore = new X509Store(storeName, storeLocation);
            certStore.Open(OpenFlags.ReadWrite);
            X509Certificate2Collection certCollection = certStore.Certificates.Find(
                X509FindType.FindByThumbprint, thumbprint, false);
            if (certCollection.Count == 0) {
                MessageBox.Show("Certificate with thumbprint " + thumbprint + " not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                found = false;
            } else {
                foreach (var cert in certCollection) {
                    certStore.Remove(cert);
                }
            }

            certStore.Close();
            return found;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static bool RemoveCertFromStoreByName(string name, StoreName storeName, StoreLocation storeLocation) {
            bool found = true;
            X509Store certStore = new X509Store(storeName, storeLocation);
            certStore.Open(OpenFlags.ReadWrite);
            X509Certificate2Collection certCollection = certStore.Certificates.Find(
                X509FindType.FindBySubjectName, name, false);
            if (certCollection.Count == 0) {
                found = false;
            } else {
                foreach (var cert in certCollection) {
                    certStore.Remove(cert);
                }
            }
            certStore.Close();
            return found;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static bool CertExistsInStoreBySubject(string subject, StoreName storeName, StoreLocation storeLocation) {
            bool found = true;
            X509Store certStore = new X509Store(storeName, storeLocation);
            certStore.Open(OpenFlags.ReadWrite);
            X509Certificate2Collection certCollection = certStore.Certificates.Find(
                X509FindType.FindBySubjectName, subject, false);

            if (certCollection.Count == 0) {
                found = false;
            }
            certStore.Close();
            return found;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static bool CertExistsInStoreByThumprint(string thumbprint, StoreName storeName, StoreLocation storeLocation) {
            bool found = true;
            X509Store certStore = new X509Store(storeName, storeLocation);
            certStore.Open(OpenFlags.ReadWrite);
            X509Certificate2Collection certCollection = certStore.Certificates.Find(
                X509FindType.FindByThumbprint, thumbprint, false);
            certStore.Close();

            if (certCollection.Count == 0) {
                found = false;
            }

            return found;
        }

        /// <summary>
        /// Convert X509 cert to PFX file
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cert"></param>
        public static void ExportX509toPFX(string name, X509Certificate2 cert, string password) {
            byte[] certData = cert.Export(X509ContentType.Pfx, password);
            File.WriteAllBytes(@"" + name + ".pfx", certData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public static RSACryptoServiceProvider ConvertPrivateKeyStringToRSA(string privateKey) {
            var privateKeyBits = System.Convert.FromBase64String(privateKey);

            var RSA = new RSACryptoServiceProvider();
            var RSAparams = new RSAParameters();

            using (BinaryReader binr = new BinaryReader(new MemoryStream(privateKeyBits))) {
                byte bt = 0;
                ushort twobytes = 0;
                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130)
                    binr.ReadByte();
                else if (twobytes == 0x8230)
                    binr.ReadInt16();
                else
                    throw new Exception("Unexpected value read binr.ReadUInt16()");

                twobytes = binr.ReadUInt16();
                if (twobytes != 0x0102)
                    throw new Exception("Unexpected version");

                bt = binr.ReadByte();
                if (bt != 0x00)
                    throw new Exception("Unexpected value read binr.ReadByte()");

                RSAparams.Modulus = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.Exponent = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.D = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.P = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.Q = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.DP = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.DQ = binr.ReadBytes(GetIntegerSize(binr));
                RSAparams.InverseQ = binr.ReadBytes(GetIntegerSize(binr));
            }

            RSA.ImportParameters(RSAparams);
            return RSA;
        }

        /// <summary>
        /// Get collection of certificates in cert store
        /// </summary>
        /// <param name="storeName"></param>
        /// <param name="storeLocation"></param>
        /// <returns></returns>
        public static X509Certificate2Collection GetCertStoreList(StoreName storeName, StoreLocation storeLocation) {
            X509Certificate2Collection returnCollection = null;

            X509Store certStore = new X509Store(storeName, storeLocation);
            certStore.Open(OpenFlags.ReadWrite);
            returnCollection = certStore.Certificates;
            certStore.Close();

            return returnCollection;
        }

        /// <summary>
        /// Bind certificate to port
        /// </summary>
        public static void BindCertificateToPort(string port, string thumbprint) {
            // Bind Cert
            Assembly assembly = Assembly.GetExecutingAssembly();

            // Delete previous binding at port
            Process deleteProcess = new Process {
                StartInfo = new ProcessStartInfo {
                    FileName = "netsh.exe",
                    Arguments = "http delete sslcert ipport=0.0.0.0:" + port,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            deleteProcess.Start();
            StringBuilder deleteOutput = new StringBuilder();
            while (!deleteProcess.StandardOutput.EndOfStream) {
                string line = deleteProcess.StandardOutput.ReadLine();
                deleteOutput.AppendLine(line);
            }

            // Add sslCert
            Process addProcess = new Process {
                StartInfo = new ProcessStartInfo {
                    FileName = "netsh.exe",
                    Arguments = "http add sslcert ipport=0.0.0.0:"
                        + port + " certhash=" + thumbprint
                        + @" appid={" + assembly.GetType().GUID.ToString() + @"}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            addProcess.Start();
            StringBuilder addOutput = new StringBuilder();
            while (!addProcess.StandardOutput.EndOfStream) {
                string line = addProcess.StandardOutput.ReadLine();
                addOutput.AppendLine(line);
            }
        }

        private static int GetIntegerSize(BinaryReader binr) {
            byte bt = 0;
            byte lowbyte = 0x00;
            byte highbyte = 0x00;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 0x02)
                return 0;
            bt = binr.ReadByte();

            if (bt == 0x81)
                count = binr.ReadByte();
            else
                if (bt == 0x82) {
                highbyte = binr.ReadByte();
                lowbyte = binr.ReadByte();
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                count = BitConverter.ToInt32(modint, 0);
            } else {
                count = bt;
            }

            while (binr.ReadByte() == 0x00) {
                count -= 1;
            }
            binr.BaseStream.Seek(-1, SeekOrigin.Current);
            return count;
        }

        private static string SignatureAlgorithmToString(SignatureAlgorithm signatureAlgorithm) {
            string signatureAlgorithmStr;
            switch (signatureAlgorithm) {
                case SignatureAlgorithm.SHA1:
                    signatureAlgorithmStr = PkcsObjectIdentifiers.Sha1WithRsaEncryption.Id;
                    break;

                case SignatureAlgorithm.SHA256:
                    signatureAlgorithmStr = PkcsObjectIdentifiers.Sha256WithRsaEncryption.Id;
                    break;

                case SignatureAlgorithm.SHA512:
                    signatureAlgorithmStr = PkcsObjectIdentifiers.Sha512WithRsaEncryption.Id;
                    break;

                default:
                    signatureAlgorithmStr = PkcsObjectIdentifiers.Sha256WithRsaEncryption.Id;
                    break;
            }

            return signatureAlgorithmStr;
        }
    }
}
