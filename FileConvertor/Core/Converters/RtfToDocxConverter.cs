using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FileConvertor.Core.Converters
{
    public class RtfToDocxConverter : BaseConverter
    {
        public override string SourceFormat => "rtf";
        public override string TargetFormat => "docx";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                // Read RTF content
                using var reader = new StreamReader(sourceStream, Encoding.Default);
                string rtfContent = reader.ReadToEnd();

                // Strip RTF formatting to get plain text
                string plainText = StripRtfFormatting(rtfContent);

                // Create DOCX
                using var wordDocument = WordprocessingDocument.Create(targetStream, WordprocessingDocumentType.Document);
                wordDocument.AddMainDocumentPart();
                var mainPart = wordDocument.MainDocumentPart!;

                mainPart.Document = new Document();
                var body = new Body();

                // Add paragraphs
                var lines = plainText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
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

        private string StripRtfFormatting(string rtf)
        {
            if (string.IsNullOrEmpty(rtf))
                return string.Empty;

            var sb = new StringBuilder();
            bool inControl = false;

            for (int i = 0; i < rtf.Length; i++)
            {
                char c = rtf[i];

                if (c == '\\')
                {
                    inControl = true;
                    if (i + 1 < rtf.Length)
                    {
                        char next = rtf[i + 1];
                        if (next == '\\' || next == '{' || next == '}')
                        {
                            sb.Append(next);
                            i++;
                            inControl = false;
                        }
                    }
                }
                else if (c == '{' || c == '}')
                {
                    inControl = false;
                }
                else if (c == ' ' || c == '\n' || c == '\r')
                {
                    if (!inControl)
                    {
                        sb.Append(c);
                    }
                    inControl = false;
                }
                else if (!inControl)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Trim();
        }
    }
}
