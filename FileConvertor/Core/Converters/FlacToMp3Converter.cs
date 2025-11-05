using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;
using NAudio.Lame;

namespace FileConvertor.Core.Converters
{
    public class FlacToMp3Converter : BaseConverter
    {
        public override string SourceFormat => "flac";
        public override string TargetFormat => "mp3";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamMediaFoundationReader(sourceStream);
                using var writer = new LameMP3FileWriter(targetStream, reader.WaveFormat, 128);
                reader.CopyTo(writer);
            });
        }
    }
}
