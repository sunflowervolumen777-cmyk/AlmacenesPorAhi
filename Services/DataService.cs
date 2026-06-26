using AlmacenesPorAhi.Models;

namespace AlmacenesPorAhi.Services
{
    public class DataService
    {
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();

        public List<Producto> Productos { get; private set; }
        public List<Devolucion> Devoluciones { get; private set; }
        public List<Usuario> Usuarios { get; private set; }
        public Usuario? UsuarioActual { get; set; }

        private DataService()
        {
            Productos = new List<Producto>
            {
                new Producto { Id=1, Codigo="PA-001", Nombre="Polera Oversize Negra",  Categoria="Ropa casual",  Color="Negro",        Talla="M",  Precio=19990, Stock=42 },
                new Producto { Id=2, Codigo="PA-002", Nombre="Jeans Slim Azul",        Categoria="Pantalones",   Color="Azul índigo",  Talla="32", Precio=34990, Stock=4  },
                new Producto { Id=3, Codigo="PA-003", Nombre="Parka Impermeable Verde",Categoria="Abrigos",      Color="Verde musgo",  Talla="L",  Precio=79990, Stock=0  },
                new Producto { Id=4, Codigo="PA-004", Nombre="Polera Rayas Marino",    Categoria="Ropa casual",  Color="Azul/Blanco",  Talla="S",  Precio=14990, Stock=28 },
                new Producto { Id=5, Codigo="PA-005", Nombre="Shorts Deportivo Gris",  Categoria="Deportivo",    Color="Gris jaspe",   Talla="M",  Precio=12990, Stock=3  },
                new Producto { Id=6, Codigo="PA-006", Nombre="Zapatillas Runner",      Categoria="Calzado",      Color="Blanco/Rojo",  Talla="40", Precio=59990, Stock=18 },
                new Producto { Id=7, Codigo="PA-007", Nombre="Calcetines Pack x3",     Categoria="Accesorios",   Color="Varios",       Talla="U",  Precio=4990,  Stock=0  },
                new Producto { Id=8, Codigo="PA-008", Nombre="Gorro Beanie Lana",      Categoria="Accesorios",   Color="Burdeo",       Talla="U",  Precio=9990,  Stock=14 },
            };

            Devoluciones = new List<Devolucion>
            {
                new Devolucion
                {
                    Id=1, NumeroBoleta="0023450",
                    Producto=Productos[1],
                    MotivoDevolucion="Talla incorrecta",
                    TipoCompensacion=TipoCompensacion.CambioDeProducto,
                    MontoReembolso=34990,
                    Estado=EstadoDevolucion.Pendiente,
                    FechaRegistro=DateTime.Now.AddDays(-1)
                },
                new Devolucion
                {
                    Id=2, NumeroBoleta="0023401",
                    Producto=Productos[0],
                    MotivoDevolucion="Producto defectuoso",
                    TipoCompensacion=TipoCompensacion.ReembolsoMonetario,
                    MontoReembolso=19990,
                    Estado=EstadoDevolucion.Completado,
                    FechaRegistro=DateTime.Now.AddDays(-3)
                },
            };

            Usuarios = new List<Usuario>
            {
                new Usuario { Id=1, NombreCompleto="Administrador",  Email="admin@almacenes.cl",    Password="1234", Rol="Administrador" },
                new Usuario { Id=2, NombreCompleto="Diego Empleado",  Email="empleado@almacenes.cl", Password="1234", Rol="Empleado"      },
            };
        }

        public bool Login(string email, string password)
        {
            var user = Usuarios.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user != null)
            {
                UsuarioActual = user;
                return true;
            }
            return false;
        }

        public void Logout() => UsuarioActual = null;

        public void AgregarDevolucion(Devolucion d)
        {
            d.Id = Devoluciones.Count + 1;
            Devoluciones.Insert(0, d);
            if (d.Producto != null)
                d.Producto.Stock += 1;
        }

        public bool ProcesarDevolucion(int id)
        {
            var d = Devoluciones.FirstOrDefault(x => x.Id == id);
            if (d == null) return false;
            d.Estado = EstadoDevolucion.Procesado;
            return true;
        }
    }
}
