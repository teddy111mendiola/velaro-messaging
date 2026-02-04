using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public interface IGoogleTranslateService
    {
        Task<GoogleTranslateResponse> TranslateAsync(string q, string source, string target);
        Task<GoogleTranslateResponse> TranslateAsync(IEnumerable<string> q, string source, string target);
        Task<string> DetectLanguage(string message);
        Task<(string language, float confidence)> DetectLanguageWithConfidence(string message);
    }

    public class GoogleTranslateService(HttpClient httpClient) : IGoogleTranslateService
    {
        public Task<GoogleTranslateResponse> TranslateAsync(string q, string source, string target)
        {
            return TranslateAsync(new[] { q }, source, target);
        }

        public async Task<GoogleTranslateResponse> TranslateAsync(IEnumerable<string> q, string source, string target)
        {
            var pairs = new List<KeyValuePair<string, string>>
            {
                new("key", AppSettings.GoogleTranslateApiKey),
                new("source", source),
                new("target", target)
            };

            pairs.AddRange(q.Select(item => new KeyValuePair<string, string>("q", item)));

            var queryString = QueryString.Create(pairs);
            var url = $"https://www.googleapis.com/language/translate/v2{queryString}";
            var resp = await httpClient.GetAsync(url);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (resp.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<GoogleTranslateResponse>(respContent);
            }

            throw new Exception(respContent);
        }

        public async Task<string> DetectLanguage(string message)
        {
            var (language, _) = await DetectLanguageWithConfidence(message);
            return language;
        }

        public async Task<(string language, float confidence)> DetectLanguageWithConfidence(string message)
        {
            var language = "";
            var confidence = 0f;
            var pairs = new List<KeyValuePair<string, string>>
            {
                new("key", AppSettings.GoogleTranslateApiKey),
                new("q", message)
            };

            var queryString = QueryString.Create(pairs);
            var url = $"https://www.googleapis.com/language/translate/v2/detect{queryString}";
            var resp = await httpClient.GetAsync(url);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (resp.IsSuccessStatusCode)
            {
                var response = JsonConvert.DeserializeObject<GoogleTranslateLanguageDetect>(respContent);
                var detection = response.Data.Detections[0][0];
                language = detection.Language;
                confidence = detection.Confidence;
            }

            return (language, confidence);
        }
    }

    public class GoogleTranslateResponse
    {
        [JsonProperty("data")]
        public GoogleTranslateData Data { get; set; }
    }

    public class GoogleTranslateData
    {
        [JsonProperty("translations")]
        public IEnumerable<GoogleTranslation> Translations { get; set; } = new List<GoogleTranslation>();
    }
    
    public class GoogleTranslation
    {
        [JsonProperty("translatedText")]
        public string TranslatedText { get; set; }
    }
    
    public class GoogleTranslateLanguageDetect
    {
        [JsonProperty("data")]
        public GoogleTranslateLanguageDetectData Data { get; set; }
    }
    
    public class GoogleTranslateLanguageDetectData
    {
        [JsonProperty("detections")]
        public List<List<GoogleLanguageDetect>> Detections { get; set; }
    }

    public class GoogleLanguageDetect
    {
        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("confidence")]
        public float Confidence { get; set; }

        [JsonProperty("isReliable")]
        public bool IsReliable { get; set; }
    }
    
    
}
