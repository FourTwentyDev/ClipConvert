using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace FileConvertor.Core.Converters
{
    public class GifToPngConverter : BaseConverter
    {
        public override string SourceFormat => "gif";
        public override string TargetFormat => "png";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                var decoder = new GifBitmapDecoder(sourceStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                var encoder = new PngBitmapEncoder();

                // Convert first frame (for animated GIFs, convert first frame)
                encoder.Frames.Add(BitmapFrame.Create(decoder.Frames[0]));
                encoder.Save(targetStream);
            });
        }
    }
}
