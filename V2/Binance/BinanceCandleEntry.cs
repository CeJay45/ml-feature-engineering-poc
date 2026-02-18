using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ml.V2.Binance
{
    public class BinanceCandleEntry
    {
        public long OpenTime { get; set; }              // timestamp in ms, from CSV
        public DateTime OpenTimeDate { get; set; }      // parsed DateTime
        public float Open { get; set; }
        public float High { get; set; }
        public float Low { get; set; }
        public float Close { get; set; }
        public float Volume { get; set; }
        public long CloseTime { get; set; }
        public float QuoteAssetVolume { get; set; }
        public int NumberOfTrades { get; set; }
        public float TakerBuyBaseAssetVolume { get; set; }
        public float TakerBuyQuoteAssetVolume { get; set; }
    }
}
