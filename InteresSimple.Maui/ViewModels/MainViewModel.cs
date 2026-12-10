using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // Entradas
    [ObservableProperty]
    private string montoInicial = string.Empty;

    [ObservableProperty]
    private string tasaInteres = string.Empty;

    [ObservableProperty]
    private string duracionAños = string.Empty;

    // Salidas
    [ObservableProperty]
    private string interesAnual = string.Empty;

    [ObservableProperty]
    private string importeTotal = string.Empty;

    [RelayCommand]
    private void Calcular()
    {
        if (decimal.TryParse(MontoInicial, out decimal capital) &&
            decimal.TryParse(TasaInteres, out decimal tasa) &&
            decimal.TryParse(DuracionAños, out decimal años))
        {
            decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(capital, tasa, años);
            decimal total = CalculadoraInteresSimple.CalcularImporteTotalPagado(capital, tasa, años);

            InteresAnual = interes.ToString("C2");
            ImporteTotal = total.ToString("C2");
        }
        else
        {
            InteresAnual = "Datos inválidos";
            ImporteTotal = "Datos inválidos";
        }
    }

    [RelayCommand]
    private void Limpiar()
    {
        MontoInicial = string.Empty;
        TasaInteres = string.Empty;
        DuracionAños = string.Empty;
        InteresAnual = string.Empty;
        ImporteTotal = string.Empty;
    }
}