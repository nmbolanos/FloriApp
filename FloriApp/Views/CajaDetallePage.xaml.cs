using FloriApp.Data;
using FloriApp.Models;

namespace FloriApp.Views;

public partial class CajaDetallePage : ContentPage
{
    private readonly FloriAppDatabase _database;
    private readonly int _cajaId;
    private Caja? _caja;

    public CajaDetallePage(FloriAppDatabase database, int cajaId)
    {
        InitializeComponent();
        _database = database;
        _cajaId = cajaId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarDetalleAsync();
    }

    private async Task CargarDetalleAsync()
    {
        _caja = await _database.GetCajaByIdAsync(_cajaId);
        if (_caja is null)
        {
            await Navigation.PopAsync();
            return;
        }

        var stats = await _database.GetEstadisticasCajaAsync(_cajaId);
        var bonches = await _database.GetBonchesByCajaAsync(_cajaId);

        EtiquetaLabel.Text = _caja.CodigoEtiqueta;
        ClienteLabel.Text = $"Cliente: {_caja.Cliente}";
        TipoCajaLabel.Text = _caja.TipoCajaDescripcion;

        EstadoBadgeLabel.Text = _caja.Estado;
        EstadoBadge.BackgroundColor = _caja.EsCerrada
            ? Color.FromArgb("#FCE8EE")
            : Color.FromArgb("#E8F5EE");
        EstadoBadgeLabel.TextColor = _caja.EsCerrada
            ? Color.FromArgb("#9E1B42")
            : Color.FromArgb("#2E7D5B");

        if (!string.IsNullOrWhiteSpace(_caja.UltimoMotivoReapertura))
        {
            ReaperturaInfoLabel.IsVisible = true;
            ReaperturaInfoLabel.Text = $"Última reapertura: {_caja.UltimoMotivoReapertura}";
        }
        else
        {
            ReaperturaInfoLabel.IsVisible = false;
        }

        BonchesCountLabel.Text = stats.CapacidadTexto;
        TallosCountLabel.Text = stats.TotalTallos.ToString();
        VariedadesCountLabel.Text = stats.VariedadesDistintas.ToString();
        CapacidadProgressBar.Progress = stats.Progreso;

        if (stats.BonchesRechazados > 0)
        {
            RechazadosInfoLabel.IsVisible = true;
            RechazadosInfoLabel.Text = $"{stats.BonchesRechazados} bonche(s) rechazado(s) — no cuentan en la capacidad de la caja.";
        }
        else
        {
            RechazadosInfoLabel.IsVisible = false;
        }

        BannerCerrada.IsVisible = _caja.EsCerrada;
        if (_caja.EsCerrada && _caja.FechaCierre.HasValue)
        {
            BannerCerradaLabel.Text = $"Caja cerrada el {_caja.FechaCierre.Value:dd/MM/yyyy HH:mm}. Solo lectura.";
        }

        AccionesArmandoGrid.IsVisible = !_caja.EsCerrada;
        AccionesSecundariasArmandoGrid.IsVisible = !_caja.EsCerrada;
        ReabrirCajaBtn.IsVisible = _caja.EsCerrada;

        BonchesCollectionView.ItemsSource = bonches;
    }

    private async void OnAgregarBoncheClicked(object? sender, EventArgs e)
    {
        if (_caja is null || _caja.EsCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "No se pueden agregar bonches a una caja cerrada.", "Entendido");
            return;
        }

        await Navigation.PushAsync(new BoncheFormPage(_database, _cajaId));
    }

    private async void OnBoncheTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not BoncheDetalle detalle)
            return;

        if (_caja is null || _caja.EsCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "Esta caja está cerrada y no permite editar sus bonches.", "Entendido");
            return;
        }

        await Navigation.PushAsync(new BoncheFormPage(_database, _cajaId, detalle.Bonche));
    }

    private async void OnEditarCajaClicked(object? sender, EventArgs e)
    {
        if (_caja is null || _caja.EsCerrada)
        {
            await DisplayAlertAsync("Caja cerrada", "No se puede editar una caja cerrada.", "Entendido");
            return;
        }

        await Navigation.PushAsync(new CajaRegistroPage(_database, _caja));
    }

    private async void OnCerrarCajaClicked(object? sender, EventArgs e)
    {
        var confirmar = await DisplayAlertAsync(
            "Cerrar Caja",
            "¿Confirmas cerrar esta caja? Una vez cerrada no podrá editarse sin reabrirla.",
            "Sí, cerrar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = await _database.CerrarCajaAsync(_cajaId);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("No se puede cerrar", resultado.Mensaje, "Entendido");
            return;
        }

        await CargarDetalleAsync();
    }

    private async void OnReabrirCajaClicked(object? sender, EventArgs e)
    {
        var motivo = await DisplayPromptAsync(
            "Reabrir Caja",
            "Ingresa el motivo obligatorio para reabrir esta caja:",
            accept: "Reabrir",
            cancel: "Cancelar",
            placeholder: "Ej. Corrección de longitud o variedad",
            maxLength: 250);

        if (motivo is null)
            return;

        var resultado = await _database.ReabrirCajaAsync(_cajaId, motivo);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("Motivo obligatorio", resultado.Mensaje, "Entendido");
            return;
        }

        await CargarDetalleAsync();
    }

    private async void OnEliminarCajaClicked(object? sender, EventArgs e)
    {
        var confirmar = await DisplayAlertAsync(
            "Eliminar Caja",
            "Se eliminará la caja y todos sus bonches. ¿Deseas continuar?",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = await _database.DeleteCajaAsync(_cajaId);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("Error", resultado.Mensaje, "Entendido");
            return;
        }

        await Navigation.PopAsync();
    }
}
