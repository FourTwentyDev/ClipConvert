using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FileConvertor.Core.Converters
{
    public class CsvToJsonConverter : BaseConverter
    {
        public override string SourceFormat => "csv";
        public override string TargetFormat => "json";

        public override async Task ConvertAsync(Stream sourceStream, Stream targetStream)
        {
            await Task.Run(() =>
            {
                using var reader = new StreamReader(sourceStream, Encoding.UTF8);
                var data = new List<Dictionary<string, string>>();

                // Read header
                var headerLine = reader.ReadLine();
                if (string.IsNullOrEmpty(headerLine))
                    return;

                var headers = ParseCsvLine(headerLine);

                // Read data
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                        continue;

                    var values = ParseCsvLine(line);
                    var rowData = new Dictionary<string, string>();

                    for (int i = 0; i < Math.Min(headers.Count, values.Count); i++)
                    {
                        rowData[headers[i]] = values[i];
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

        private List<string> ParseCsvLine(string line)
        {
            var values = new List<string>();
            var currentValue = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(currentValue.ToString());
                    currentValue.Clear();
                }
                else
                {
                    currentValue.Append(c);
                }
            }

            values.Add(currentValue.ToString());
            return values;
        }
    }
}
