using System;
using System.IO;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Ico;
using SixLabors.ImageSharp.Processing;

namespace FileConvertor.Core.Converters
{
    public class PngToIcoConverter : BaseConverter
    {
        public override string SourceFormat => "png";
        public override string TargetFormat => "ico";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var image = Image.Load(sourceStream);

                // Resize to standard icon sizes if needed
                if (image.Width > 256 || image.Height > 256)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(256, 256),
                        Mode = ResizeMode.Max
                    }));
                }

                image.Save(targetStream, new IcoEncoder());
            });
        }
    }
}
