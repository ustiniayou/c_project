using System;
using System.Drawing;
using System.Windows.Forms;

namespace AviaTechAnaliz
{
    /// <summary>
    /// Главная форма приложения "АвиаТехАнализ".
    /// Этот файл отвечает ТОЛЬКО за интерфейс (кнопки, панели, меню).
    /// Логику диаграмм подключает другой разработчик через ChartManager.cs
    /// </summary>
    public partial class MainForm : Form
    {
        // ──────────────────────────────────────────────────────────────────────
        // КОНСТАНТЫ ЦВЕТА — изменяй здесь, всё обновится автоматически
        // ──────────────────────────────────────────────────────────────────────
        private static readonly Color COLOR_BACKGROUND = Color.FromArgb(15, 20, 35);   // тёмно-синий фон
        private static readonly Color COLOR_SIDEBAR = Color.FromArgb(22, 30, 50);   // боковая панель
        private static readonly Color COLOR_ACCENT_BLUE = Color.FromArgb(30, 100, 220); // основной акцент
        private static readonly Color COLOR_ACCENT_LIGHT = Color.FromArgb(70, 150, 255); // светлый акцент
        private static readonly Color COLOR_BUTTON_HOVER = Color.FromArgb(40, 60, 120);  // кнопка при наведении
        private static readonly Color COLOR_BUTTON_ACTIVE = Color.FromArgb(30, 100, 220); // активная кнопка
        private static readonly Color COLOR_TEXT_PRIMARY = Color.FromArgb(220, 230, 255); // основной текст
        private static readonly Color COLOR_TEXT_MUTED = Color.FromArgb(120, 140, 180); // приглушённый текст
        private static readonly Color COLOR_SEPARATOR = Color.FromArgb(35, 50, 80);   // разделитель
        private static readonly Color COLOR_CHART_AREA = Color.FromArgb(18, 25, 42);   // фон диаграммы

        // ──────────────────────────────────────────────────────────────────────
        // ПУБЛИЧНЫЕ КОМПОНЕНТЫ — ChartManager подключается к ним
        // ──────────────────────────────────────────────────────────────────────

        /// <summary>Панель, в которую ChartManager добавляет диаграммы</summary>
        public Panel ChartContainer { get; private set; }

        /// <summary>Метка заголовка текущего графика (ChartManager может её менять)</summary>
        public Label ChartTitleLabel { get; private set; }

        /// <summary>Метка подзаголовка / описания (ChartManager может её менять)</summary>
        public Label ChartSubtitleLabel { get; private set; }

        /// <summary>Панель интерпретации внизу графика</summary>
        public Panel InterpretationPanel { get; private set; }

        /// <summary>Текст интерпретации (ChartManager заполняет при смене графика)</summary>
        public Label InterpretationLabel { get; private set; }

        // ──────────────────────────────────────────────────────────────────────
        // ПРИВАТНЫЕ КОМПОНЕНТЫ ИНТЕРФЕЙСА
        // ──────────────────────────────────────────────────────────────────────
        private Panel _sidebar;
        private Panel _topBar;
        private Panel _contentArea;
        private Button _activeNavButton; // отслеживает, какая кнопка выбрана

        // Навигационные кнопки (ДИАГРАММЫ)
        private Button _btnACheck;       // График 1: A-Check
        private Button _btnEngines;      // График 2: Ресурс двигателей
        private Button _btnChassis;      // График 3: Износ шасси
        private Button _btnSafety;       // График 4: Безопасность

        // Навигационные кнопки (АНАЛИТИКА)
        private Button _btnRating;       // Рейтинг надёжности

        // Навигационные кнопки (ДАННЫЕ)
        private Button _btnDataset;      // Датасет (таблица)

        // Кнопки-переключатели внизу страницы
        private Button _btnTabACheck;
        private Button _btnTabEngines;
        private Button _btnTabChassis;
        private Button _btnTabSafety;

        // ──────────────────────────────────────────────────────────────────────
        // КОНСТРУКТОР
        // ──────────────────────────────────────────────────────────────────────
        public MainForm()
        {
            BuildInterface();
        }

        // ──────────────────────────────────────────────────────────────────────
        // ПОСТРОЕНИЕ ИНТЕРФЕЙСА
        // ──────────────────────────────────────────────────────────────────────

