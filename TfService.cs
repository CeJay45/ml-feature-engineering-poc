using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TensorflowSDK.Services
{
    public static class TfService
    {
        private static HttpClient _httpClient => new()
        {
            Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite)
        };

        public static async Task TrainModelAsync(int batchSize, int[] layers, string trainingFile)
        {
            var modelData = new ModelData
            {
                layers = layers
            };
            var response = await _httpClient.PostAsJsonAsync($"http://127.0.0.1:5000/train/{batchSize}/{trainingFile}", modelData);
            response.EnsureSuccessStatusCode();
        }
        public static async Task<double[][]> PredictAsync(string modelId, float[] inputData)
        {
            var response = await _httpClient.PostAsJsonAsync($"http://127.0.0.1:5000/predict/{modelId}", new { data = inputData });
            response.EnsureSuccessStatusCode();

            // Read the response as a string
            var jsonString = await response.Content.ReadAsStringAsync();

            // Deserialize the JSON string into the PredictionResponse class
            var predictionResponse = System.Text.Json.JsonSerializer.Deserialize<PredictionResponse>(jsonString);

            // Assuming you want the first set of predictions
            return predictionResponse.Predictions; // Return the first array of predictions
        }
        public static async Task Sha()
        {
            var d = await _httpClient.GetAsync("http://127.0.0.1:5000/sha");
        }
        public static async Task SaveToFIle<T>(this ICollection<TrainingDataPackage<T>> inputs, string filename) => await SaveToFIle(filename, inputs);
        public static async Task SaveToFIle<T>(string filename, ICollection<TrainingDataPackage<T>> inputs)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                foreach (var point in inputs)
                {
                    string jsonLine = JsonConvert.SerializeObject(point);
                    writer.WriteLine(jsonLine);
                }
            }

        }

        public static async Task<string> UploadFileAsync(string filePath)
        {
            using (var content = new MultipartFormDataContent())
            {
                var fileName = Path.GetFileName(filePath);
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

                content.Add(new StreamContent(fileStream), "file", fileName);

                var response = await _httpClient.PostAsync("http://127.0.0.1:5000/upload", content);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
        }

        public static T Out<T>(this T obj, out T value)
        {
            value = obj;
            return obj;
        }
    }
    public class ModelData
    {
        public string id { get; set; }
        public int[] layers { get; set; }
        public string activation { get; set; }
        public object input_shape { get; set; }
    }
    public class PredictionResponse
    {
        public double[][] Predictions { get; set; }
    }
    public class TrainingDataPackage<T>
    {
        public T[] X { get; set; } = [];
        public T[] y { get; set; } = [];
    }

}