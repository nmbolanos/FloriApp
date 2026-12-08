using FloriApp.Data;
using FloriApp.Views;

namespace FloriApp;

public partial class App : Application
{
    private readonly FloriAppDatabase _database;

    public App(FloriAppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navPage = new NavigationPage(new CajasListPage(_database));
        return new Window(navPage) { Title = "FloriApp" };
    }
}
