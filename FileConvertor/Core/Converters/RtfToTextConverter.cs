using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace FileConvertor.Core.Converters
{
    public class RtfToTextConverter : BaseConverter
    {
        public override string SourceFormat => "rtf";
        public override string TargetFormat => "txt";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                // Read RTF content
                using var reader = new StreamReader(sourceStream, Encoding.Default);
                string rtfContent = reader.ReadToEnd();

                // Strip RTF formatting to get plain text
                string plainText = StripRtfFormatting(rtfContent);

                // Write plain text
                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(plainText);
                writer.Flush();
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
                    // Handle escaped characters
                    if (i + 1 < rtf.Length)
                    {
                        char next = rtf[i + 1];
                        if (next == '\\' || next == '{' || next == '}')
                        {
                            sb.Append(next);
                            i++;
                            inControl = false;
                        }
                        else if (next == 'p' && i + 3 < rtf.Length && rtf.Substring(i, 4) == "\\par")
                        {
                            sb.AppendLine();
                            i += 3;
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
                    if (!inControl)
                    {
                        if (c != '\r' && c != '\n')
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
