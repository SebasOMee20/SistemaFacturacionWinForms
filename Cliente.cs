using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaFacturacionWinForms2
{
    internal class Cliente
    {
        public string Nombre { get; set; }
        public string Cedula {  get; set; }

        public string Telefono { get; set; }

        public Cliente(string nombre, string cedula, string telefono)
        {
            Nombre = nombre;
            Cedula = cedula;
            Telefono = telefono;
        }
    }
}
