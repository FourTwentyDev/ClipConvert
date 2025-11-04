using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace FileConvertor.Core.Converters
{
    public class PdfToMarkdownConverter : BaseConverter
    {
        public override string SourceFormat => "pdf";
        public override string TargetFormat => "md";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                var memoryStream = new MemoryStream();
                sourceStream.CopyTo(memoryStream);
                memoryStream.Position = 0;

                var markdown = new StringBuilder();

                using (var document = PdfDocument.Open(memoryStream))
                {
                    for (var i = 1; i <= document.NumberOfPages; i++)
                    {
                        var page = document.GetPage(i);
                        var text = page.Text;

                        // Add page separator
                        if (i > 1)
                        {
                            markdown.AppendLine("\n---\n");
                        }

                        // Add page content
                        markdown.AppendLine($"## Page {i}\n");
                        markdown.AppendLine(text);
                    }
                }

                // Write markdown to stream
                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(markdown.ToString());
                writer.Flush();
            });
        }
    }
}
