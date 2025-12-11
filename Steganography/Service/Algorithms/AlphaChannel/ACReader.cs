using System;
using System.IO;
using System.Text;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace Steganography.Service.Algorithms.AlphaChannel;

internal static class AlphaChannelReader
{
    internal static string ReadMessage(Image<Rgba32> image)
    {
        // First, read the message length (32 bits)
        StringBuilder lengthBits = new StringBuilder();
        int bitIndex = 0;

        for (int y = 0; y < image.Height && bitIndex < 32; y++)
        {
            for (int x = 0; x < image.Width && bitIndex < 32; x++)
            {
                Rgba32 pixel = image[x, y];
                byte alpha = (byte)(pixel.A & 1);
                lengthBits.Append(alpha);
                bitIndex++;
            }
        }

        // Convert length bits to integer
        byte[] lengthBytes = new byte[4];
        for (int i = 0; i < 4; i++)
        {
            string byteBits = lengthBits.ToString().Substring(i * 8, 8);
            lengthBytes[i] = Convert.ToByte(byteBits, 2);
        }
        int messageLength = BitConverter.ToInt32(lengthBytes, 0);

        if (messageLength <= 0 || messageLength > image.Width * image.Height)
        {
            return "";
        }

        // Now read the actual message
        StringBuilder messageBits = new StringBuilder();
        int messageBitsRead = 0;
        int totalBitsNeeded = messageLength * 8;
        bitIndex = 0;

        for (int y = 0; y < image.Height && messageBitsRead < totalBitsNeeded; y++)
        {
            for (int x = 0; x < image.Width && messageBitsRead < totalBitsNeeded; x++)
            {
                if (bitIndex < 32)
                {
                    // Skip the length bits
                    bitIndex++;
                    continue;
                }

                Rgba32 pixel = image[x, y];
                byte alpha = (byte)(pixel.A & 1);
                messageBits.Append(alpha);
                bitIndex++;
                messageBitsRead++;
            }
        }

        // Convert binary string to bytes
        byte[] messageBytes = new byte[messageLength];
        for (int i = 0; i < messageLength; i++)
        {
            if (i * 8 + 8 <= messageBits.Length)
            {
                string byteBits = messageBits.ToString().Substring(i * 8, 8);
                messageBytes[i] = Convert.ToByte(byteBits, 2);
            }
        }

        return Encoding.UTF8.GetString(messageBytes);
    }
}