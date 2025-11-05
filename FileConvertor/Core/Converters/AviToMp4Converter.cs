using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xabe.FFmpeg;

namespace FileConvertor.Core.Converters
{
    public class AviToMp4Converter : BaseConverter
    {
        public override string SourceFormat => "avi";
        public override string TargetFormat => "mp4";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            var tempInput = Path.GetTempFileName();
            var tempOutput = Path.GetTempFileName();

            try
            {
                // Write source stream to temp file
                using (var fileStream = File.Create(tempInput))
                {
                    await sourceStream.CopyToAsync(fileStream);
                }

                // Convert using FFmpeg
                var mediaInfo = await FFmpeg.GetMediaInfo(tempInput);
                var conversion = FFmpeg.Conversions.New();

                if (mediaInfo.VideoStreams.Any())
                    conversion.AddStream(mediaInfo.VideoStreams.First());

                if (mediaInfo.AudioStreams.Any())
                    conversion.AddStream(mediaInfo.AudioStreams.First());

                await conversion
                    .SetOutput(tempOutput)
                    .Start();

                // Copy result to target stream
                using var outputFile = File.OpenRead(tempOutput);
                await outputFile.CopyToAsync(targetStream);
            }
            finally
            {
                if (File.Exists(tempInput)) File.Delete(tempInput);
                if (File.Exists(tempOutput)) File.Delete(tempOutput);
            }
        }
    }
}
