using System;

namespace StockPrice.Models
{
    /// <summary>
    /// 報價資料模型
    /// </summary>
    internal class PriceData
    {
        // helen 待刪欄位
        public string StockCode { get; set; }  // 股票代號
        public string StockName { get; set; }  // 股票名稱
        public decimal Price { get; set; }      // 成交價
        public decimal OpenPrice { get; set; }  // 開盤價
        //public decimal PrevClose { get; set; }  // 昨收價
        //public int TradingVolume { get; set; }  // 成交量
        //public DateTime LastUpdate { get; set; }

        // 漲跌 計算屬性
        public decimal Change
        {
            get
            {
                return Math.Round(Price - OpenPrice, 2);
            }
        }

        // 漲跌幅%
        public decimal ChangePercent
        {
            get
            {
                if (OpenPrice == 0)
                    return 0;

                return Math.Round((Change / OpenPrice) * 100, 2);
            }
        }
    }
}
