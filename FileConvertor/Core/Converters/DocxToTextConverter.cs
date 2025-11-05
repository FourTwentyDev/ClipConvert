using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;

namespace FileConvertor.Core.Converters
{
    public class DocxToTextConverter : BaseConverter
    {
        public override string SourceFormat => "docx";
        public override string TargetFormat => "txt";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var wordDocument = WordprocessingDocument.Open(sourceStream, false);
                var body = wordDocument.MainDocumentPart?.Document.Body;

                var text = body?.InnerText ?? string.Empty;

                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(text);
                writer.Flush();
            });
        }
    }
}
