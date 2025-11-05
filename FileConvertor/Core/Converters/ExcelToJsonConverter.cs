using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ClosedXML.Excel;

namespace FileConvertor.Core.Converters
{
    public class ExcelToJsonConverter : BaseConverter
    {
        public override string SourceFormat => "xlsx";
        public override string TargetFormat => "json";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var workbook = new XLWorkbook(sourceStream);
                var worksheet = workbook.Worksheet(1);

                var data = new List<Dictionary<string, object>>();
                var headerRow = worksheet.Row(1);
                var headers = new List<string>();

                // Get headers
                foreach (var cell in headerRow.CellsUsed())
                {
                    headers.Add(cell.GetValue<string>());
                }

                // Get data rows
                foreach (var row in worksheet.RowsUsed().Skip(1))
                {
                    var rowData = new Dictionary<string, object>();
                    var colIndex = 0;

                    foreach (var cell in row.CellsUsed())
                    {
                        if (colIndex < headers.Count)
                        {
                            var value = cell.Value;
                            rowData[headers[colIndex]] = value.IsBlank ? null : value.ToString();
                        }
                        colIndex++;
                    }

                    data.Add(rowData);
                }

                // Write JSON
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                using var writer = new StreamWriter(targetStream, Encoding.UTF8);
                writer.Write(json);
                writer.Flush();
            });
        }
    }
}
