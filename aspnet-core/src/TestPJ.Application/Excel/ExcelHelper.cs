using OfficeOpenXml;
using OfficeOpenXml.Core.ExcelPackage;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TestPJ.Excel
{
    public interface IExcelHelper
    {
        byte[] ExportToExcel<T>(List<T> data, string sheetName, Dictionary<string, string> columnMappings);
        List<Dictionary<string, string>> ImportFromExcel(Stream fileStream);
        List<List<string>> ImportFromExcelByPosition(Stream fileStream);
    }

    public class ExcelHelper : IExcelHelper
    {
        public byte[] ExportToExcel<T>(List<T> data, string sheetName, Dictionary<string, string> columnMappings)
        {
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(sheetName);

                // Write headers
                var properties = typeof(T).GetProperties();
                var headers = columnMappings.Keys.ToArray();
                var mappedProperties = columnMappings.Values.ToArray();

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Write data
                int row = 2;
                foreach (var item in data)
                {
                    for (int col = 0; col < mappedProperties.Length; col++)
                    {
                        var property = properties.FirstOrDefault(p => p.Name == mappedProperties[col]);
                        if (property != null)
                        {
                            var value = property.GetValue(item);
                            worksheet.Cells[row, col + 1].Value = value?.ToString() ?? "";
                        }
                    }
                    row++;
                }

                // Auto-fit columns
                worksheet.Cells.AutoFitColumns();

                return package.GetAsByteArray();
            }
        }

        public List<Dictionary<string, string>> ImportFromExcel(Stream fileStream)
        {
            var result = new List<Dictionary<string, string>>();

            using (var package = new OfficeOpenXml.ExcelPackage(fileStream))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null) return result;

                var headers = new List<string>();
                for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                {
                    headers.Add(worksheet.Cells[1, col].Value?.ToString() ?? "");
                }

                for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                {
                    var rowData = new Dictionary<string, string>();
                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                    {
                        var header = headers[col - 1];
                        var value = worksheet.Cells[row, col].Value?.ToString() ?? "";
                        rowData[header] = value;
                    }
                    result.Add(rowData);
                }
            }

            return result;
        }

        public List<List<string>> ImportFromExcelByPosition(Stream fileStream)
        {
            var result = new List<List<string>>();

            using (var package = new OfficeOpenXml.ExcelPackage(fileStream))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null) return result;

                int rows = worksheet.Dimension.Rows;
                int cols = worksheet.Dimension.Columns;

                // Detect if first row looks like header; if yes, start from row 2, else from row 1
                var possibleHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Tên sách","Tác giả","Thể loại","Tên người mượn","Ngày mượn","Ngày trả","Trạng thái","Số lượng",
                    "BookName","Author","Category","BorrowName","BorrowDate","ReturnDate","Status","Quanlity","Quantity","Name"
                };
                bool firstRowIsHeader = false;
                for (int c = 1; c <= cols; c++)
                {
                    var v = worksheet.Cells[1, c].Value?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(v) && possibleHeaders.Contains(v))
                    {
                        firstRowIsHeader = true;
                        break;
                    }
                }

                int startRow = firstRowIsHeader ? 2 : 1;

                for (int row = startRow; row <= rows; row++)
                {
                    var rowData = new List<string>(cols);
                    for (int col = 1; col <= cols; col++)
                    {
                        var value = worksheet.Cells[row, col].Value?.ToString() ?? "";
                        rowData.Add(value);
                    }
                    result.Add(rowData);
                }
            }

            return result;
        }
    }
}

