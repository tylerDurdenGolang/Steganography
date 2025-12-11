using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Metadata.Profiles.Exif;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.Text;

namespace Steganography.Service.Algorithms.Metadata;

internal static class MetadataReader
{
    internal static string ReadMessageFromImage(Image<Rgba32> image)
    {
        // Получаем ExifProfile изображения
        ExifProfile profile = image.Metadata.ExifProfile;
        if (profile == null)
        {
            return "";
        }

        // Пытаемся получить пользовательский комментарий
        if (!profile.TryGetValue(ExifTag.UserComment, out var value))
        {
            return "";
        }

        // Предполагаем, что комментарий - это первое значение
        var userComment = value.GetValue();
        if (userComment == null)
        {
            return "";
        }

        // Конвертируем комментарий в строку
        return userComment.ToString();
    }
}