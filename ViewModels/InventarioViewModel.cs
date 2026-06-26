using System.Collections.ObjectModel;
using AlmacenesPorAhi.Models;
using AlmacenesPorAhi.Services;

namespace AlmacenesPorAhi.ViewModels
{
    public class InventarioViewModel : BaseViewModel
    {
        private string _busqueda = string.Empty;
        private string _filtroActivo = "Todos";

        public ObservableCollection<Producto> ProductosFiltrados { get; } = new();

        public string Busqueda
        {
            get => _busqueda;
            set
            {
                SetProperty(ref _busqueda, value);
                AplicarFiltros();
            }
        }

        public string FiltroActivo
        {
            get => _filtroActivo;
            set
            {
                SetProperty(ref _filtroActivo, value);
                AplicarFiltros();
            }
        }

        public RelayCommand FiltrarCommand { get; }
        public RelayCommand<Producto> VerDetalleCommand { get; }

        public InventarioViewModel()
        {
            FiltrarCommand = new RelayCommand(p => FiltroActivo = p?.ToString() ?? "Todos");
            VerDetalleCommand = new RelayCommand<Producto>(async p =>
            {
                if (p != null)
                    await Shell.Current.DisplayAlert("Producto", $"{p.Nombre}\nStock: {p.Stock}\nPrecio: ${p.Precio:N0}", "Cerrar");
            });
            AplicarFiltros();
        }

        public void AplicarFiltros()
        {
            var todos = DataService.Instance.Productos;
            var q = Busqueda.ToLower();

            var resultado = todos.Where(p =>
            {
                bool matchQ = string.IsNullOrEmpty(q) ||
                              p.Nombre.ToLower().Contains(q) ||
                              p.Codigo.ToLower().Contains(q);

                bool matchF = FiltroActivo switch
                {
                    "Disponible"  => p.Stock >= 5,
                    "Stock bajo"  => p.Stock > 0 && p.Stock < 5,
                    "Agotado"     => p.Stock == 0,
                    _             => true
                };

                return matchQ && matchF;
            });

            ProductosFiltrados.Clear();
            foreach (var p in resultado)
                ProductosFiltrados.Add(p);
        }
    }

    public class RelayCommand<T> : RelayCommand
    {
        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
            : base(o => execute(o is T t ? t : default), o => canExecute?.Invoke(o is T t ? t : default) ?? true)
        { }
    }
}
