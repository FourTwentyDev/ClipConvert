using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FileConvertor.Core.Converters
{
    public class HtmlToDocxConverter : BaseConverter
    {
        public override string SourceFormat => "html";
        public override string TargetFormat => "docx";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamReader(sourceStream, Encoding.UTF8);
                var html = reader.ReadToEnd();

                // Strip HTML tags for basic conversion
                var plainText = StripHtmlTags(html);

                // Create DOCX
                using var wordDocument = WordprocessingDocument.Create(targetStream, WordprocessingDocumentType.Document);
                wordDocument.AddMainDocumentPart();
                var mainPart = wordDocument.MainDocumentPart!;

                mainPart.Document = new Document();
                var body = new Body();

                // Split into paragraphs
                var lines = plainText.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var paragraph = new Paragraph();
                        var run = new Run();
                        run.Append(new Text(line.Trim()));
                        paragraph.Append(run);
                        body.Append(paragraph);
                    }
                }

                mainPart.Document.Append(body);
                mainPart.Document.Save();
            });
        }

        private string StripHtmlTags(string html)
        {
            // Remove script and style tags with content
            html = Regex.Replace(html, @"<script[^>]*>.*?</script>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"<style[^>]*>.*?</style>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Convert line breaks
            html = Regex.Replace(html, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"</p>", "\n", RegexOptions.IgnoreCase);
            html = Regex.Replace(html, @"</div>", "\n", RegexOptions.IgnoreCase);

            // Remove all HTML tags
            html = Regex.Replace(html, @"<[^>]+>", "");

            // Decode HTML entities
            html = System.Net.WebUtility.HtmlDecode(html);

            return html;
        }
    }
}
