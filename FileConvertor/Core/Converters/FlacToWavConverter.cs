using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;

namespace FileConvertor.Core.Converters
{
    public class FlacToWavConverter : BaseConverter
    {
        public override string SourceFormat => "flac";
        public override string TargetFormat => "wav";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamMediaFoundationReader(sourceStream);
                WaveFileWriter.WriteWavFileToStream(targetStream, reader);
            });
        }
    }
}
