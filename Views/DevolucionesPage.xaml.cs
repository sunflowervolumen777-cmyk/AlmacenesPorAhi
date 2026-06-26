namespace AlmacenesPorAhi.Views;

public partial class DevolucionesPage : ContentPage
{
    public DevolucionesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.DevolucionesViewModel vm)
            vm.CargarDevoluciones();
    }
}
