using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DataVisualizationCharting = System.Windows.Forms.DataVisualization.Charting;

namespace AviaTechAnaliz
{
    /// <summary>
    /// ChartManager — управляет всеми диаграммами приложения.
    ///
    /// КАК ПОДКЛЮЧИТЬ К ИНТЕРФЕЙСУ (в Program.cs или MainForm.cs):
    ///   var form    = new MainForm();
    ///   var manager = new ChartManager(form);
    ///   Application.Run(form);
    ///
    /// ChartManager сам подпишется на событие mainForm.ChartRequested
    /// и будет переключать графики при нажатии кнопок.
    ///
    /// КАК ПОДКЛЮЧИТЬ РЕАЛЬНЫЙ ДАТАСЕТ:
    ///   Замени статические массивы DATA_* ниже на вызовы DatasetLoader.Load(...)
    ///   Структура каждого массива описана комментариями прямо над ним.
    /// </summary>
    public class ChartManager
    {
        // ── Ссылка на форму ──────────────────────────────────────────────────
        private readonly MainForm _form;
        private Chart _currentChart;

        // ── Цвета диаграмм ──────────────────────────────────────────────────
        private static readonly Color BG_CHART = Color.FromArgb(18, 25, 42);
        private static readonly Color BG_PLOT = Color.FromArgb(18, 25, 42);
        private static readonly Color CLR_GRID = Color.FromArgb(35, 50, 80);
        private static readonly Color CLR_TEXT = Color.FromArgb(180, 200, 240);
        private static readonly Color CLR_AXIS = Color.FromArgb(60, 80, 130);

        // Цвета столбцов по самолётам: SSJ-100, B737-800, MC-21-300, A320neo, Tu-214
        private static readonly Color[] AIRCRAFT_COLORS = new[]
        {
            Color.FromArgb(100, 160, 255),  // SSJ-100   — голубой
            Color.FromArgb(30,  100, 220),  // B737-800  — синий
            Color.FromArgb(70,  180, 255),  // MC-21-300 — светло-синий
            Color.FromArgb(50,  130, 200),  // A320neo   — средне-синий
            Color.FromArgb(20,  70,  160),  // Tu-214    — тёмно-синий
        };

        // ════════════════════════════════════════════════════════════════════
        // ДАННЫЕ ДАТАСЕТА
        // ════════════════════════════════════════════════════════════════════
        // Здесь хранятся статические данные.
        // ДРУГОМУ РАЗРАБОТЧИКУ: замени эти массивы на чтение из Excel/CSV
        // через DatasetLoader.cs — структура идентична.

        private static readonly string[] AIRCRAFT_NAMES =
            { "SSJ-100", "B737-800", "MC-21-300", "A320neo", "Tu-214" };

        // График 1: A-Check (FH) — интервал планового контроля
        // Источник: строки «A-Check», столбец «Интервал (FH)»
        private static readonly double[] DATA_ACHECK_FH =
            { 600, 800, 750, 700, 600 };

        // График 2: Ресурс двигателей до Overhaul (FH)
        // Источник: строки «Капитальный ремонт/Overhaul», столбец «Средний срок службы»
        private static readonly string[] ENGINE_NAMES =
            { "SaM146\n(SSJ-100)", "CFM56-7B\n(B737-800)", "PD-14\n(MC-21-300)", "LEAP-1A\n(A320neo)", "PS-90A\n(Tu-214)" };
        private static readonly double[] DATA_ENGINE_LIFE =
            { 25000, 25000, 25000, 25000, 25000 };
        private static readonly double[] DATA_ENGINE_OVERHAUL =
            { 15000, 15000, 15000, 15000, 15000 }; // значение до Overhaul

        // График 3: Износ шасси — циклы до замены
        // Источник: «Шина основной стойки» → FC min, «Тормозной пакет» → FC min
        private static readonly double[] DATA_TIRE_CYCLES = { 150, 150, 150, 150, 150 };
        private static readonly double[] DATA_BRAKE_CYCLES = { 1000, 1000, 1000, 1000, 1000 };

        // График 4: Безопасность — каждые сколько месяцев проверка
        // Источник: категория «Безопасность», столбец «Календарный срок»
        private static readonly string[] SAFETY_ITEMS =
            { "Кислородный баллон\n(36-60 мес)", "Надувной трап\n(36 мес)", "Огнетушитель\n(12 мес)" };
        private static readonly double[] DATA_SAFETY_MONTHS = { 48, 36, 12 };

        // Рейтинг надёжности — сводный коэффициент (рассчитай по методике из .docx)
        private static readonly double[] DATA_RATING = { 87, 92, 90, 91, 85 };

