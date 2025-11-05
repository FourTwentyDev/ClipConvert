using System;
using System.IO;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Png;

namespace FileConvertor.Core.Converters
{
    public class WebpToPngConverter : BaseConverter
    {
        public override string SourceFormat => "webp";
        public override string TargetFormat => "png";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var image = Image.Load(sourceStream);
                image.Save(targetStream, new PngEncoder());
            });
        }
    }
}
