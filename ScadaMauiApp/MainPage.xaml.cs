using ScadaMauiApp.Models;
using ScadaMauiApp.Services;

namespace ScadaMauiApp;

public partial class MainPage : ContentPage
{
    private readonly ScadaApiService _apiService;

    public MainPage()
    {
        InitializeComponent();
        _apiService = new ScadaApiService();

        // Cargar datos al iniciar
        LoadDataAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            // Mostrar indicador de carga
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;
            StatusLabel.Text = "Cargando datos...";
            StatusLabel.TextColor = Colors.Gray;

            // Obtener últimas lecturas
            var readings = await _apiService.GetLatestReadingsAsync();

            if (readings.Count > 0)
            {
                ReadingsCollection.ItemsSource = readings;
                StatusLabel.Text = $"Última actualización: {DateTime.Now:HH:mm:ss}";
                StatusLabel.TextColor = Colors.Green;
            }
            else
            {
                StatusLabel.Text = "No se pudieron obtener datos. Verifica la conexión.";
                StatusLabel.TextColor = Colors.Red;
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error: {ex.Message}";
            StatusLabel.TextColor = Colors.Red;
            await DisplayAlert("Error", $"No se pudo conectar al servidor:\n{ex.Message}", "OK");
        }
        finally
        {
            // Ocultar indicador de carga
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnSendCommandClicked(object sender, EventArgs e)
    {
        try
        {
            // Validar entrada
            if (string.IsNullOrWhiteSpace(VelocityEntry.Text))
            {
                await DisplayAlert("Error", "Ingrese un valor de velocidad", "OK");
                return;
            }

            if (!decimal.TryParse(VelocityEntry.Text, out decimal velocity))
            {
                await DisplayAlert("Error", "Ingrese un valor numérico válido", "OK");
                return;
            }

            if (velocity < 0 || velocity > 3000)
            {
                await DisplayAlert("Error", "La velocidad debe estar entre 0 y 3000 RPM", "OK");
                return;
            }

            // Confirmar acción
            bool confirm = await DisplayAlert(
                "Confirmar Comando",
                $"¿Enviar comando para cambiar velocidad a {velocity} RPM?",
                "Sí",
                "No");

            if (!confirm)
                return;

            // Mostrar indicador
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;
            StatusLabel.Text = "Enviando comando...";

            // Crear y enviar comando
            var command = new CreateCommandDto
            {
                VariableId = 1, // ID de Velocidad Motor
                CommandType = "SET_VALUE",
                TargetValue = velocity
            };

            bool success = await _apiService.SendCommandAsync(command);

            if (success)
            {
                await DisplayAlert("Éxito", $"Comando enviado: {velocity} RPM", "OK");
                VelocityEntry.Text = string.Empty;

                // Esperar un poco para que el Collector ejecute el comando
                await Task.Delay(2000);

                // Recargar datos
                await LoadDataAsync();
            }
            else
            {
                await DisplayAlert("Error", "No se pudo enviar el comando", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error al enviar comando:\n{ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnStopMotorClicked(object sender, EventArgs e)
    {
        try
        {
            bool confirm = await DisplayAlert(
                "Confirm Stop",
                "Stop motor? (Set speed to 0)",
                "Yes",
                "No");

            if (!confirm)
                return;

            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;
            StatusLabel.Text = "Stopping motor...";

            var command = new CreateCommandDto
            {
                VariableId = 1,
                CommandType = "SET_VALUE",
                TargetValue = 0
            };

            bool success = await _apiService.SendCommandAsync(command);

            if (success)
            {
                await DisplayAlert("Success", "Motor stopped", "OK");
                VelocityEntry.Text = string.Empty;
                await Task.Delay(2000);
                await LoadDataAsync();
            }
            else
            {
                await DisplayAlert("Error", "Could not send command", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error stopping motor:\n{ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }
}
