using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ml.V2.Binance
{
    public class OrderBookSnapshot
    {
        public DateTime Date { get; set; }
        public List<(float qty, float price)> Bids { get; set; }
        public List<(float qty, float price)> Asks { get; set; }
    }
}
