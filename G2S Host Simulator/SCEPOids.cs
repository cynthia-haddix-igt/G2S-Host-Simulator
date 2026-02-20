using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace G2S_Host_Simulator {
    public static class ScepOids {

        /// <summary>
        /// http://www.cisco.com/c/en/us/support/docs/security-vpn/public-key-infrastructure-pki/116167-technote-scep-00.html
        /// </summary>
        public static class Scep {

            /// <summary>
            /// 2.16.840.1.113733.1.9.2 scep-messageType - https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.2
            /// </summary>
            public static readonly string MessageType = "2.16.840.1.113733.1.9.2";

            /// <summary>
            /// 2.16.840.1.113733.1.9.5 scep-senderNonce - https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.5
            /// </summary>
            public static readonly string SenderNonce = "2.16.840.1.113733.1.9.5";

            /// <summary>
            /// 2.16.840.1.113733.1.9.7 scep-transId - https://tools.ietf.org/html/draft-nourse-scep-23#section-3.1.1.1
            /// </summary>
            public static readonly string TransactionId = "2.16.840.1.113733.1.9.7";

            /// <summary>
            /// 2.16.840.1.113733.1.9.6 scep-recipientNonce - Response only
            /// </summary>
            public static readonly string RecipientNonce = "2.16.840.1.113733.1.9.6";

            /// <summary>
            /// 2.16.840.1.113733.1.9.3 scep-pkiStatus - Response only
            /// </summary>
            public static readonly string PkiStatus = "2.16.840.1.113733.1.9.3";

            /// <summary>
            /// 2.16.840.1.113733.1.9.4 scep-failInfo - Failure only
            /// </summary>
            public static readonly string FailInfo = "2.16.840.1.113733.1.9.4";

            /// <summary>
            /// 2.16.840.1.113733.1.9.8 scep-extensionReq
            /// </summary>
            public static readonly string ExtensionReq = "2.16.840.1.113733.1.9.8";

        }

        public static class Pkcs7 {
            /// <summary>
            /// 1.2.840.113549.1.7.6 - encryptedData - http://www.alvestrand.no/objectid/1.2.840.113549.1.7.6.html
            /// </summary>
            public static readonly string EncryptedData = "1.2.840.113549.1.7.6";

        }

        public static class Pkcs {
            /// <summary>
            /// 1.2.840.113549.2.5 - digestAlorithm - http://www.alvestrand.no/objectid/1.2.840.113549.2.5.html
            /// </summary>
            public static readonly string MD5 = "1.2.840.113549.2.5";
        }

    }
}