        // Тексты интерпретации для каждого графика
        private static readonly string[] INTERPRETATIONS = new[]
        {
            "Высокий интервал (800 FH у B737) = высокая надёжность и меньше простоев. " +
            "Низкий интервал (600 FH у SSJ-100) = чаще осматривают → плюс для безопасности.",

            "Ресурс до Overhaul у всех двигателей ~15 000 FH, Life Limit ~25 000 FH. " +
            "Современные PD-14 (MC-21) и LEAP-1A (A320neo) соответствуют лучшим мировым стандартам.",

            "Все ВС имеют одинаковый ресурс шин (150-250 FC) и тормозов (1 000-1 500 FC). " +
            "Малый интервал = частые замены → тщательный мониторинг конструкции шасси.",

            "Единый стандарт безопасности для всех ВС: огнетушители каждые 12 мес, " +
            "трапы — каждые 36 мес, кислородные баллоны — каждые 36-60 мес.",

            "Рейтинг надёжности рассчитан по трём коэффициентам: бдительность, " +
            "обновляемость фильтров и конструктивный запас планера/двигателей."
        };

        // Заголовки и подзаголовки
        private static readonly string[] CHART_TITLES = new[]
        {
            "График №1 — Частота планового контроля A-Check",
            "График №2 — Ресурс двигателей до капитального ремонта",
            "График №3 — Износ шасси (Ресурс шин и тормозов)",
            "График №4 — Календарная плотность проверок безопасности",
            "Рейтинг надёжности воздушных судов"
        };

        private static readonly string[] CHART_SUBTITLES = new[]
        {
            "Частота планового контроля · Воздушные суда: SSJ-100 | B737-800 | MC-21-300 | A320neo | Tu-214",
            "Life Limit до Overhaul (FH) · Источник: MPD регламент технического обслуживания",
            "Количество циклов (взлёт-посадка) до замены компонентов шасси",
            "Периодичность проверки оборудования безопасности (месяцы)",
            "Итоговый балл надёжности по трём коэффициентам MPD/MRB"
        };

        // ════════════════════════════════════════════════════════════════════
        // КОНСТРУКТОР
        // ════════════════════════════════════════════════════════════════════
        public ChartManager(MainForm form)
        {
            _form = form;
            // Подписка на событие выбора графика
            _form.ChartRequested += OnChartRequested;
        }

        // ════════════════════════════════════════════════════════════════════
        // ПЕРЕКЛЮЧЕНИЕ ГРАФИКОВ
        // ════════════════════════════════════════════════════════════════════
        private void OnChartRequested(object sender, int chartIndex)
        {
            // Обновить заголовок и интерпретацию
            if (chartIndex < CHART_TITLES.Length)
            {
                _form.ChartTitleLabel.Text = CHART_TITLES[chartIndex];
                _form.ChartSubtitleLabel.Text = CHART_SUBTITLES[chartIndex];
                _form.InterpretationLabel.Text = INTERPRETATIONS[chartIndex];
            }

            // Удалить предыдущий график
            _form.ChartContainer.Controls.Clear();
            _currentChart?.Dispose();

            // Построить нужный
            switch (chartIndex)
            {
                case 0: _currentChart = BuildACheckChart(); break;
                case 1: _currentChart = BuildEnginesChart(); break;
                case 2: _currentChart = BuildChassisChart(); break;
                case 3: _currentChart = BuildSafetyChart(); break;
                case 4: _currentChart = BuildRatingChart(); break;
                case 5: ShowDatasetGrid(); return;
                default: return;
            }

            _currentChart.Dock = DockStyle.Fill;
            _form.ChartContainer.Controls.Add(_currentChart);
        }

        // ════════════════════════════════════════════════════════════════════
        // ВСПОМОГАТЕЛЬНЫЙ: создать базовый объект Chart с тёмной темой
        // ════════════════════════════════════════════════════════════════════
        private Chart CreateBaseChart()
        {
            var chart = new Chart();
            chart.BackColor = BG_CHART;
            chart.BorderlineColor = CLR_AXIS;
            chart.Palette = ChartColorPalette.None;

            // Легенда
            var legend = new Legend
            {
                BackColor = BG_CHART,
                ForeColor = CLR_TEXT,
                Font = new Font("Segoe UI", 8.5f),
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                BorderColor = CLR_GRID
            };
            chart.Legends.Add(legend);

            // Область построения
            var area = new ChartArea("main");
            ApplyDarkTheme(area);
            chart.ChartAreas.Add(area);

            return chart;
        }

