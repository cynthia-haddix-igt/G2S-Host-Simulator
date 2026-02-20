using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
/// <summary>
/// Class to represent binary framing mechanism to hold g2s messages
/// </summary>
/// 

public class WebSocketMessage {
    private const byte SESSIONMASK = 0b00001000;
    private const byte ENCODINGMASK = 0b11110000;
    private const byte VERSIONMASK = 0b11110000;
    private const byte TYPEMASK = 0b00000111;
    byte[] framePrefix;
    byte[] messagePrefix;
    byte[] frameBody;

    public string Message { get; private set; }
    public string Version { get; private set; }
    public SessionType Session { get; private set; }
    public DataType Type { get; private set; }
    public ushort MessageId { get; private set; }
    public ushort CorrelationId { get; private set; }
    public EncodingType MsgEncoding { get; private set; }
    ExiOptions exiOptions;

    public enum SessionType {
        ClientToHost,
        HostToClient
    }

    public enum DataType {
        Request,
        Response,
        Error
    }

    public enum EncodingType {
        xml,
        xmlGzip,
        exi
    }

    public struct ExiOptions {
        bool sharedGrammer;
        bool alignment;
        bool compression;
    }


    public WebSocketMessage(byte[] buffer) {
        ParseWebSocketResult(buffer);
    }

    public void ParseWebSocketResult(byte[] buffer) {
        framePrefix = buffer.Take(3).ToArray();
        messagePrefix = buffer.Skip(3).Take(1).ToArray();
        frameBody = buffer.Skip(4).Take(buffer.Length - 4).ToArray();

        #region Frame Prefix
        Version = (framePrefix[0] & VERSIONMASK) == 0b00010000 ? "v2.0" : null;

        Session = (framePrefix[0] & SESSIONMASK) == 0b00000000 ? SessionType.ClientToHost : SessionType.HostToClient;

        if ((framePrefix[0] & TYPEMASK) == 0b00000000) {
            Type = DataType.Request;
        } else if ((framePrefix[0] & TYPEMASK) == 0b00000001) {
            Type = DataType.Response;
        } else if ((framePrefix[0] & TYPEMASK) == 0b00000010) {
            Type = DataType.Error;
        }

        byte[] messageIdBytes = framePrefix.Skip(1).Take(2).Reverse().ToArray();
        MessageId = BitConverter.ToUInt16(messageIdBytes, 0);
        #endregion

        #region Message Prefix
        // Message Prefix contents are dependent on the type of application layer data being sent
        if (DataType.Request == Type) {
            messagePrefix = buffer.Skip(3).Take(1).ToArray();
            frameBody = buffer.Skip(4).Take(buffer.Length - 4).ToArray();
            if ((messagePrefix[0] & ENCODINGMASK) == 0b00000000) {
                MsgEncoding = EncodingType.xml;
            } else if ((messagePrefix[0] & ENCODINGMASK) == 0b00010000) {
                MsgEncoding = EncodingType.xmlGzip;
            } else if ((messagePrefix[0] & ENCODINGMASK) == 0b00100000) {
                MsgEncoding = EncodingType.exi;
            }
        } else {
            messagePrefix = buffer.Skip(3).Take(2).ToArray();
            frameBody = buffer.Skip(5).Take(buffer.Length - 5).ToArray();

            byte[] correlationIdBytes = messagePrefix.Reverse().ToArray();
            CorrelationId = BitConverter.ToUInt16(correlationIdBytes, 0);
        }
        #endregion

        Message = DecodeBody();
    }

    public string DecodeBody() {
        if (Type == DataType.Request) {
            switch (MsgEncoding) {
                case (EncodingType.xmlGzip):
                    using (MemoryStream compressedStream = new MemoryStream(frameBody))
                    using (GZipStream zipStream = new GZipStream(compressedStream, CompressionMode.Decompress))
                    using (MemoryStream resultStream = new MemoryStream()) {
                        zipStream.CopyTo(resultStream);
                        return Encoding.UTF8.GetString(resultStream.ToArray());
                    }
                case (EncodingType.exi):
                    break;
                default: // xml
                    return Encoding.UTF8.GetString(frameBody);
            }
        }
        return Encoding.UTF8.GetString(frameBody);
    } 
}