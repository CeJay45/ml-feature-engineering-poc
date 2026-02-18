using ml.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ml.V2
{
    public class Dataprocessor<Entry, Datatype>() 
    {
        public IEnumerable<Func<List<Entry>, float?>> Features = [];
        public Func<int, IEnumerable<Func<List<Entry>, float?>>> Labels = x => [];
        public (float[][][] features, float[][] labels) Calculate(IEnumerable<Entry> entries, int length, int future)
        {
            int entries_length = entries.Count();
            if (entries_length <= length) throw new Exception("Too little data");

            int feature_length = Features.Count();
            int labels_length = Labels(future).Count();

            // Start position search
            int start = 0;
            for (int i = 1; start != i - 1; i++)
            {
                bool validFeatures = Features.All(x => x(entries.Skip(i).Take(length).ToList()) != null);
                bool validLabels = Labels(future).All(x => x(entries.Skip(i + future).Take(length).ToList()) != null);
                if (validFeatures && validLabels)
                    start = i - 1;
            }

            if (start + length + 1 >= entries_length)
                throw new Exception("Too little data");

            int dataset_size = entries_length - (start + length);
            var features = new float[dataset_size][][]; // [dataset_index][candle_index][feature_index]
            var labels = new float[dataset_size][];     // [dataset_index][label_index]

            int dataset_index = 0;

            for (int data_i = start; data_i < entries_length - (length + 1); data_i++)
            {
                var entryList = entries.ToList();

                features[dataset_index] = new float[length][]; // candles

                // Features: for each candle in the sliding window
                for (int candle_i = 0; candle_i < length; candle_i++)
                {
                    var window = entryList.Skip(data_i + candle_i).Take(length).ToList();
                    var featureValues = Features.Select(f => f(window)).Select(val => val ?? float.MinValue).ToArray();
                    features[dataset_index][candle_i] = featureValues;
                }

                // Labels: one set for the prediction window
                var labelWindow = entryList.Skip(data_i).Take(length + future).ToList();
                var labelValues = Labels(future).Select(lbl => lbl(labelWindow)).Select(val => val ?? float.MinValue).ToArray();
                labels[dataset_index] = labelValues;

                dataset_index++;
            }
            return (features, labels);
        }

        // Flatten jagged arrays into vectors
        public (float[][] features, float[][] labels) GetAsVectors(IEnumerable<Entry> entries, int length, int future)
            => CalculateAsync(entries, length, future).Out(out var d)
                                         .Then(() => (
                                             d.features.Select(f => f.SelectMany(x => x).ToArray()).ToArray(),
                                             d.labels
                                         ));

        public (float[][][] features, float[][] labels) CalculateAsync(IEnumerable<Entry> entries, int length, int future)
        {
            var entryList = entries.ToList();
            int entries_length = entryList.Count;
            if (entries_length <= length)
                throw new Exception("Too little data");

            int feature_length = Features.Count();
            int label_length = Labels(future).Count();

            // Start position search - remains sequential due to logic dependency
            int start = 0;
            for (int i = 1; start != i - 1; i++)
            {
                bool validFeatures = Features.All(x => x(entryList.Skip(i).Take(length).ToList()) != null);
                bool validLabels = Labels(future).All(x => x(entryList.Skip(i + future).Take(length).ToList()) != null);
                if (validFeatures && validLabels)
                    start = i - 1;
            }

            if (start + length + 1 >= entries_length)
                throw new Exception("Too little data");

            int dataset_size = entries_length - (start + length);

            // Prepare arrays
            var features = new float[dataset_size][][]; // [dataset_index][candle_index][feature_index]
            var labels = new float[dataset_size][];     // [dataset_index][label_index]

            Parallel.For(0, dataset_size, dataset_index =>
            {
                int data_i = start + dataset_index;

                var localFeatures = new float[length][];
                for (int candle_i = 0; candle_i < length; candle_i++)
                {
                    var window = entryList.Skip(data_i + candle_i).Take(length).ToList();
                    var featureValues = Features
                        .Select(f => f(window) ?? float.MinValue)
                        .ToArray();
                    localFeatures[candle_i] = featureValues;
                }
                features[dataset_index] = localFeatures;

                var labelWindow = entryList.Skip(data_i).Take(length + future).ToList();
                var labelValues = Labels(future)
                    .Select(lbl => lbl(labelWindow) ?? float.MinValue)
                    .ToArray();
                labels[dataset_index] = labelValues;
            });
            return (features, labels);
        }

    }
}
