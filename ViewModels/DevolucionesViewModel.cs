using System.Collections.ObjectModel;
using AlmacenesPorAhi.Models;
using AlmacenesPorAhi.Services;

namespace AlmacenesPorAhi.ViewModels
{
    public class DevolucionesViewModel : BaseViewModel
    {
        // ── Propiedades del formulario ──
        private string _numeroBoleta = string.Empty;
        private Producto? _productoSeleccionado;
        private string _motivoSeleccionado = string.Empty;
        private TipoCompensacion _compensacion = TipoCompensacion.ReembolsoMonetario;
        private decimal _monto;
        private string _mensajeFormulario = string.Empty;

        public string NumeroBoleta
        {
            get => _numeroBoleta;
            set => SetProperty(ref _numeroBoleta, value);
        }

        public Producto? ProductoSeleccionado
        {
            get => _productoSeleccionado;
            set
            {
                SetProperty(ref _productoSeleccionado, value);
                if (value != null) Monto = value.Precio;
            }
        }

        public string MotivoSeleccionado
        {
            get => _motivoSeleccionado;
            set => SetProperty(ref _motivoSeleccionado, value);
        }

        public TipoCompensacion Compensacion
        {
            get => _compensacion;
            set => SetProperty(ref _compensacion, value);
        }

        public decimal Monto
        {
            get => _monto;
            set => SetProperty(ref _monto, value);
        }

        public string MensajeFormulario
        {
            get => _mensajeFormulario;
            set => SetProperty(ref _mensajeFormulario, value);
        }

        // ── Colecciones ──
        public ObservableCollection<Devolucion> Devoluciones { get; } = new();
        public List<Producto> Productos => DataService.Instance.Productos;

        public List<string> Motivos { get; } = new()
        {
            "Talla incorrecta",
            "Producto defectuoso",
            "No era lo esperado",
            "Llegó dañado",
            "Cambio de opinión"
        };

        public List<string> Compensaciones { get; } = new()
        {
            "Reembolso monetario",
            "Crédito en tienda",
            "Cambio de producto"
        };

        // ── Comandos ──
        public RelayCommand RegistrarCommand { get; }
        public RelayCommand<Devolucion> ProcesarCommand { get; }

        public DevolucionesViewModel()
        {
            RegistrarCommand = new RelayCommand(_ => RegistrarDevolucion());
            ProcesarCommand  = new RelayCommand<Devolucion>(d =>
            {
                if (d != null && DataService.Instance.ProcesarDevolucion(d.Id))
                    CargarDevoluciones();
            });
            CargarDevoluciones();
        }

        public void CargarDevoluciones()
        {
            Devoluciones.Clear();
            foreach (var d in DataService.Instance.Devoluciones)
                Devoluciones.Add(d);
        }

        private void RegistrarDevolucion()
        {
            if (string.IsNullOrWhiteSpace(NumeroBoleta) ||
                ProductoSeleccionado == null ||
                string.IsNullOrWhiteSpace(MotivoSeleccionado))
            {
                MensajeFormulario = "Completa todos los campos obligatorios.";
                return;
            }

            var nueva = new Devolucion
            {
                NumeroBoleta     = NumeroBoleta,
                Producto         = ProductoSeleccionado,
                MotivoDevolucion = MotivoSeleccionado,
                TipoCompensacion = Compensacion,
                MontoReembolso   = Monto,
                Estado           = EstadoDevolucion.Pendiente,
                FechaRegistro    = DateTime.Now
            };

            DataService.Instance.AgregarDevolucion(nueva);
            CargarDevoluciones();

            // Limpiar formulario
            NumeroBoleta        = string.Empty;
            ProductoSeleccionado = null;
            MotivoSeleccionado  = string.Empty;
            Monto               = 0;
            MensajeFormulario   = "Devolución registrada correctamente.";
        }
    }
}
