using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FileConvertor.Core.Converters
{
    public class TextToDocxConverter : BaseConverter
    {
        public override string SourceFormat => "txt";
        public override string TargetFormat => "docx";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamReader(sourceStream, Encoding.UTF8);
                var text = reader.ReadToEnd();

                using var wordDocument = WordprocessingDocument.Create(targetStream, WordprocessingDocumentType.Document);
                wordDocument.AddMainDocumentPart();
                var mainPart = wordDocument.MainDocumentPart!;

                mainPart.Document = new Document();
                var body = new Body();

                var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.None);
                foreach (var line in lines)
                {
                    var paragraph = new Paragraph();
                    var run = new Run();
                    run.Append(new Text(line));
                    paragraph.Append(run);
                    body.Append(paragraph);
                }

                mainPart.Document.Append(body);
                mainPart.Document.Save();
            });
        }
    }
}
