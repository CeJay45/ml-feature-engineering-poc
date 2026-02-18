using Google.Protobuf.WellKnownTypes;
using System;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Globalization;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.Compression;
using System.IO.Pipes;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace ml.V2.Binance
{
    
    public class Json_import
    {
        public static List<OrderBookSnapshot> import(string folderPath = @"C:\Users\user\Desktop\stockdata\orderbook_snapshots\SOLUSDT")
        {
            var snapshots = new List<OrderBookSnapshot>();

            foreach (var file in Directory.GetFiles(folderPath, "*.json.gz"))
            {
                var timestamp = ParseTimestampFromFilename(Path.GetFileName(file));
                if (timestamp == null)
                    continue;

                using var fileStream = File.OpenRead(file);
                using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
                using var reader = new StreamReader(gzipStream);
                string json = reader.ReadToEnd();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                var bids = new List<(float qty, float price)>();
                var asks = new List<(float qty, float price)>();

                foreach (var bid in root.GetProperty("bids").EnumerateArray())
                {
                    float price = float.Parse(bid[0].GetString(), CultureInfo.InvariantCulture);
                    float qty = float.Parse(bid[1].GetString(), CultureInfo.InvariantCulture);
                    bids.Add((qty, price));
                }

                foreach (var ask in root.GetProperty("asks").EnumerateArray())
                {
                    float price = float.Parse(ask[0].GetString(), CultureInfo.InvariantCulture);
                    float qty = float.Parse(ask[1].GetString(), CultureInfo.InvariantCulture);
                    asks.Add((qty, price));
                }

                snapshots.Add(new OrderBookSnapshot
                {
                    Date = timestamp.Value,
                    Bids = bids,
                    Asks = asks
                });
            }
            return snapshots;
        }
        public static List<OrderBookSnapshot> importParallel(string folderPath = @"C:\Users\user\Desktop\stockdata\orderbook_snapshots\SOLUSDT")
        {
            var snapshots = new ConcurrentBag<OrderBookSnapshot>();

            var files = Directory.GetFiles(folderPath, "*.json.gz");

            Parallel.ForEach(files, file =>
            {
                var timestamp = ParseTimestampFromFilename(Path.GetFileName(file));
                if (timestamp == null)
                    return;

                using var fileStream = File.OpenRead(file);
                using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
                using var reader = new StreamReader(gzipStream);
                string json = reader.ReadToEnd();

                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                var bids = new List<(float qty, float price)>();
                var asks = new List<(float qty, float price)>();

                foreach (var bid in root.GetProperty("bids").EnumerateArray())
                {
                    float price = float.Parse(bid[0].GetString(), CultureInfo.InvariantCulture);
                    float qty = float.Parse(bid[1].GetString(), CultureInfo.InvariantCulture);
                    bids.Add((qty, price));
                }

                foreach (var ask in root.GetProperty("asks").EnumerateArray())
                {
                    float price = float.Parse(ask[0].GetString(), CultureInfo.InvariantCulture);
                    float qty = float.Parse(ask[1].GetString(), CultureInfo.InvariantCulture);
                    asks.Add((qty, price));
                }

                snapshots.Add(new OrderBookSnapshot
                {
                    Date = timestamp.Value,
                    Bids = bids,
                    Asks = asks
                });
            });

            // Return the list sorted by Date
            return snapshots.OrderBy(s => s.Date).ToList();
        }


        static DateTime? ParseTimestampFromFilename(string filename)
        {
            // Example: SOLUSDT_20250710_200500.json.gz
            try
            {
                var parts = filename.Split('_', '.');
                string datePart = parts[1]; // 20250710
                string timePart = parts[2]; // 200500

                string dateTimeStr = datePart + timePart; // 20250710200500

                return DateTime.ParseExact(dateTimeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }
            catch
            {
                return null;
            }
        }

    }
}