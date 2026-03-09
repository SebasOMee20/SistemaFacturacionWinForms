using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFacturacionWinForms2
{
    internal class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio {  get; set; }

        public Producto(string nombre, decimal precio) //Constructor
        {
            Nombre = nombre;
            Precio = precio;
        }
    }
}
