using CSV_Reader.Common;
using ExcelReader.ExcelDocument;
using Logger;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using ED = ExcelReader.ExcelDocument.ExcelDocument;
namespace ExcelReader.Parser
{
    /// <summary>
    /// Парсер для документов Excel: .csv и .xlsx
    /// </summary>
    public class ExcelParser
    {

        #region Поля
        private Application xlApp = null;
        private Workbooks workbooks = null;
        private Workbook workbook = null;
        private HashSet<string> sheets;
        private int readCells;
        private int totalCells;
        private readonly Log log = new Log();
        #endregion

        #region Свойства
        public int ReadCells => this.readCells;
        public int TotalCells => this.totalCells;
        public Log Log => this.log;
        #endregion

        #region Методы
        public void OpenExcel(string path)
        {
            if (String.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к Excel-файлу.", nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(Common.Strings.Errors.fileNotFound, path);
            }

            this.CloseExcel();
            this.xlApp = new Application { DisplayAlerts = false };
            this.workbooks = this.xlApp.Workbooks;
            this.workbook = this.workbooks.Open(path, ReadOnly: true, IgnoreReadOnlyRecommended: true);
            this.sheets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Sheets workbookSheets = null;
            try
            {
                workbookSheets = this.workbook.Worksheets;
                for (int i = 1; i <= workbookSheets.Count; i++)
                {
                    Worksheet sheet = null;
                    try
                    {
                        sheet = workbookSheets[i] as Worksheet;
                        if (sheet != null)
                        {
                            _ = this.sheets.Add(sheet.Name);
                        }
                    }
                    finally
                    {
                        ReleaseComObject(sheet);
                    }
                }
            }
            finally
            {
                ReleaseComObject(workbookSheets);
            }
        }

