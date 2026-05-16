using Core.Entities.Models;
using Logic.Processors;
using Logic.Services;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace Logic.Providers
{
    public class VehicleSpecProvider
    {
        private readonly GeminiApiService _apiService = new GeminiApiService();
        private readonly GeminiProcessor _processor = new GeminiProcessor();

        private static bool DevApiFallbacks =>
            string.Equals(ConfigurationManager.AppSettings["Eva:DevApiFallbacks"], "true", StringComparison.OrdinalIgnoreCase);

        private static VehicleSpecs DefaultVehicleSpecs(string brand, string model, int year)
        {
            return new VehicleSpecs
            {
                Brand = brand,
                Model = model,
                Year = year,
                BatteryCapacityKWh = 60,
                VehicleMassKg = 1850,
                EfficiencyWhPerKm = 155,
                RegenEfficiencyPercent = 35
            };
        }

        public async Task<VehicleSpecs> GetVehicleSpecs(string brand, string model, int year)
        {
            string prompt = BuildPrompt(brand, model, year);
            string responseJson = await _apiService.SendPrompt(prompt);

            if (string.IsNullOrEmpty(responseJson))
            {
                return DevApiFallbacks ? DefaultVehicleSpecs(brand, model, year) : null;
            }

            string rawText = _processor.ExtractText(responseJson);

            if (string.IsNullOrEmpty(rawText))
            {
                return DevApiFallbacks ? DefaultVehicleSpecs(brand, model, year) : null;
            }

            string cleanedJson = _processor.CleanJson(rawText);

            VehicleSpecs parsed = _processor.ParseVehicleSpecs(cleanedJson);
            if (parsed == null && DevApiFallbacks)
            {
                return DefaultVehicleSpecs(brand, model, year);
            }

            return parsed;
        }

        private string BuildPrompt(string brand, string model, int year)
        {
            return $@"
            Give me EV vehicle specifications in pure JSON only.
            Car:
            Brand: {brand}
            Model: {model}
            Year: {year}
            Return ONLY this JSON format:
            {{
              ""BatteryCapacityKWh"": number,
              ""VehicleMassKg"": number,
              ""EfficiencyWhPerKm"": number,
              ""RegenEfficiencyPercent"": number
            }}
            Do not include markdown.
            Do not include explanation.
            Only valid JSON.
            ";
        }
    }
}