        private void ApplyDarkTheme(ChartArea area)
        {
            area.BackColor = BG_PLOT;
            area.BorderColor = CLR_AXIS;
            area.BorderDashStyle = ChartDashStyle.Solid;
            area.BorderWidth = 1;

            // X ось
            area.AxisX.LabelStyle.ForeColor = CLR_TEXT;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisX.LineColor = CLR_AXIS;
            area.AxisX.MajorGrid.LineColor = CLR_GRID;
            area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

            // Y ось
            area.AxisY.LabelStyle.ForeColor = CLR_TEXT;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisY.LineColor = CLR_AXIS;
            area.AxisY.MajorGrid.LineColor = CLR_GRID;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

        }

        // ════════════════════════════════════════════════════════════════════
        // ГРАФИК 1: A-Check (вертикальные столбцы)
        // ════════════════════════════════════════════════════════════════════
        private Chart BuildACheckChart()
        {
            var chart = CreateBaseChart();
            var area = chart.ChartAreas["main"];
            area.AxisY.Title = "FH (летные часы)";
            area.AxisY.TitleForeColor = CLR_TEXT;
            area.AxisY.Maximum = 1000;
            area.AxisY.Minimum = 0;
            area.AxisX.LabelStyle.ForeColor = CLR_TEXT;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);

            // Линии min/max
            area.AxisY.StripLines.Add(new StripLine
            {
                IntervalOffset = 800,
                StripWidth = 0,
                BorderColor = Color.FromArgb(60, 200, 60),
                BorderWidth = 2,
                BorderDashStyle = ChartDashStyle.Dash,
                Text = "800 FH — max",
                ForeColor = Color.FromArgb(60, 200, 60),
                Font = new Font("Segoe UI", 8f)
            });
            area.AxisY.StripLines.Add(new StripLine
            {
                IntervalOffset = 600,
                StripWidth = 0,
                BorderColor = Color.FromArgb(220, 180, 30),
                BorderWidth = 2,
                BorderDashStyle = ChartDashStyle.Dash,
                Text = "600 FH — min",
                ForeColor = Color.FromArgb(220, 180, 30),
                Font = new Font("Segoe UI", 8f)
            });

            // Одна серия — все самолёты на одной оси X
            var series = new Series("A-Check (FH)")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                LabelFormat = "0 FH"
            };
            series["PointWidth"] = "0.6";

            for (int i = 0; i < AIRCRAFT_NAMES.Length; i++)
            {
                var pt = series.Points.Add(DATA_ACHECK_FH[i]);
                pt.AxisLabel = AIRCRAFT_NAMES[i];
                pt.Color = AIRCRAFT_COLORS[i];
            }

