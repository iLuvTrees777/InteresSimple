namespace InteresSimple.Maui.Models;

public static class CalculadoraInteresSimple
{
    public static decimal CalcularInteresDelPeriodo(decimal capital, decimal tasaPorcentaje, decimal años)
    {
        decimal tasa = tasaPorcentaje / 100m;
        return capital * tasa * años;
    }

    public static decimal CalcularImporteTotalPagado(decimal capital, decimal tasaPorcentaje, decimal años)
    {
        return capital + CalcularInteresDelPeriodo(capital, tasaPorcentaje, años);
    }
}