        private void BuildInterface()
        {
            // --- Настройка формы ---
            this.Text = "АвиаТехАнализ — Надёжность воздушных судов · MPD/MRB";
            this.Size = new Size(1400, 860);
            this.MinimumSize = new Size(1100, 700);
            this.BackColor = COLOR_BACKGROUND;
            this.ForeColor = COLOR_TEXT_PRIMARY;
            this.Font = new Font("Segoe UI", 9f);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            BuildTopBar();
            BuildSidebar();
            BuildContentArea();
        }

        // ─── TOP BAR ──────────────────────────────────────────────────────────
        private void BuildTopBar()
        {
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = COLOR_SIDEBAR,
                Padding = new Padding(0)
            };

            // Логотип / заголовок
            var lblLogo = new Label
            {
                Text = "✈  АвиаТехАнализ",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = COLOR_TEXT_PRIMARY,
                Location = new Point(72, 12),
                AutoSize = true
            };

            var lblSubtitle = new Label
            {
                Text = "Надёжность воздушных судов · MPD/MRB",
                Font = new Font("Segoe UI", 8f),
                ForeColor = COLOR_TEXT_MUTED,
                Location = new Point(74, 32),
                AutoSize = true
            };

            // Бейджи типов ВС (декоративные)
            var badges = new[] { ("SSJ-100", 320), ("B737-800", 400), ("MC-21-300", 490) };
            foreach (var (text, x) in badges)
            {
                var badge = new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = COLOR_ACCENT_BLUE,
                    Location = new Point(x, 15),
                    AutoSize = false,
                    Size = new Size(80, 22),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                badge.Region = System.Drawing.Region.FromHrgn(
                    NativeMethods.CreateRoundRectRgn(0, 0, badge.Width, badge.Height, 6, 6));
                _topBar.Controls.Add(badge);
            }

            // Версия (справа)
            var lblVersion = new Label
            {
                Text = "v1.0.0",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = COLOR_ACCENT_BLUE,
                Dock = DockStyle.Right,
                Width = 55,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblProjectName = new Label
            {
                Text = "C# Student Project · React Demo",
                Font = new Font("Segoe UI", 8f),
                ForeColor = COLOR_TEXT_MUTED,
                Dock = DockStyle.Right,
                Width = 220,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Разделитель снизу
            var separator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = COLOR_SEPARATOR
            };

            _topBar.Controls.Add(lblLogo);
            _topBar.Controls.Add(lblSubtitle);
            _topBar.Controls.Add(lblVersion);
            _topBar.Controls.Add(lblProjectName);
            _topBar.Controls.Add(separator);

            this.Controls.Add(_topBar);
        }

        // ─── SIDEBAR ──────────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = COLOR_SIDEBAR,
                Padding = new Padding(0, 8, 0, 0)
            };

            int y = 0;

            // --- Группа: ДИАГРАММЫ ---
            y = AddSidebarGroup(_sidebar, "ДИАГРАММЫ", y);

            _btnACheck = AddNavButton(_sidebar, "📊  A-Check (FH)", "Частота планового контроля", y); y += 56;
            _btnEngines = AddNavButton(_sidebar, "⚙   Ресурс двигателей", "Life Limit до Overhaul", y); y += 56;
            _btnChassis = AddNavButton(_sidebar, "🔧  Износ шасси", "Циклы до замены компонентов", y); y += 56;
            _btnSafety = AddNavButton(_sidebar, "🛡   Безопасность", "Частота проверок оборудования", y); y += 56;

            // --- Группа: АНАЛИТИКА ---
            y += 8;
            y = AddSidebarGroup(_sidebar, "АНАЛИТИКА", y);
            _btnRating = AddNavButton(_sidebar, "🏆  Рейтинг надёжности", "Итоговые коэффициенты безоп.", y); y += 56;

            // --- Группа: ДАННЫЕ ---
            y += 8;
            y = AddSidebarGroup(_sidebar, "ДАННЫЕ", y);
            _btnDataset = AddNavButton(_sidebar, "📋  Датасет", "Полный список записей ТО", y); y += 56;


            // Разделитель справа
            var rightBorder = new Panel
            {
                Dock = DockStyle.Right,
                Width = 1,
                BackColor = COLOR_SEPARATOR
            };
            _sidebar.Controls.Add(rightBorder);