        public void CloseExcel(string path = null)
        {
            if (this.workbook != null)
            {
                this.workbook.Close(false);
                ReleaseComObject(this.workbook);
                this.workbook = null;
            }

            if (this.workbooks != null)
            {
                this.workbooks.Close();
                ReleaseComObject(this.workbooks);
                this.workbooks = null;
            }

            if (this.xlApp != null)
            {
                this.xlApp.Quit();
                ReleaseComObject(this.xlApp);
                this.xlApp = null;
            }

            this.sheets = null;
        }
        public string GetCellData(string path, string sheetName, string colName, int rowNumber)
        {
            this.OpenExcel(path);

            string value = string.Empty;
            int colNumber = 0;

            try
            {
                if (this.sheets.Contains(sheetName))
                {
                    Worksheet worksheet = null;
                    Range range = null;
                    try
                    {
                        worksheet = this.workbook.Worksheets[sheetName] as Worksheet;
                        range = worksheet.UsedRange;

                        for (int i = 1; i <= range.Columns.Count; i++)
                        {
                            string colNameValue = this.GetCellData(range, 1, i);

                            if (String.Equals(colNameValue, colName, StringComparison.OrdinalIgnoreCase))
                            {
                                colNumber = i;
                                break;
                            }
                        }

                        if (colNumber == 0)
                        {
                            throw new ArgumentException($"Столбец '{colName}' не найден.", nameof(colName));
                        }

                        value = this.GetCellData(range, rowNumber, colNumber);
                    }
                    finally
                    {
                        ReleaseComObject(range);
                        ReleaseComObject(worksheet);
                    }
                }
            }
            finally
            {
                this.CloseExcel(path);
            }

            return value;
        }
        public string GetCellData(Range range, int rowIndex, int columnIndex)
        {
            if (range == null)
            {
                throw new ArgumentNullException(nameof(range));
            }

            Range cell = null;
            try
            {
                cell = range.Cells[rowIndex, columnIndex] as Range;
                return Convert.ToString(cell?.Value2) ?? String.Empty;
            }
            finally
            {
                ReleaseComObject(cell);
            }
        }
        public ED ParseCsv(string path, char separator = ';', bool isHasHeaders = true, bool isHasFieldsDescription = false)
        {
            var document = new ED(path);
            if (!File.Exists(path))
            {
                throw new Exception(Common.Strings.Errors.fileNotFound);
            }
            try
            {
                using (var reader = new StreamReader(path))
                {
                    #region Подсчет прогресса выполнения
                    this.totalCells = File.ReadLines(path).Count();
                    this.readCells = 0;
                    #endregion
                    for (int i = 0; !reader.EndOfStream; i++)
                    {
                        string line = reader.ReadLine() ?? string.Empty;
                        var values = line.Split(separator).ToList();
                        #region Вставка заголовков
                        if (i == 0)
                        {
                            if (isHasHeaders)
                            {
                                foreach (string value in values)
                                {
                                    document.Add(new ExcelField(value));
                                }
                            }
                            else
                            {
                                for (int j = 0; j < values.Count; j++)
                                {
                                    document.Add(new ExcelField(String.Format("Столбец #{0}", j), String.Empty, "Это автоматически сгенерированное название столбца"));
                                }
                                document.Add(new ExcelObject(document.Headers, values));
                            }
                        }
                        #endregion
                        #region Вставка описаний столбцов
                        else if (i == 1)
                        {
                            if (isHasFieldsDescription)
                            {
                                if (values.Count == document.HeadersCount)
                                {
                                    for (int j = 0; j < document.HeadersCount; j++)
                                    {
                                        document.Headers[j].Description = values[j];
                                    }
                                }
                            }
                            else
                            {
                                document.Add(new ExcelObject(document.Headers, values));
                            }
                        }
                        #endregion
                        #region Вставка обычной строки
                        else
                        {
                            try
                            {
                                for (int j = 0; j < values.Count; j++)
                                {
                                    values[j] = NormalizeCsvValue(values[j]);
                                }
                                document.Add(new ExcelObject(document.RowsCount, document.Headers, values));
                            }
                            catch (Exception ex)
                            {
                                this.Log.Add(new LogMessage(String.Format("Документ '{0}' Не удалось считать строку {1}", document.Title, i + 1), ex.Message));
                            }
                        }
                        #endregion
                        this.readCells++;
                    }
                }

                document.Sort();
            }
            catch (Exception ex)
            {
                this.Log.Add(new LogMessage(ex.Message, "", MessageType.Error));
            }
            return document;
        }
        public ED ParseXlsx(string path, string sheetName = "Лист1", bool isHasHeaders = true, bool isHasFieldsDescription = false)
        {
            var document = new ED(path);
            this.OpenExcel(path);
            try
            {
                if (this.sheets.Contains(sheetName))
                {
                    Worksheet worksheet = null;
                    Range range = null;
                    try
                    {
                        worksheet = this.workbook.Worksheets[sheetName] as Worksheet;
                        range = worksheet.UsedRange;
                        #region Подсчет прогресса выполнения
                        this.totalCells = range.Columns.Count * range.Rows.Count;
                        this.readCells = 0;
                        #endregion
                        #region Запись строк в документ
                        #region Получение заголовков таблицы
                        if (range.Rows.Count > 0)
                        {

                            for (int j = 1; j <= range.Columns.Count; j++)
                            {
                                if (isHasHeaders)
                                {
                                    document.Add(new ExcelField(this.GetCellData(range, 1, j)));
                                }
                                else
                                {
                                    document.Add(new ExcelField(String.Format("Столбец {0}", j)));
                                }
                                this.readCells++;
                            }
                        }
                        #endregion
                        // Excel Interop is COM/STA based; reading cells in parallel can hang VSTest and leave Excel.exe alive.
                        for (int i = 2; i <= range.Rows.Count; i++)
                        {
                            #region Получение описаний столбцов
                            if (i == 2 && isHasFieldsDescription)
                            {
                                if (range.Columns.Count != document.HeadersCount)
                                {
                                    throw new Exception(Common.Strings.Errors.headersCountNotMatch);
                                }
                                for (int j = 1; j <= range.Columns.Count; j++)
                                {
                                    document.Headers[j - 1].Description = this.GetCellData(range, i, j);
                                    this.readCells++;
                                }
                            }
                            #endregion
                            #region Вставка обычной строки
                            else
                            {
                                if (range.Columns.Count != document.HeadersCount)
                                {
                                    throw new Exception(Common.Strings.Errors.headersCountNotMatch);
                                }
                                var @object = new ExcelObject(i - 2);
                                for (int j = 1; j <= range.Columns.Count; j++)
                                {
                                    @object.Add(new ExcelField(document.Headers[j - 1].Title, this.GetCellData(range, i, j), document.Headers[j - 1].Description));
                                    this.readCells++;
                                }
                                document.Add(@object);
                            }
                            #endregion
                        }
                        #endregion
                    }
                    finally
                    {
                        ReleaseComObject(range);
                        ReleaseComObject(worksheet);
                    }
                }
            }
            finally
            {
                this.CloseExcel(path);
            }

            document.Sort();
            return document;
        }
        public ED Parse(string path, char separator = ';', string sheetName = "Лист1", bool isHasHeaders = true, bool isHasFieldsDescription = false)
        {
            this.Log.Clear();
            ED document = null;
            string extension = Path.GetExtension(path);
            try
            {
                if (String.Equals(extension, Common.Strings.Extensions.csv, StringComparison.OrdinalIgnoreCase))
                {
                    document = this.ParseCsv(path, separator, isHasHeaders, isHasFieldsDescription);
                }
                else if (String.Equals(extension, Common.Strings.Extensions.xlsx, StringComparison.OrdinalIgnoreCase))
                {
                    document = this.ParseXlsx(path, sheetName, isHasHeaders, isHasFieldsDescription);
                }
                else
                {
                    this.Log.Add(new LogMessage($"Расширение файла '{extension}' не поддерживается.", type: MessageType.Error));
                }
            }
            catch (Exception ex)
            {
                this.Log.Add(ex.Message);
            }
            return document;
        }

        private static string NormalizeCsvValue(string value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return value ?? String.Empty;
            }

            if (Double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out _)
                || Double.TryParse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _))
            {
                return value.Replace(",", ".");
            }

            return value;
        }

        private static void ReleaseComObject(object comObject)
        {
            if (comObject != null && Marshal.IsComObject(comObject))
            {
                _ = Marshal.FinalReleaseComObject(comObject);
            }
        }
        #endregion

        #region Конструкторы/Деструкторы

        #endregion

        #region Операторы

        #endregion

        #region Обработчики событий

        #endregion


    }
}
