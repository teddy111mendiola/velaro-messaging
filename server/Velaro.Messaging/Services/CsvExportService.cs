using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Velaro.Messaging.Services;

public class CsvExportService
{
    public MemoryStream ToCsvStream<T>(int siteId, IEnumerable<T> data, string fileName)
    {
        var csv = new StringBuilder();
        var properties = typeof(T).GetProperties();

        // Write header
        csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));

        // Write data
        foreach (var item in data)
        {
            var values = properties.Select(p => p.GetValue(item)?.ToString() ?? string.Empty);
            //escape commas and other special characters
            values = values.Select(v => v.Contains(",") || v.Contains("\"") ? $"\"{v.Replace("\"", "\"\"")}\"" : v);

            csv.AppendLine(string.Join(",", values));
        }

        return new MemoryStream(Encoding.UTF8.GetBytes(csv.ToString()));
    }
}