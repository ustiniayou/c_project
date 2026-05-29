using System;
using System.Collections.Generic;
using System.IO;

namespace AviaTechAnaliz
{
    /// <summary>
    /// DatasetLoader — загружает данные из Excel-файла датасета.
    ///
    /// НАЗНАЧЕНИЕ: этот класс соединяет реальный датасет с ChartManager-ом.
    /// Разработчик, отвечающий за данные, заполняет метод LoadAll().
    ///
    /// ЗАВИСИМОСТЬ: добавь NuGet-пакет EPPlus (или ClosedXML):
    ///   Tools → NuGet Package Manager → "EPPlus" → Install
    /// </summary>
    public static class DatasetLoader
    {
        // Путь к файлу датасета — поменяй на реальный
        private static readonly string DATASET_PATH =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                         "Data", "aircraft_maintenance_dataset_200.xlsx");

        // ────────────────────────────────────────────────────────────────────
        // МОДЕЛЬ СТРОКИ ДАТАСЕТА
        // ────────────────────────────────────────────────────────────────────
        public class MaintenanceRecord
        {
            public int Number { get; set; }   // № строки
            public string AircraftType { get; set; }   // Тип ВС
            public string Category { get; set; }   // Категория / Узел
            public string Part { get; set; }   // Тип обслуживания / Деталь
            public string IntervalFH { get; set; }   // Интервал (FH)
            public string IntervalFC { get; set; }   // Интервал (FC)
            public string CalendarTerm { get; set; }   // Календарный срок
            public string LifeLimit { get; set; }   // Средний срок службы

            /// <summary>Для отображения в DataGridView</summary>
            public object[] ToArray() => new object[]
            {
                Number, AircraftType, Category, Part,
                IntervalFH, IntervalFC, CalendarTerm, LifeLimit
            };
        }

        // ────────────────────────────────────────────────────────────────────
        // ЗАГРУЗКА ВСЕХ ЗАПИСЕЙ (заглушка — замени на EPPlus или ClosedXML)
        // ────────────────────────────────────────────────────────────────────
        /// <summary>
        /// Возвращает все записи из датасета.
        ///
        /// Пример подключения через ClosedXML:
        ///   using ClosedXML.Excel;
        ///   using var wb = new XLWorkbook(DATASET_PATH);
        ///   var ws = wb.Worksheet(1);
        ///   foreach (var row in ws.RowsUsed().Skip(1)) { ... }
        /// </summary>
        public static List<MaintenanceRecord> LoadAll()
        {
            // TODO: замени заглушку реальным чтением Excel
            // Пример с EPPlus:
            // var records = new List<MaintenanceRecord>();
            // using var package = new ExcelPackage(new FileInfo(DATASET_PATH));
            // var ws = package.Workbook.Worksheets[0];
            // for (int row = 2; row <= ws.Dimension.Rows; row++)
            // {
            //     records.Add(new MaintenanceRecord
            //     {
            //         Number       = int.Parse(ws.Cells[row, 1].Text),
            //         AircraftType = ws.Cells[row, 2].Text,
            //         Category     = ws.Cells[row, 3].Text,
            //         Part         = ws.Cells[row, 4].Text,
            //         IntervalFH   = ws.Cells[row, 5].Text,
            //         IntervalFC   = ws.Cells[row, 6].Text,
            //         CalendarTerm = ws.Cells[row, 7].Text,
            //         LifeLimit    = ws.Cells[row, 8].Text
            //     });
            // }
            // return records;

            // Пока — возвращаем пустой список
            return new List<MaintenanceRecord>();
        }

        // ────────────────────────────────────────────────────────────────────
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ CHARTMANAGER
        // ────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Получить значение A-Check (FH) для заданного типа ВС.
        /// ChartManager вызывает этот метод вместо статического массива.
        /// </summary>
        public static double GetACheckFH(string aircraftType)
        {
            var all = LoadAll();
            foreach (var r in all)
            {
                if (r.AircraftType == aircraftType && r.Part == "A-Check")
                {
                    if (double.TryParse(r.IntervalFH.Split('-')[0], out double v))
                        return v;
                }
            }
            return 0;
        }

        /// <summary>
        /// Получить Life Limit двигателя для заданного типа ВС (в FH).
        /// </summary>
        public static double GetEngineLifeLimit(string aircraftType)
        {
            var all = LoadAll();
            foreach (var r in all)
            {
                if (r.AircraftType == aircraftType
                    && r.Category == "Двигатель"
                    && r.Part.Contains("Overhaul"))
                {
                    string raw = r.LifeLimit.Replace(" FH", "").Replace(" ", "");
                    if (double.TryParse(raw, out double v))
                        return v;
                }
            }
            return 0;
        }
    }
}
