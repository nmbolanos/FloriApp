using FloriApp.Data;
using FloriApp.Models;

namespace FloriApp.Views;

public partial class CajaRegistroPage : ContentPage
{
    private readonly FloriAppDatabase _database;
    private readonly Caja _caja;
    private string _tipoSeleccionado = Caja.TipoQB;

    public CajaRegistroPage(FloriAppDatabase database, Caja? cajaEditar = null)
    {
        InitializeComponent();
        _database = database;
        _caja = cajaEditar ?? new Caja();

        if (_caja.Id > 0)
        {
            Title = "Editar Caja";
            ClienteEntry.Text = _caja.Cliente;
            EtiquetaEntry.Text = _caja.CodigoEtiqueta;
            _tipoSeleccionado = _caja.TipoCaja;
        }
        else
        {
            Title = "Nueva Caja";
            GenerarEtiquetaSugerida();
        }

        ActualizarBotonesTipo();
    }

    private void GenerarEtiquetaSugerida()
    {
        EtiquetaEntry.Text = $"FL-{DateTime.Now:yyMMdd}-{Random.Shared.Next(100, 999)}";
    }

    private void ActualizarBotonesTipo()
    {
        var esQb = _tipoSeleccionado == Caja.TipoQB;

        TipoQbBtn.BackgroundColor = esQb ? Color.FromArgb("#9E1B42") : Colors.White;
        TipoQbBtn.TextColor = esQb ? Colors.White : Color.FromArgb("#6E5860");
        TipoQbBtn.BorderColor = Color.FromArgb("#F0E2E6");
        TipoQbBtn.BorderWidth = esQb ? 0 : 1.2;

        TipoHbBtn.BackgroundColor = !esQb ? Color.FromArgb("#9E1B42") : Colors.White;
        TipoHbBtn.TextColor = !esQb ? Colors.White : Color.FromArgb("#6E5860");
        TipoHbBtn.BorderColor = Color.FromArgb("#F0E2E6");
        TipoHbBtn.BorderWidth = !esQb ? 0 : 1.2;

        CapacidadInfoLabel.Text = esQb
            ? "Cuarto de Caja (QB): admite hasta 4 bonches válidos. Los bonches rechazados no ocupan cupo."
            : "Media Caja (HB): admite hasta 8 bonches válidos. Los bonches rechazados no ocupan cupo.";
    }

    private void OnTipoCajaClicked(object? sender, EventArgs e)
    {
        _tipoSeleccionado = sender == TipoHbBtn ? Caja.TipoHB : Caja.TipoQB;
        ActualizarBotonesTipo();
    }

    private void OnGenerarEtiquetaClicked(object? sender, EventArgs e)
    {
        GenerarEtiquetaSugerida();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        _caja.Cliente = ClienteEntry.Text ?? string.Empty;
        _caja.CodigoEtiqueta = EtiquetaEntry.Text ?? string.Empty;
        _caja.TipoCaja = _tipoSeleccionado;

        var resultado = await _database.SaveCajaAsync(_caja);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("Validación", resultado.Mensaje, "Entendido");
            return;
        }

        await Navigation.PopAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
