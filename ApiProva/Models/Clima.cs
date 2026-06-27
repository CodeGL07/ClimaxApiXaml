using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;

namespace ApiProva.Models
{
    // Modelo para receber a cidade através do CEP
    public class ViaCepResponse
    {
        public string Localidade { get; set; } // Representa o nome da cidade
        public string Uf { get; set; }
        public string Erro { get; set; }
    }

    // Modelo simplificado para receber o clima atual do OpenWeather
    public class WeatherResponse
    {
        public MainData Main { get; set; }
        public WeatherDescription[] Clima { get; set; }
    }

    public class MainData
    {
        public double Temperatura { get; set; }
        public int Umidade { get; set; }
    }

    public class WeatherDescription
    {
        public string Descricao { get; set; }
    }

}
