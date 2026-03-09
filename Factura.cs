using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFacturacionWinForms2
{
    internal class Factura
    {
        public Cliente Cliente { get; set; }
        public List<DetalleFactura> Detalles { get; set; } 

        public Factura(Cliente cliente)
        {
            Cliente = cliente;
            Detalles = new List<DetalleFactura>();
        }

        public void AgregarProducto(Producto producto, int cantidad)
        {
            Detalles.Add(new DetalleFactura(producto, cantidad));
        }

        public decimal CalcularTotal()
        {
            return Detalles.Sum(d => d.subtotal);
        }
    }
}
