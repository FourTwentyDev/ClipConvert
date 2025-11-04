using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace FileConvertor.Core.Converters
{
    public class JpgToGifConverter : BaseConverter
    {
        public override string SourceFormat => "jpg";
        public override string TargetFormat => "gif";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                var decoder = new JpegBitmapDecoder(sourceStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                var encoder = new GifBitmapEncoder();

                encoder.Frames.Add(BitmapFrame.Create(decoder.Frames[0]));
                encoder.Save(targetStream);
            });
        }
    }
}
