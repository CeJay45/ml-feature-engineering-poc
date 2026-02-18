using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;
using IronOcr;
using ml.AI_stuff;
using ml.Extensions;
using ml.V2;
using ml.V2.Binance;
using Newtonsoft.Json;
using NumSharp;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Tensorflow.Keras;
using TensorflowSDK.Helper;
using TensorflowSDK.Services;
using testfornice.AI_stuff;
using static ConsoleApp.Program;
using static Tensorflow.Binding;
using static Tensorflow.Keras.Engine.InputSpec;
using static Tensorflow.KerasApi;

namespace ConsoleApp
{
    class Program
    {
        static TfService tf = new();
        static async Task Main(string[] args)
        {

            //await tf.UploadFileAsync(".\\21.json");

            await tf.TrainModelAsync(21, [50002, 50002, 10002, 10002, 10002, 1002, 102],"21.json");

            return;


            var reader = new BinanceZipCsvReader("C:\\Users\\user\\Desktop\\stockdata\\spot candle");
            
            List<BinanceCandleEntry> candles = reader.ReadAll();

            var snapshots = Json_import.importParallel("C:\\Users\\user\\Desktop\\stockdata\\orderbook_snapshots\\SOLUSDT");

            var f = snapshots.Select(x => new Binance_full_candle() { orderBookSnapshotUSDT = x, binanceCandleEntry = candles.FirstOrDefault(y => y.OpenTimeDate.AddMinutes(1) == x.Date) }).ToList();
            var k = new Program().processor.GetAsVectors(f, 50, 21);
            TrainingDataPackage<float>[] inputs = new TrainingDataPackage<float>[k.features.Length];
            Parallel.For(0, inputs.Length, i => inputs[i] = new TrainingDataPackage<float>());
            Parallel.For(0, k.features.Length, x => { inputs[x].X = k.features[x]; inputs[x].y = k.labels[x]; });
            await ForexDataHelper.SaveToFIle(inputs,".\\21.json");
            _ = f;
            _ = snapshots;
            _ = reader;
            Console.Write("21");
            Console.ReadLine();
        }

        Dataprocessor<Binance_full_candle, float> processor => new()
        {
            Features =
            [
                x => (float)x.Last().binanceCandleEntry.OpenTimeDate.DayOfWeek,
                x => (float)x.Last().binanceCandleEntry.OpenTimeDate.Minute,
                x => (float)x.Last().binanceCandleEntry.OpenTimeDate.Hour,
                x => (float)x.Last().binanceCandleEntry.NumberOfTrades,
                x => (float)x.Last().binanceCandleEntry.Volume,
                x => (float)(((x.Last().binanceCandleEntry.Open - x[^2].binanceCandleEntry.Open) / x[^2].binanceCandleEntry.Open) * 1000),
                x => (float)(((x.Last().binanceCandleEntry.High - x[^2].binanceCandleEntry.High) / x[^2].binanceCandleEntry.High) * 1000),
                x => (float)(((x.Last().binanceCandleEntry.Low - x[^2].binanceCandleEntry.Low) / x[^2].binanceCandleEntry.Low) * 1000),
                x => (float)(((x.Last().binanceCandleEntry.Close - x[^2].binanceCandleEntry.Close) / x[^2].binanceCandleEntry.Close) * 1000),
                x => x.Last().orderBookSnapshotUSDT.Asks.First().price - x.Last().orderBookSnapshotUSDT.Bids.First().price ,
                ..orderbook_snapshot_bids,
                ..orderbook_snapshot_asks,
            ],
            Labels = n_labels =>
            [
                .. 
                Enumerable.Range(1,n_labels).Select(i => new Func<List<Binance_full_candle>, float?>(
                x => x[^i].binanceCandleEntry.Close.CompareTo(x[^(n_labels+1)].binanceCandleEntry.Close) switch { >0 => 1, <0 => -1, _=>0  }
                ))
            ]
        };

        const int bid_size = 21;
        IEnumerable<Func<List<Binance_full_candle>, float?>> orderbook_snapshot_bids => Enumerable.Range(0, bid_size).Select(y => new Func<List<Binance_full_candle>, float?>(z => z.Last().orderBookSnapshotUSDT.Bids[y].qty));
        IEnumerable<Func<List<Binance_full_candle>, float?>> orderbook_snapshot_asks => Enumerable.Range(0, bid_size).Select(y => new Func<List<Binance_full_candle>, float?>(z => z.Last().orderBookSnapshotUSDT.Asks[y].qty));
        IEnumerable<Func<List<Binance_full_candle>, float?>> fourier_close => Enumerable.Range(0, 1999).Select(y => new Func<List<Binance_full_candle>, float?>(z => z.Last().orderBookSnapshotUSDT.Asks[y].qty));

        
    }
}