            // Привязка событий к кнопкам диаграмм
            _btnACheck.Click += (s, e) => OnNavButtonClick(_btnACheck, 0);
            _btnEngines.Click += (s, e) => OnNavButtonClick(_btnEngines, 1);
            _btnChassis.Click += (s, e) => OnNavButtonClick(_btnChassis, 2);
            _btnSafety.Click += (s, e) => OnNavButtonClick(_btnSafety, 3);
            _btnRating.Click += (s, e) => OnNavButtonClick(_btnRating, 4);
            _btnDataset.Click += (s, e) => OnNavButtonClick(_btnDataset, 5);

            this.Controls.Add(_sidebar);
        }

        // Вспомогательный метод: добавляет метку-группу в sidebar
        private int AddSidebarGroup(Panel parent, string title, int y)
        {
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = COLOR_TEXT_MUTED,
                Location = new Point(12, y + 6),
                AutoSize = true
            };
            parent.Controls.Add(lbl);
            return y + 24;
        }

        // Вспомогательный метод: создаёт кнопку навигации в sidebar
        private Button AddNavButton(Panel parent, string text, string subtext, int y)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = COLOR_TEXT_PRIMARY,
                Font = new Font("Segoe UI", 9.5f),
                Location = new Point(0, y),
                Size = new Size(210, 42),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 12),
                Cursor = Cursors.Hand,
                Tag = subtext    // используем Tag для хранения подписи
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = COLOR_BUTTON_HOVER;
            btn.FlatAppearance.MouseDownBackColor = COLOR_BUTTON_ACTIVE;

            // Подпись под кнопкой
            var sub = new Label
            {
                Text = subtext,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = COLOR_TEXT_MUTED,
                Location = new Point(14, y + 26),
                AutoSize = true
            };
            parent.Controls.Add(sub);
            parent.Controls.Add(btn);
            return btn;
        }

        // ─── CONTENT AREA ────────────────────────────────────────────────────
     
            private void BuildContentArea()
        {
            _contentArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = COLOR_BACKGROUND,
                Padding = new Padding(220, 60, 30, 20)
            };

            // --- Заголовок страницы ---
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            ChartTitleLabel = new Label
            {
                Text = "График №1 — Частота планового контроля A-Check",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = COLOR_TEXT_PRIMARY,
                Location = new Point(0, 8),
                AutoSize = true
            };

            ChartSubtitleLabel = new Label
            {
                Text = "Частота планового контроля · Воздушные суда: SSJ-100 | B737-800 | MC-21-300 | A320neo | Tu-214",
                Font = new Font("Segoe UI", 9f),
                ForeColor = COLOR_TEXT_MUTED,
                Location = new Point(2, 38),
                AutoSize = true
            };

            headerPanel.Controls.Add(ChartTitleLabel);
            headerPanel.Controls.Add(ChartSubtitleLabel);

            // --- Панель интерпретации ---
            InterpretationPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(20, 45, 90),
                Padding = new Padding(20, 0, 16, 0)
            };

            var interpretPrefix = new Label
            {
                Text = "Интерпретация: ",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = COLOR_ACCENT_LIGHT,
                Location = new Point(20, 16),
                AutoSize = true
            };

            InterpretationLabel = new Label
            {
                Text = "Высокий интервал (800 FH у B737) = высокая надёжность и меньше простоев. " +
                            "Низкий интервал (600 FH у SSJ-100) = чаще осматривают → плюс для безопасности.",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = COLOR_TEXT_PRIMARY,
                Location = new Point(155, 16),
                AutoSize = false,
                Size = new Size(1100, 32)
            };

            var accentLine = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(4, 52),
                BackColor = COLOR_ACCENT_BLUE
            };

            InterpretationPanel.Controls.Add(accentLine);
            InterpretationPanel.Controls.Add(interpretPrefix);
            InterpretationPanel.Controls.Add(InterpretationLabel);

            // --- Нижние вкладки ---
            var tabsPanel = BuildBottomTabs();

            // --- Контейнер диаграммы ---
            ChartContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = COLOR_CHART_AREA,
                Padding = new Padding(10)
            };

            // Порядок важен: Fill добавляется первым, Top-элементы — после
            _contentArea.Controls.Add(ChartContainer);
            _contentArea.Controls.Add(tabsPanel);
            _contentArea.Controls.Add(InterpretationPanel);
            _contentArea.Controls.Add(headerPanel);

            this.Controls.Add(_contentArea);
        }

        // --- Нижняя панель вкладок ------------------------------------------
        private Panel BuildBottomTabs()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = COLOR_SIDEBAR,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Разделитель сверху
            var sep = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = COLOR_SEPARATOR
            };
            panel.Controls.Add(sep);

            var tabDefs = new[]
            {
                "📊  A-Check (FH)",
                "⚙   Ресурс двигателей",
                "🔧  Износ шасси",
                "🛡   Безопасность"
            };

            int x = 20;
            Button[] tabs = new Button[4];
            for (int i = 0; i < tabDefs.Length; i++)
            {
                int idx = i; // захват для лямбды
                var btn = new Button
                {
                    Text = tabDefs[i],
                    FlatStyle = FlatStyle.Flat,
                    BackColor = i == 0 ? COLOR_ACCENT_BLUE : COLOR_SIDEBAR,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5f),
                    Location = new Point(x, 10),
                    Size = new Size(160, 30),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderColor = COLOR_SEPARATOR;
                btn.FlatAppearance.MouseOverBackColor = COLOR_BUTTON_HOVER;
                btn.Click += (s, e) => OnTabButtonClick(tabs, idx);
                tabs[i] = btn;
                panel.Controls.Add(btn);
                x += 170;
            }

            _btnTabACheck = tabs[0];
            _btnTabEngines = tabs[1];
            _btnTabChassis = tabs[2];
            _btnTabSafety = tabs[3];

            return panel;
        }

        // ──────────────────────────────────────────────────────────────────────
        // ОБРАБОТКА НАВИГАЦИИ
        // ──────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Вызывается при клике на кнопку в sidebar.
        /// chartIndex: 0=ACheck, 1=Engines, 2=Chassis, 3=Safety, 4=Rating, 5=Dataset
        /// </summary>
        private void OnNavButtonClick(Button clicked, int chartIndex)
        {
            // Сбросить стиль предыдущей кнопки
            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = Color.Transparent;
                _activeNavButton.ForeColor = COLOR_TEXT_PRIMARY;
            }

            // Выделить новую
            clicked.BackColor = COLOR_ACCENT_BLUE;
            clicked.ForeColor = Color.White;
            _activeNavButton = clicked;

            // Синхронизировать нижние вкладки
            SyncBottomTabs(chartIndex);

            // Уведомить ChartManager (он подписывается на это событие)
            ChartRequested?.Invoke(this, chartIndex);
        }

        private void OnTabButtonClick(Button[] tabs, int idx)
        {
            foreach (var t in tabs)
            {
                t.BackColor = COLOR_SIDEBAR;
            }
            tabs[idx].BackColor = COLOR_ACCENT_BLUE;

            // Синхронизировать sidebar
            Button[] navButtons = { _btnACheck, _btnEngines, _btnChassis, _btnSafety };
            if (idx < navButtons.Length)
                OnNavButtonClick(navButtons[idx], idx);
        }

        private void SyncBottomTabs(int chartIndex)
        {
            Button[] tabs = { _btnTabACheck, _btnTabEngines, _btnTabChassis, _btnTabSafety };
            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] == null) continue;
                tabs[i].BackColor = (i == chartIndex) ? COLOR_ACCENT_BLUE : COLOR_SIDEBAR;
            }
        }

        // ──────────────────────────────────────────────────────────────────────
        // СОБЫТИЕ ДЛЯ CHARTMANAGER
        // ──────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Событие генерируется при выборе графика.
        /// ChartManager подписывается: mainForm.ChartRequested += manager.ShowChart;
        /// int = индекс графика (0–5)
        /// </summary>
        public event EventHandler<int> ChartRequested;

        // ──────────────────────────────────────────────────────────────────────
        // FORM LOAD
        // ──────────────────────────────────────────────────────────────────────
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Активировать первую кнопку по умолчанию
            OnNavButtonClick(_btnACheck, 0);
        }
    }

    // ── P/Invoke для скруглённых углов ────────────────────────────────────────
    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern IntPtr CreateRoundRectRgn(
            int x1, int y1, int x2, int y2, int cx, int cy);
    }
}
