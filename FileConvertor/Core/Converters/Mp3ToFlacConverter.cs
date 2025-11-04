using System;
using System.IO;
using System.Threading.Tasks;
using Xabe.FFmpeg;

namespace FileConvertor.Core.Converters
{
    public class Mp3ToFlacConverter : BaseConverter
    {
        public override string SourceFormat => "mp3";
        public override string TargetFormat => "flac";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            // Create temporary files for FFmpeg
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
                var audioStream = mediaInfo.AudioStreams.FirstOrDefault();

                if (audioStream != null)
                {
                    await FFmpeg.Conversions.New()
                        .AddStream(audioStream)
                        .SetOutput(tempOutput)
                        .Start();

                    // Copy result to target stream
                    using var outputFile = File.OpenRead(tempOutput);
                    await outputFile.CopyToAsync(targetStream);
                }
            }
            finally
            {
                // Clean up temp files
                if (File.Exists(tempInput)) File.Delete(tempInput);
                if (File.Exists(tempOutput)) File.Delete(tempOutput);
            }
        }
    }
}
