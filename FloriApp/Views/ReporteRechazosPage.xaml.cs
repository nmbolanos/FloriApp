using FloriApp.Data;
using FloriApp.Models;

namespace FloriApp.Views;

public partial class ReporteRechazosPage : ContentPage
{
    private readonly FloriAppDatabase _database;

    public ReporteRechazosPage(FloriAppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarReporteAsync(FiltroSearchBar.Text);
    }

    private async Task CargarReporteAsync(string? filtro)
    {
        var items = await _database.GetReporteRechazosAsync(filtro);
        RechazosCollectionView.ItemsSource = items;

        TotalBonchesLabel.Text = items.Count.ToString();
        TotalTallosLabel.Text = items.Sum(i => i.Tallos).ToString();

        var topCausa = items
            .GroupBy(i => i.CausaRechazo)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        CausaPrincipalLabel.Text = topCausa is not null
            ? $"Causa principal: {topCausa.Key} ({topCausa.Count()} bonche(s))"
            : "Causa principal: Sin registros";
    }

    private async void OnFiltroTextChanged(object? sender, TextChangedEventArgs e)
    {
        await CargarReporteAsync(e.NewTextValue);
    }

    private async void OnRechazoTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not RechazoReporteItem item)
            return;

        await Navigation.PushAsync(new CajaDetallePage(_database, item.CajaId));
    }
}
