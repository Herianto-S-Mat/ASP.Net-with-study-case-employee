using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using ExcelDataReader;
using OfficeOpenXml;

namespace EmployeeBackend.Utils
{
    public static class ExcelUtils
    {
        private static readonly HashSet<string> _validExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".xls", ".xlsx", ".xlsb"
        };

        /// <summary>
        /// Parse Excel menjadi DataSet (tiap sheet -> DataTable).
        /// </summary>
        public static DataSet ParseExcel(Stream fileStream, string fileName)
        {
            ValidateFileExtension(fileName);

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateReader(fileStream);
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            return result;
        }

        /// <summary>
        /// Parse Excel langsung ke List of T, dengan validasi header.
        /// </summary>
        public static List<T> ParseExcelToObjects<T>(Stream fileStream, string fileName) where T : new()
        {
            var dataSet = ParseExcel(fileStream, fileName);

            if (dataSet.Tables.Count == 0)
                throw new InvalidOperationException("Excel tidak memiliki worksheet yang bisa dibaca.");

            var table = dataSet.Tables[0]; // ambil sheet pertama

            // Ambil header dari Excel
            var headers = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            // Ambil properti dari object T
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Validasi header
            foreach (var prop in props)
            {
                if (!headers.Contains(prop.Name, StringComparer.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Kolom '{prop.Name}' tidak ditemukan di file Excel. Pastikan header sesuai properti object."
                    );
                }
            }

            // Konversi row → object
            var list = new List<T>();
            foreach (DataRow row in table.Rows)
            {
                var obj = new T();
                foreach (var prop in props)
                {
                    var value = row[prop.Name];
                    if (value == DBNull.Value) continue;

                    try
                    {
                        var convertedValue = Convert.ChangeType(value, prop.PropertyType);
                        prop.SetValue(obj, convertedValue);
                    }
                    catch
                    {
                        throw new InvalidCastException(
                            $"Gagal mengonversi nilai '{value}' ke properti '{prop.Name}' dengan tipe {prop.PropertyType.Name}."
                        );
                    }
                }
                list.Add(obj);
            }

            return list;
        }

        public static MemoryStream CreateExcelFromObjects<T>(List<T> objects, string sheetName) where T : class
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(sheetName);

            var properties = typeof(T).GetProperties();

            // Headers
            for (int i = 0; i < properties.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = properties[i].Name;
            }

            // Data
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = 0; j < properties.Length; j++)
                {
                    worksheet.Cells[i + 2, j + 1].Value = properties[j].GetValue(objects[i]);
                }
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            return stream;
        }

        public static MemoryStream CreateExcelWithNestedObjects<T>(List<T> objects, string sheetName) where T : class
        {
            // TODO: Implement this method to handle nested objects with merged cells.
            throw new NotImplementedException();
        }


        /// <summary>
        /// Cek apakah ekstensi file valid.
        /// </summary>
        private static void ValidateFileExtension(string fileName)
        {
            var ext = Path.GetExtension(fileName);
            if (!_validExtensions.Contains(ext))
            {
                throw new NotSupportedException(
                    $"Format file '{ext}' tidak didukung. Hanya mendukung: {string.Join(", ", _validExtensions)}"
                );
            }
        }
    }
}
