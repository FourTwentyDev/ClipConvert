using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace FileConvertor.Core.Converters
{
    public class TiffToJpgConverter : BaseConverter
    {
        public override string SourceFormat => "tiff";
        public override string TargetFormat => "jpg";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                var decoder = new TiffBitmapDecoder(sourceStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                var encoder = new JpegBitmapEncoder { QualityLevel = 90 };

                encoder.Frames.Add(BitmapFrame.Create(decoder.Frames[0]));
                encoder.Save(targetStream);
            });
        }
    }
}
