using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFacturacionWinForms2
{
    // Esta clase representa el detalle de un producto dentro de una factura.
    // Contiene el producto, la cantidad comprada y el cálculo del subotal.
    internal class DetalleFactura
    {
        // Objeto Producto asociado a este detalle de factura
        public Producto Producto { get; set; }

        // Cantidad de unidades del producto
        public int Cantidad { get; set; }

        // Propiedad que calcula automáticamente el subtotal
        // Subtotal = Precio del producto * Cantidad
        public decimal subtotal
        {
            get 
            { 
                return Producto.Precio* Cantidad; 
            }
        }

        // Constructor que inicializa el detalle con un producto y su cantidad
        public DetalleFactura(Producto producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }
    }
}
