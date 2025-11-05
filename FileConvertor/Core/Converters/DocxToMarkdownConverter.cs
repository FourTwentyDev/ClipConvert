using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FileConvertor.Core.Converters
{
    public class DocxToMarkdownConverter : BaseConverter
    {
        public override string SourceFormat => "docx";
        public override string TargetFormat => "md";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                var markdown = new StringBuilder();

                using (var wordDocument = WordprocessingDocument.Open(sourceStream, false))
                {
                    var body = wordDocument.MainDocumentPart?.Document.Body;

                    if (body != null)
                    {
                        foreach (var element in body.Elements())
                        {
                            if (element is Paragraph paragraph)
                            {
                                var text = paragraph.InnerText;

                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    // Check if it's a heading
                                    var styleId = paragraph.ParagraphProperties?.ParagraphStyleId?.Val?.Value;

                                    if (styleId != null && styleId.StartsWith("Heading"))
                                    {
                                        var level = 1;
                                        if (styleId.Length > 7 && char.IsDigit(styleId[7]))
                                        {
                                            level = int.Parse(styleId[7].ToString());
                                        }

                                        markdown.AppendLine($"{new string('#', level)} {text}");
                                    }
                                    else
                                    {
                                        markdown.AppendLine(text);
                                    }

                                    markdown.AppendLine();
                                }
                            }
                        }
                    }
                }

                // Write markdown to stream
                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(markdown.ToString().TrimEnd());
                writer.Flush();
            });
        }
    }
}
