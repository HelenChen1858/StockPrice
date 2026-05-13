using StockPrice.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;

namespace StockPrice.Services
{
    internal class PriceDataService
    {
        // 給 MainForm 綁定用
        public static BindingList<PriceData> StockList { get; private set; } = new BindingList<PriceData>();
        private static readonly object _lock = new object();
        private static readonly Random _random = new Random();
        private static Thread _backgroundThread;
        private static volatile bool _isRunning = false;

        // 200 檔股票清單
        private static readonly Tuple<string, string>[] StockPool = BuildStockPool(200);

        #region -- Init --
        public static void InitStockData()
        {
            StockList.Clear();

            foreach (var stock in StockPool)
            {
                decimal openPrice = _random.Next(50, 1000);

                StockList.Add(new PriceData
                {
                    StockCode = stock.Item1,
                    StockName = stock.Item2,
                    OpenPrice = openPrice,
                    Price = openPrice,
                });
            }
        }
        #endregion -- Init --

        #region -- Background --
        public static void StartBackgroundUpdate()
        {
            if (_backgroundThread != null && _backgroundThread.IsAlive)
                return;

            _isRunning = true; 
            _backgroundThread = new Thread(() =>
            {
                while (_isRunning)
                {
                    UpdateRandomStock();
                    Thread.Sleep(1);
                }
            });

            _backgroundThread.IsBackground = true;
            _backgroundThread.Start();
        }

        public static void StopBackgroundUpdate()
        {
            _isRunning = false;

            if (_backgroundThread != null)
            {
                _backgroundThread.Join(500);
                _backgroundThread = null;
            }
        }

        private static void UpdateRandomStock()
        {
            lock (_lock)
            {
                if (StockList.Count == 0) return;

                int index = _random.Next(StockList.Count);
                PriceData stock = StockList[index];

                decimal change = Math.Round((decimal)(_random.NextDouble() - 0.5) * 2, 2);

                stock.Price += change;

                if (stock.Price < 1)
                    stock.Price = 1;
            }
        }
        #endregion -- Background --

        #region -- GenData --
        private static Tuple<string, string>[] BuildStockPool(int iCount)
        {
            var names = new[]
            {
                "台積電","鴻海","聯發科","台達電","廣達","緯創","仁寶","英業達","和碩","大立光",
                "國巨","日月光","南亞科","旺宏","華邦電","力積電","世界先進","聯電","矽創","創意",
                "台灣大","中華電","遠傳電","台灣之星","亞太電","數字通","智邦","中磊","合勤控","啟碁",
                "富邦金","國泰金","玉山金","中信金","台新金","元大金","第一金","合庫金","華南金","兆豐金",
                "長榮航","中華航","立榮航","虎航","遠東航","台灣虎航","星宇航空","華信航","德安航","東方航",
                "中鋼","燁輝","東和鋼鐵","豐興","盛餘","士電","大成鋼","宏鋼","榮鋼","新光鋼",
                "南亞","台化","台塑","福聚","展新","大連","泰豐","正隆","永豐餘","中埔紙",
                "統一","統一超","全家","萊爾富","美廉社","全聯","大潤發","愛買","頂好","松青",
                "長榮","陽明","萬海","台驊","中聯貨運","嘉里物流","傳勝","捷迅","正利航","鼎泰豐",
                "旺旺","味全","聯華食","卜蜂","大成","大統益","泰山","黑松","福壽","台糖"
            };

            var list = new List<Tuple<string, string>>();
            for (int i = 0; i < iCount; i++)
            {
                string code = (1000 + i).ToString();
                string name = names[i % names.Length];
                if (i >= names.Length)
                    name += (i / names.Length + 1).ToString();
                list.Add(Tuple.Create(code, name));
            }
            return list.ToArray();
        }
        #endregion -- GenData --
    }
}