using FloriApp.Data;
using FloriApp.Models;

namespace FloriApp.Views;

public partial class BoncheFormPage : ContentPage
{
    private readonly FloriAppDatabase _database;
    private readonly int _cajaId;
    private readonly Bonche _bonche;
    private List<Variedad> _variedades = [];

    private static readonly string[] CausasComunes =
    [
        "Botrytis",
        "Tallo torcido",
        "Cabeza pequeña",
        "Daño mecánico",
        "Plaga o manchas",
        "Deshidratación",
        "Otro"
    ];

    public BoncheFormPage(FloriAppDatabase database, int cajaId, Bonche? boncheEditar = null)
    {
        InitializeComponent();
        _database = database;
        _cajaId = cajaId;
        _bonche = boncheEditar ?? new Bonche { CajaId = cajaId };

        CausaRapidaPicker.ItemsSource = CausasComunes;
        Title = _bonche.Id > 0 ? "Editar Bonche" : "Nuevo Bonche";
        EliminarBtn.IsVisible = _bonche.Id > 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_variedades.Count == 0)
        {
            _variedades = await _database.GetVariedadesAsync();
            VariedadPicker.ItemsSource = _variedades;

            if (_bonche.Id > 0)
            {
                var idx = _variedades.FindIndex(v => v.Id == _bonche.VariedadId);
                if (idx >= 0)
                    VariedadPicker.SelectedIndex = idx;

                LongitudEntry.Text = _bonche.LongitudCm.ToString();
                BloqueEntry.Text = _bonche.Bloque;
                CosechadorEntry.Text = _bonche.Cosechador;
                RechazadoSwitch.IsToggled = _bonche.Rechazado;
                CausaRechazoContainer.IsVisible = _bonche.Rechazado;
                CausaRechazoEntry.Text = _bonche.CausaRechazo;
            }
            else if (_variedades.Count > 0)
            {
                VariedadPicker.SelectedIndex = 0;
            }

            ActualizarTallosEnTiempoReal();
        }
    }

    private void OnVariedadChanged(object? sender, EventArgs e)
    {
        if (VariedadPicker.SelectedItem is Variedad variedad)
        {
            RangoVariedadLabel.Text = $"Rango válido para {variedad.Nombre}: {variedad.LongitudMinCm} a {variedad.LongitudMaxCm} cm.";
        }
    }

    private void OnLongitudTextChanged(object? sender, TextChangedEventArgs e)
    {
        ActualizarTallosEnTiempoReal();
    }

    private void ActualizarTallosEnTiempoReal()
    {
        if (int.TryParse(LongitudEntry.Text, out var longitud) && longitud > 0)
        {
            var tallos = Bonche.CalcularTallosPorLongitud(longitud);
            TallosCalculadosLabel.Text = $"{tallos} tallos";

            if (VariedadPicker.SelectedItem is Variedad v)
            {
                var valido = longitud >= v.LongitudMinCm && longitud <= v.LongitudMaxCm;
                RangoVariedadLabel.TextColor = valido
                    ? Color.FromArgb("#2E7D5B")
                    : Color.FromArgb("#C62828");
                RangoVariedadLabel.Text = valido
                    ? $"Longitud válida ({v.LongitudMinCm}-{v.LongitudMaxCm} cm)."
                    : $"Fuera de rango para {v.Nombre}: debe ser {v.LongitudMinCm}-{v.LongitudMaxCm} cm.";
            }
        }
        else
        {
            TallosCalculadosLabel.Text = "25 tallos";
        }
    }

    private void OnRechazadoToggled(object? sender, ToggledEventArgs e)
    {
        CausaRechazoContainer.IsVisible = e.Value;
    }

    private void OnCausaRapidaChanged(object? sender, EventArgs e)
    {
        if (CausaRapidaPicker.SelectedItem is string causa && causa != "Otro")
        {
            CausaRechazoEntry.Text = causa;
        }
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (VariedadPicker.SelectedItem is not Variedad variedad)
        {
            await DisplayAlertAsync("Validación", "Selecciona una variedad de rosa.", "Entendido");
            return;
        }

        if (!int.TryParse(LongitudEntry.Text, out var longitudCm) || longitudCm <= 0)
        {
            await DisplayAlertAsync("Validación", "Ingresa una longitud válida en centímetros.", "Entendido");
            return;
        }

        _bonche.CajaId = _cajaId;
        _bonche.VariedadId = variedad.Id;
        _bonche.LongitudCm = longitudCm;
        _bonche.Tallos = Bonche.CalcularTallosPorLongitud(longitudCm);
        _bonche.Bloque = BloqueEntry.Text ?? string.Empty;
        _bonche.Cosechador = CosechadorEntry.Text ?? string.Empty;
        _bonche.Rechazado = RechazadoSwitch.IsToggled;
        _bonche.CausaRechazo = _bonche.Rechazado ? (CausaRechazoEntry.Text ?? string.Empty) : string.Empty;

        var resultado = await _database.SaveBoncheAsync(_bonche);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("Validación", resultado.Mensaje, "Entendido");
            return;
        }

        await Navigation.PopAsync();
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        var confirmar = await DisplayAlertAsync(
            "Eliminar Bonche",
            "¿Deseas eliminar este bonche de la caja?",
            "Eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        var resultado = await _database.DeleteBoncheAsync(_bonche.Id);
        if (!resultado.Exito)
        {
            await DisplayAlertAsync("Error", resultado.Mensaje, "Entendido");
            return;
        }

        await Navigation.PopAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
