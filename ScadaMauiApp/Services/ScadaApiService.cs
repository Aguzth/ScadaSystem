using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Text.Json;
using ScadaMauiApp.Models;

namespace ScadaMauiApp.Services;

public class ScadaApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "http://192.168.0.215:5002/api";

    public ScadaApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    // Obtener todas las variables
    public async Task<List<Variable>> GetVariablesAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<Variable>>($"{_baseUrl}/variables");
            return response ?? new List<Variable>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error obteniendo variables: {ex.Message}");
            return new List<Variable>();
        }
    }

    // Obtener últimas lecturas
    public async Task<List<ReadingDto>> GetLatestReadingsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<ReadingDto>>($"{_baseUrl}/readings/latest");
            return response ?? new List<ReadingDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error obteniendo lecturas: {ex.Message}");
            return new List<ReadingDto>();
        }
    }

    // Obtener lecturas de una variable específica
    public async Task<List<ReadingDto>> GetReadingsAsync(int variableId, int limit = 50)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<ReadingDto>>(
                $"{_baseUrl}/readings?variableId={variableId}&limit={limit}");
            return response ?? new List<ReadingDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error obteniendo lecturas: {ex.Message}");
            return new List<ReadingDto>();
        }
    }

    // Enviar comando
    public async Task<bool> SendCommandAsync(CreateCommandDto command)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/commands", command);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error enviando comando: {ex.Message}");
            return false;
        }
    }
}