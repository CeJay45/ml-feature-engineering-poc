using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Compression;

using System.Threading.Tasks;

namespace ml.V2.Binance
{
    public class BinanceZipCsvReader(string directoryPath)
    {
        public List<BinanceCandleEntry> ReadAll()
        {
            var converter = new Func<IEnumerable<string>, BinanceCandleEntry>(fields =>
            {
                var arr = fields.ToArray();

                long openTimeMs = long.Parse(arr[0]);
                DateTime openTimeDate = DateTimeOffset.FromUnixTimeMilliseconds(openTimeMs / 1000).UtcDateTime;

                return new BinanceCandleEntry
                {
                    OpenTime = openTimeMs,
                    OpenTimeDate = openTimeDate,
                    Open = float.Parse(arr[1]),
                    High = float.Parse(arr[2]),
                    Low = float.Parse(arr[3]),
                    Close = float.Parse(arr[4]),
                    Volume = float.Parse(arr[5]),
                    CloseTime = long.Parse(arr[6]),
                    QuoteAssetVolume = float.Parse(arr[7]),
                    NumberOfTrades = int.Parse(arr[8]),
                    TakerBuyBaseAssetVolume = float.Parse(arr[9]),
                    TakerBuyQuoteAssetVolume = float.Parse(arr[10])
                };
            });

            var csvImporter = new Csv_import<BinanceCandleEntry>(converter);

            var allEntries = new List<BinanceCandleEntry>();

            foreach (var zipFilePath in Directory.EnumerateFiles(directoryPath, "*.zip"))
            {
                using (var zip = ZipFile.OpenRead(zipFilePath))
                {
                    var entry = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase));
                    if (entry == null) continue;

                    using (var stream = entry.Open())
                    {
                        var entries = csvImporter.ReadFromStream(stream);
                        allEntries.AddRange(entries);
                    }
                }
            }

            return allEntries;
        }
    }

}