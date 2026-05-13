using StockPrice.Services;
using System;
using System.Windows.Forms;

namespace StockPrice
{
    public partial class MainForm : Form
    {
        private Timer _uiTimer;
        private readonly string strUpdateRate = "UI刷新頻率: ";
        public MainForm()
        {
            InitializeComponent();
            InitForm();
        }
        public void InitForm()
        {
            // 1. 初始化 DataGridView
            InitDataGridView();

            // 2. 產生 200 檔股票資料
            PriceDataService.InitStockData();

            // 3. 綁定資料到 DataGridView
            dataGridView1.DataSource = PriceDataService.StockList;

            // 4. 啟動背景資料更新，每 1ms 更新一次
            PriceDataService.StartBackgroundUpdate();

            // 5. 初始化 TrackBar
            InitTrackBar();

            // 6. 初始化 UI Timer
            InitUiTimer();
        }

        private void InitDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void InitTrackBar()
        {
            trackBarUpdateRate.Minimum = 10;
            trackBarUpdateRate.Maximum = 3000;
            trackBarUpdateRate.Value = 200;
            trackBarUpdateRate.TickFrequency = 100;
            trackBarUpdateRate.SmallChange = 10;
            trackBarUpdateRate.LargeChange = 100;

            lbUpdateRate.Text = strUpdateRate + trackBarUpdateRate.Value + " ms";

            trackBarUpdateRate.Scroll += trackBarUpdateRate_Scroll;
        }

        private void InitUiTimer()
        {
            _uiTimer = new Timer();
            _uiTimer.Interval = trackBarUpdateRate.Value;
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            // UI 只負責刷新畫面，不負責產生資料
            dataGridView1.Refresh();

            // 顯示目前時間，可選
            lbTime.Text = DateTime.Now.ToString("HH:mm:ss");

        }

        private void trackBarUpdateRate_Scroll(object sender, EventArgs e)
        {
            int interval = trackBarUpdateRate.Value;

            lbUpdateRate.Text = strUpdateRate + interval + " ms";

            if (_uiTimer != null)
            {
                _uiTimer.Interval = interval;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            PriceDataService.StopBackgroundUpdate();

            if (_uiTimer != null)
            {
                _uiTimer.Stop();
                _uiTimer.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}
