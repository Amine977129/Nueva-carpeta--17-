using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;

class Program
{
    static void Main()
    {
        string apiUrl = "https://api.coingecko.com/api/v3/simple/price?ids=bitcoin&vs_currencies=eur";

        HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp");

        decimal precioAnterior = -1;

        Console.WriteLine("Monitoreo del precio de Bitcoin...");
        Console.WriteLine("----------------------------------");

        while (true)
        {
            try
            {
                HttpResponseMessage response = client.GetAsync(apiUrl).Result;

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    Console.WriteLine(" . Esperando 30 segundos...");
                    Thread.Sleep(30000);
                    continue;
                }

                string respuesta = response.Content.ReadAsStringAsync().Result;

                using JsonDocument json = JsonDocument.Parse(respuesta);

                decimal precioActual = json.RootElement
                    .GetProperty("bitcoin")
                    .GetProperty("eur")
                    .GetDecimal();

                Console.WriteLine($"Precio actual: {precioActual} €");

                if (precioAnterior != -1 && precioActual != precioAnterior)
                {
                    Console.WriteLine($" Cambio detectado: {precioAnterior} € -> {precioActual} €");
                }

                precioAnterior = precioActual;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            Thread.Sleep(20000); 
        }
    }
}