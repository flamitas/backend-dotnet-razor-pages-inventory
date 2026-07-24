namespace InventarioWebApp.Models
{
    /// <summary>
    /// Representa un producto en el inventario.
    /// </summary>
    public class Producto
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Valor del producto.
        /// </summary>
        public double? Valor { get; set; }
    }
}
