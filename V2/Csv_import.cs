using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ml.V2
{
    public class Csv_import<Entry>(Func<IEnumerable<string>, Entry> convert)
    {
        public IEnumerable<Entry> Read(string filepath)
        {
            if (!File.Exists(filepath)) throw new FileNotFoundException();
            foreach (string line in File.ReadAllLines(filepath))
            {
                yield return convert(line.Split(';'));
            }
        }

        // New: read from Stream (CSV contents inside ZIP)
        public IEnumerable<Entry> ReadFromStream(Stream stream)
        {
            using (var reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(line)) continue;

                    yield return convert(line.Split(','));
                }
            }
        }
    }
}