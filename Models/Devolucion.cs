namespace AlmacenesPorAhi.Models
{
    public enum EstadoDevolucion
    {
        Pendiente,
        Procesado,
        Completado
    }

    public enum TipoCompensacion
    {
        ReembolsoMonetario,
        CreditoEnTienda,
        CambioDeProducto
    }

    public class Devolucion
    {
        public int Id { get; set; }
        public string NumeroBoleta { get; set; } = string.Empty;
        public Producto? Producto { get; set; }
        public string MotivoDevolucion { get; set; } = string.Empty;
        public TipoCompensacion TipoCompensacion { get; set; }
        public decimal MontoReembolso { get; set; }
        public EstadoDevolucion Estado { get; set; } = EstadoDevolucion.Pendiente;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public string EstadoTexto => Estado switch
        {
            EstadoDevolucion.Pendiente   => "Pendiente",
            EstadoDevolucion.Procesado   => "Procesado",
            EstadoDevolucion.Completado  => "Completado",
            _ => "Desconocido"
        };

        public string CompensacionTexto => TipoCompensacion switch
        {
            TipoCompensacion.ReembolsoMonetario => "Reembolso monetario",
            TipoCompensacion.CreditoEnTienda    => "Crédito en tienda",
            TipoCompensacion.CambioDeProducto   => "Cambio de producto",
            _ => "Otro"
        };
    }
}
