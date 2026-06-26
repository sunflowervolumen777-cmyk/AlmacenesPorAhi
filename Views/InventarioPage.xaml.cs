namespace AlmacenesPorAhi.Views;

public partial class InventarioPage : ContentPage
{
    public InventarioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Refresca filtros al volver de detalle (stock puede haber cambiado)
        if (BindingContext is ViewModels.InventarioViewModel vm)
            vm.AplicarFiltros();
    }
}
