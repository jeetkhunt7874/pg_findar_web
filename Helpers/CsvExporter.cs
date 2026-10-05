using System.Collections.Generic;
using System.Text;
using System.Web;

namespace pg_findar.Helpers
{
    public static class CsvExporter
    {
        /// <summary>Streams a CSV file to the browser as a download.</summary>
        public static void Send(HttpResponse response, string fileName, string[] headers, IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", Escape(headers)));
            foreach (string[] row in rows) sb.AppendLine(string.Join(",", Escape(row)));

            response.Clear();
            response.ContentType = "text/csv";
            response.ContentEncoding = new UTF8Encoding(true);
            response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            response.Write(sb.ToString());
            response.Flush();
            response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        private static string[] Escape(string[] fields)
        {
            var result = new string[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                string f = fields[i] ?? string.Empty;
                if (f.Contains(",") || f.Contains("\"") || f.Contains("\n"))
                {
                    f = "\"" + f.Replace("\"", "\"\"") + "\"";
                }
                result[i] = f;
            }
            return result;
        }
    }
}