            chart.Series.Add(series);
            chart.Legends.Clear(); // легенда не нужна — подписи прямо на оси
            return chart;
        }

        // ════════════════════════════════════════════════════════════════════
        // ГРАФИК 2: Ресурс двигателей (горизонтальные полосы)
        // ════════════════════════════════════════════════════════════════════
        private Chart BuildEnginesChart()
        {
            var chart = CreateBaseChart();
            var area = chart.ChartAreas["main"];
            area.AxisX.Title = "FH (летные часы)";
            area.AxisX.TitleForeColor = CLR_TEXT;
            area.AxisX.Maximum = 30000;
            area.AxisX.Minimum = 0;
            area.AxisX.Interval = 5000;

            // Life Limit
            var sLife = new Series("Life Limit (FH)")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.FromArgb(30, 80, 180),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f),
                LabelFormat = "#,0 FH"
            };

            // До Overhaul
            var sOverhaul = new Series("До Overhaul (FH)")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.FromArgb(100, 160, 255),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f),
                LabelFormat = "#,0 FH"
            };

            for (int i = 0; i < ENGINE_NAMES.Length; i++)
            {
                sLife.Points.AddXY(ENGINE_NAMES[i], DATA_ENGINE_LIFE[i]);
                sOverhaul.Points.AddXY(ENGINE_NAMES[i], DATA_ENGINE_OVERHAUL[i]);
            }

            chart.Series.Add(sLife);
            chart.Series.Add(sOverhaul);
            return chart;
        }

        // ════════════════════════════════════════════════════════════════════
        // ГРАФИК 3: Износ шасси (группированные столбцы)
        // ════════════════════════════════════════════════════════════════════
        private Chart BuildChassisChart()
        {
            var chart = CreateBaseChart();
            var area = chart.ChartAreas["main"];
            area.AxisY.Title = "Циклы (FC)";
            area.AxisY.TitleForeColor = CLR_TEXT;
            area.AxisY.Maximum = 2500;

            var sTire = new Series("Шина осн. стойки (FC)")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(100, 160, 255),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f)
            };

            var sBrake = new Series("Тормозной пакет (FC)")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(30, 100, 220),
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f)
            };

            for (int i = 0; i < AIRCRAFT_NAMES.Length; i++)
            {
                var ptTire = sTire.Points.Add(DATA_TIRE_CYCLES[i]);
                ptTire.AxisLabel = AIRCRAFT_NAMES[i];

                var ptBrake = sBrake.Points.Add(DATA_BRAKE_CYCLES[i]);
                ptBrake.AxisLabel = AIRCRAFT_NAMES[i];
            }

            chart.Series.Add(sTire);
            chart.Series.Add(sBrake);
            return chart;
        }

        // ════════════════════════════════════════════════════════════════════
        // ГРАФИК 4: Безопасность (круговая)
        // ════════════════════════════════════════════════════════════════════
        private Chart BuildSafetyChart()
        {
            var chart = CreateBaseChart();
            chart.ChartAreas["main"].BackColor = BG_PLOT;

            var series = new Series("Периодичность проверок")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                LegendText = "#VALX"
            };

            Color[] pieColors = { Color.FromArgb(30, 100, 220), Color.FromArgb(100, 160, 255), Color.FromArgb(60, 200, 150) };
            for (int i = 0; i < SAFETY_ITEMS.Length; i++)
            {
                var pt = series.Points.Add(DATA_SAFETY_MONTHS[i]);
                pt.LegendText = SAFETY_ITEMS[i];
                pt.Label = $"{DATA_SAFETY_MONTHS[i]} мес";
                pt.Color = pieColors[i % pieColors.Length];
            }

            chart.Series.Add(series);
            return chart;
        }

        // ════════════════════════════════════════════════════════════════════
        // РЕЙТИНГ НАДЁЖНОСТИ (горизонтальные полосы)
        // ════════════════════════════════════════════════════════════════════
        private Chart BuildRatingChart()
        {
            var chart = CreateBaseChart();
            var area = chart.ChartAreas["main"];
            area.AxisX.Maximum = 100;
            area.AxisX.Minimum = 0;
            area.AxisX.Title = "Итоговый балл надёжности (0–100)";
            area.AxisX.TitleForeColor = CLR_TEXT;

            for (int i = 0; i < AIRCRAFT_NAMES.Length; i++)
            {
                var series = new Series(AIRCRAFT_NAMES[i])
                {
                    ChartType = SeriesChartType.Bar,
                    Color = AIRCRAFT_COLORS[i],
                    IsValueShownAsLabel = true,
                    LabelForeColor = Color.White,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    LabelFormat = "0 балл."
                };
                var pt = series.Points.Add(DATA_ACHECK_FH[i]);
                pt.AxisLabel = AIRCRAFT_NAMES[i];
                chart.Series.Add(series);
            }

            return chart;
        }

        // ════════════════════════════════════════════════════════════════════
        // ДАТАСЕТ — таблица DataGridView
        // ════════════════════════════════════════════════════════════════════
        private void ShowDatasetGrid()
        {
            _form.ChartTitleLabel.Text = "Датасет — Полный список записей ТО";
            _form.ChartSubtitleLabel.Text = "200 записей · Источник: MPD регламент";
            _form.InterpretationLabel.Text = "Данные из датасета aircraft_maintenance_dataset_200.xlsx. " +
                                             "Используй DatasetLoader.cs для загрузки реальных данных.";

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(18, 25, 42),
                ForeColor = Color.FromArgb(180, 200, 240),
                GridColor = Color.FromArgb(35, 50, 80),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 9f)
            };

            // Тёмный стиль заголовков
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 50);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 160, 255);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.EnableHeadersVisualStyles = false;

            // Стили строк
            grid.DefaultCellStyle.BackColor = Color.FromArgb(18, 25, 42);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(180, 200, 240);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 100, 220);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 50);

            // Колонки
            string[] columns = { "№", "Тип ВС", "Категория", "Деталь / Операция",
                                  "Интервал (FH)", "Интервал (FC)", "Кал. срок", "Life Limit" };
            foreach (var col in columns)
                grid.Columns.Add(col, col);

            // ЗАГЛУШКА: здесь другой разработчик подгружает реальные данные через DatasetLoader
            // Пример: var rows = DatasetLoader.LoadAll(); foreach (var r in rows) grid.Rows.Add(r.ToArray());
            grid.Rows.Add("1", "SSJ-100", "Плановое ТО", "A-Check", "600", "-", "750 FH", "25-30 лет");
            grid.Rows.Add("2", "B737-800", "Плановое ТО", "A-Check", "800", "-", "4-6 мес", "30 лет");
            grid.Rows.Add("3", "MC-21-300", "Плановое ТО", "A-Check", "750", "-", "750 FH", "25-30 лет");
            grid.Rows.Add("...", "...", "...", "Загрузи данные через DatasetLoader.cs", "...", "...", "...", "...");

            _form.ChartContainer.Controls.Clear();
            _form.ChartContainer.Controls.Add(grid);
        }
    }
}
