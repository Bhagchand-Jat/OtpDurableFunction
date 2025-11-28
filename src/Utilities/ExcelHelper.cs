using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtpDurableFunction.Utilities
    {
    public static class ExcelHelper
        {
        public static byte[] BuildExcelFromJson(IEnumerable<IDictionary<string, object?>> rows, string sheetName = "Results")
            {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(sheetName);

            var list = rows.ToList();
            if (!list.Any())
                {
                ws.Cell(1, 1).Value = "NoRows";
                }
            else
                {
                var headers = list[0].Keys.ToList();
                for (int c = 0; c < headers.Count; c++)
                    ws.Cell(1, c + 1).Value = headers[c];

                for (int r = 0; r < list.Count; r++)
                    {
                    var item = list[r];
                    for (int c = 0; c < headers.Count; c++)
                        {
                        var v = item.TryGetValue(headers[c], out var val) ? val : null;
                        ws.Cell(r + 2, c + 1).Value = v?.ToString() ?? string.Empty;
                        }
                    }

                ws.Columns().AdjustToContents();
                }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
            }
        }
    }
