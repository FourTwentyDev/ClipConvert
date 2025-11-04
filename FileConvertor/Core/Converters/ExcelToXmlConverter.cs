using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using ClosedXML.Excel;

namespace FileConvertor.Core.Converters
{
    public class ExcelToXmlConverter : BaseConverter
    {
        public override string SourceFormat => "xlsx";
        public override string TargetFormat => "xml";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var workbook = new XLWorkbook(sourceStream);
                var worksheet = workbook.Worksheet(1);

                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    Encoding = Encoding.UTF8
                };

                using var writer = XmlWriter.Create(targetStream, settings);

                writer.WriteStartDocument();
                writer.WriteStartElement("Workbook");
                writer.WriteStartElement("Worksheet");

                var headerRow = worksheet.Row(1);
                var headers = new System.Collections.Generic.List<string>();

                // Get headers
                foreach (var cell in headerRow.CellsUsed())
                {
                    headers.Add(cell.GetValue<string>());
                }

                // Write rows
                foreach (var row in worksheet.RowsUsed().Skip(1))
                {
                    writer.WriteStartElement("Row");

                    var colIndex = 0;
                    foreach (var cell in row.CellsUsed())
                    {
                        if (colIndex < headers.Count)
                        {
                            writer.WriteStartElement(SanitizeXmlName(headers[colIndex]));
                            writer.WriteString(cell.GetValue<string>());
                            writer.WriteEndElement();
                        }
                        colIndex++;
                    }

                    writer.WriteEndElement(); // Row
                }

                writer.WriteEndElement(); // Worksheet
                writer.WriteEndElement(); // Workbook
                writer.WriteEndDocument();
            });
        }

        private string SanitizeXmlName(string name)
        {
            // Replace invalid XML characters
            var sanitized = name.Replace(" ", "_")
                               .Replace("-", "_")
                               .Replace(".", "_");

            // Ensure it starts with a letter or underscore
            if (!char.IsLetter(sanitized[0]) && sanitized[0] != '_')
            {
                sanitized = "_" + sanitized;
            }

            return sanitized;
        }
    }
}
