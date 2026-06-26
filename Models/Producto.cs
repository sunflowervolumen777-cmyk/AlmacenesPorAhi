namespace AlmacenesPorAhi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Talla { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public string EstadoStock =>
            Stock == 0 ? "Agotado" :
            Stock < 5  ? "Stock bajo" : "Disponible";

        public Color ColorEstado =>
            Stock == 0 ? Colors.Red :
            Stock < 5  ? Colors.Orange : Colors.Green;
    }
}
