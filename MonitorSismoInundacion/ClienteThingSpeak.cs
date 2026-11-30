using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace MonitorSismoInundacion
{
    public class ClienteThingSpeak
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public async Task<string> EnviarDatosAsync(string apiKey, double vibracion, int contTemblores, double nivelAgua, int contInundaciones)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return "Aviso: Escribe tu Write API Key";
            }

            try
            {
                string f1 = vibracion.ToString(CultureInfo.InvariantCulture);
                string f2 = contTemblores.ToString();
                string f3 = nivelAgua.ToString(CultureInfo.InvariantCulture);
                string f4 = contInundaciones.ToString();

                string url = $"https://api.thingspeak.com/update?api_key={apiKey.Trim()}&field1={f1}&field2={f2}&field3={f3}&field4={f4}";

                HttpResponseMessage response = await httpClient.GetAsync(url);
                string resultado = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && resultado != "0")
                {
                    return $"Enviado a ThingSpeak (Registro #{resultado})";
                }
                else
                {
                    return "Aviso: Espera 15 seg entre envíos (Límite ThingSpeak)";
                }
            }
            catch (Exception ex)
            {
                return $"Error de red: {ex.Message}";
            }
        }
    }
}