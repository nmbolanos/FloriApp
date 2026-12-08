using FloriApp.Data;
using FloriApp.Models;

namespace FloriApp.Views;

public partial class CajasListPage : ContentPage
{
    private readonly FloriAppDatabase _database;
    private string _filtroActual = "Todas";

    public CajasListPage(FloriAppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarCajasAsync();
    }

    private async Task CargarCajasAsync()
    {
        ActualizarEstilosFiltros();

        var todas = await _database.GetCajasResumenAsync();
        var armando = todas.Count(c => !c.EsCerrada);
        var cerradas = todas.Count(c => c.EsCerrada);

        ContadoresHeaderLabel.Text = $"{todas.Count} cajas • {armando} armando • {cerradas} cerradas";

        var filtradas = _filtroActual switch
        {
            Caja.EstadoArmando => todas.Where(c => !c.EsCerrada).ToList(),
            Caja.EstadoCerrada => todas.Where(c => c.EsCerrada).ToList(),
            _ => todas
        };

        CajasCollectionView.ItemsSource = filtradas;
    }

    private void ActualizarEstilosFiltros()
    {
        SetFiltroEstilo(FiltroTodasBtn, _filtroActual == "Todas");
        SetFiltroEstilo(FiltroArmandoBtn, _filtroActual == Caja.EstadoArmando);
        SetFiltroEstilo(FiltroCerradaBtn, _filtroActual == Caja.EstadoCerrada);
    }

    private static void SetFiltroEstilo(Button btn, bool activo)
    {
        if (activo)
        {
            btn.BackgroundColor = Color.FromArgb("#9E1B42");
            btn.TextColor = Colors.White;
            btn.BorderWidth = 0;
        }
        else
        {
            btn.BackgroundColor = Colors.White;
            btn.TextColor = Color.FromArgb("#6E5860");
            btn.BorderColor = Color.FromArgb("#F0E2E6");
            btn.BorderWidth = 1;
        }
    }

    private async void OnFiltroClicked(object? sender, EventArgs e)
    {
        if (sender == FiltroTodasBtn)
            _filtroActual = "Todas";
        else if (sender == FiltroArmandoBtn)
            _filtroActual = Caja.EstadoArmando;
        else if (sender == FiltroCerradaBtn)
            _filtroActual = Caja.EstadoCerrada;

        await CargarCajasAsync();
    }

    private async void OnNuevaCajaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CajaRegistroPage(_database));
    }

    private async void OnReporteRechazosClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReporteRechazosPage(_database));
    }

    private async void OnCajaTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not CajaResumen resumen)
            return;

        await Navigation.PushAsync(new CajaDetallePage(_database, resumen.Id));
    }
}
