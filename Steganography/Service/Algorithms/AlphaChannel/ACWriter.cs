using System.Text;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace Steganography.Service.Algorithms.AlphaChannel;

internal static class AlphaChannelWriter
{
    internal static byte[] WriteMessage(Image<Rgba32> image, string message)
    {
        byte[] messageBytes = Encoding.UTF8.GetBytes(message);
        byte[] lengthBytes = BitConverter.GetBytes(messageBytes.Length);

        StringBuilder binaryMessage = new StringBuilder();

        // First, encode the length (32 bits)
        foreach (byte lengthByte in lengthBytes)
        {
            string binaryByte = Convert.ToString(lengthByte, 2).PadLeft(8, '0');
            binaryMessage.Append(binaryByte);
        }

        // Then, encode the message
        foreach (byte messageByte in messageBytes)
        {
            string binaryByte = Convert.ToString(messageByte, 2).PadLeft(8, '0');
            binaryMessage.Append(binaryByte);
        }

        int bitCount = 0;

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                if (bitCount >= binaryMessage.Length)
                {
                    break;
                }

                Rgba32 pixel = image[x, y];

                // Clear the least significant bit of the alpha channel
                pixel.A &= 0xFE;

                // Write the message bit to the least significant bit of the alpha channel
                pixel.A |= (byte)(binaryMessage[bitCount] - '0');

                image[x, y] = pixel;

                bitCount++;
            }
            if (bitCount >= binaryMessage.Length)
            {
                break;
            }
        }

        using (MemoryStream outputStream = new MemoryStream())
        {
            image.SaveAsPng(outputStream);
            return outputStream.ToArray();
        }
    }
}