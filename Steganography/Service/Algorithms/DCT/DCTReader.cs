using System.Text;
using Steganography.Service.Utils.JPEG;

namespace Steganography.Service.Algorithms.DCT;

public static class DCTReader
{
    internal static string ReadMessageFromImage(byte[] image)
    {
        List<byte> messageBytes = new List<byte>();
        JPEGHeader header = new();
        JpegReader reader = new(image, header);
        
        // First, try to read using EOF method (the actual storage method used by DCTWriter)
        string eofMessage = reader.GetMessageFromMCUs();
        if (!string.IsNullOrEmpty(eofMessage))
        {
            return eofMessage;
        }

        // Fallback: read from DCT coefficients (if implemented in the future)
        List<JPEGHelper.JpegMarker> supportedFrameTypes = [JPEGHelper.JpegMarker.StartOfFrame0];
        if(!reader.ContainsValidStartOfImage()) throw new Exception("File does not contain a valid SOI marker");
        reader.ReadSOFData(supportedFrameTypes);
        reader.ReadHuffmanTables();
        reader.ReadRestartInterval();
        var huffmanStream = reader.ReadStartOfScan();
        var huffmanStreamNoMarkers = reader.RemoveMarkersFromHuffmanCodedData(huffmanStream);
        huffmanStream = null;
        GC.Collect();
        var mcuArray = reader.DecodeHuffmanData(huffmanStreamNoMarkers);
        
        // Read message length from first MCU
        int messageLength = 0;
        if (mcuArray.Length > 0)
        {
            messageLength = mcuArray[0][0][62];
            messageLength |= mcuArray[0][1][62] << 8;
            messageLength |= mcuArray[0][2][62] << 16;
        }

        if (messageLength <= 0 || messageLength > mcuArray.Length * 3)
        {
            return "";
        }

        int mcuIndex = 0;
        int componentIndex = 0;
        
        // Skip the first 3 bytes (length)
        componentIndex = 3;
        if (componentIndex >= 3)
        {
            mcuIndex = 1;
            componentIndex = 0;
        }

        for (int i = 0; i < messageLength && mcuIndex < mcuArray.Length; i++)
        {
            messageBytes.Add((byte)mcuArray[mcuIndex][componentIndex][62]);
            componentIndex++;
            if (componentIndex >= 3)
            {
                mcuIndex++;
                componentIndex = 0;
            }
        }

        return Encoding.ASCII.GetString(messageBytes.ToArray());
    }
}
