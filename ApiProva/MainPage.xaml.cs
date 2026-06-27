using ApiProva.Models;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace ApiProva;
public partial class MainPage : ContentPage
{
    private readonly HttpClient _httpClient = new HttpClient();

    // Obtenha sua chave gratuita se cadastrando em openweathermap.org
    private const string OpenWeatherApiKey = "SUA_CHAVE_AQUI";

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnBuscarClimaPorCepPressed(object sender, EventArgs e)
    {
        var searchBar = (SearchBar)sender;
        string cep = searchBar.Text?.Trim();

        if (string.IsNullOrEmpty(cep) || cep.Length != 8)
        {
            await DisplayAlert("Aviso", "Por favor, insira um CEP válido de 8 dígitos.", "OK");
            return;
        }

        try
        {
            // PASSO 1: Buscar Cidade pelo CEP (ViaCEP)
            string viaCepUrl = $"https://viacep.com.br/ws/{cep}/json/";
            string viaCepJson = await _httpClient.GetStringAsync(viaCepUrl);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var localizacao = JsonSerializer.Deserialize<ViaCepResponse>(viaCepJson, options);

            if (localizacao == null || localizacao.Erro == "true")
            {
                await DisplayAlert("Erro", "CEP não encontrado.", "OK");
                return;
            }

            string cidade = localizacao.Localidade;
            lblCidade.Text = $"Cidade: {cidade} - {localizacao.Uf}";

            // PASSO 2: Buscar o clima atual usando o nome da cidade (OpenWeather)
            // 'units=metric' converte de Kelvin para graus Celsius automaticamente
            // 'lang=pt_br' traduz as condições climáticas ("chuva", "céu limpo")
            string weatherUrl = $"https://openweathermap.org{Uri.EscapeDataString(cidade)}&appid={OpenWeatherApiKey}&units=metric&lang=pt_br";

            string weatherJson = await _httpClient.GetStringAsync(weatherUrl);
            var clima = JsonSerializer.Deserialize<WeatherResponse>(weatherJson, options);

            if (clima != null)
            {
                // PASSO 3: Atualizar a Interface do Usuário com os dados em tempo real
                lblTemperatura.Text = $"Temperatura: {clima.Main.Temp:F1} °C";
                lblUmidade.Text = $"Umidade: {clima.Main.Humidity}%";

                if (clima.Weather.Length > 0)
                {
                    lblCondicao.Text = $"Condição: {clima.Weather[0].Description}";
                }
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlert("Erro de Rede", "Verifique sua conexão com a internet.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Falha ao processar requisição: {ex.Message}", "OK");
        }
    }
}

