using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Font;
using iText.IO.Font.Constants;

namespace FileConvertor.Core.Converters
{
    public class RtfToPdfConverter : BaseConverter
    {
        public override string SourceFormat => "rtf";
        public override string TargetFormat => "pdf";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                // Read RTF content
                using var reader = new StreamReader(sourceStream, Encoding.Default);
                string rtfContent = reader.ReadToEnd();

                // Strip RTF formatting to get plain text (basic implementation)
                string plainText = StripRtfFormatting(rtfContent);

                // Create PDF
                using var writer = new PdfWriter(targetStream);
                writer.SetCloseStream(false);
                using var pdf = new PdfDocument(writer);
                using var document = new Document(pdf);

                var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                var paragraph = new Paragraph(plainText)
                    .SetFont(font)
                    .SetFontSize(12);

                document.Add(paragraph);
            });
        }

        private string StripRtfFormatting(string rtf)
        {
            if (string.IsNullOrEmpty(rtf))
                return string.Empty;

            var sb = new StringBuilder();
            bool inControl = false;
            bool inGroup = false;

            for (int i = 0; i < rtf.Length; i++)
            {
                char c = rtf[i];

                if (c == '\\')
                {
                    inControl = true;
                    // Check for special characters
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
                else if (c == '{')
                {
                    inGroup = true;
                    inControl = false;
                }
                else if (c == '}')
                {
                    inGroup = false;
                    inControl = false;
                }
                else if (c == ' ' || c == '\n' || c == '\r')
                {
                    if (inControl)
                    {
                        inControl = false;
                    }
                    else if (!inGroup || rtf[i - 1] == '}')
                    {
                        if (c == '\n' || c == '\r')
                            sb.Append(' ');
                        else
                            sb.Append(c);
                    }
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
