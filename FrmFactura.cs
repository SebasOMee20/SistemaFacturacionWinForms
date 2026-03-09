using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaFacturacionWinForms2
{
    public partial class FrmFactura : Form

    {   // Objeto que almacenara la factura actual
        // Contiene los datos del cliente y los productos agregados
        Factura facturaActual;

        // Constructor del formulario
        public FrmFactura()
        {
            InitializeComponent(); // Inicializa todos los controles del formulario
        }

        // Este evento que se ejeceuta cuando el formulario se carga
        // Aquí configuramos la tabla donde se mostrarán los productos
        private void FrmFactura_Load(object sender, EventArgs e)
        {
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ReadOnly = true;
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.Columns.Add("Producto", "Producto");
            dgvDetalles.Columns.Add("Precio", "Precio");
            dgvDetalles.Columns.Add("Cantidad", "Cantidad");
            dgvDetalles.Columns.Add("Subtotal", "Subtotal");

        }

        // Evento de dibujo del panel
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        /*

        Logica No permite campos vacíos.
        No se rompe si escriben letras.
        Muestra mensajes claros al usuario.
        /*/
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar que los datos del cliente estén completos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese los datos del cliente.");
                return;
            }
            // Validar que los datos del producto estén completos
            if (string.IsNullOrWhiteSpace(txtProducto.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Ingrese los datos del producto.");
                return;
            }

            decimal precio;
            int cantidad;
            // Validar que el precio sea un número válido
            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser un número válido.");
                return;
            }

            // Validar que la cantidad sea un número entero válido
            if (!int.TryParse(txtCantidad.Text, out cantidad))
            {
                MessageBox.Show("La cantidad debe ser un número entero.");
                return;
            }

            // Si aún no existe una factura, se crea con los datos del cliente
            if (facturaActual == null)
            {
                Cliente cliente = new Cliente(
                    txtNombre.Text,
                    txtCedula.Text,
                    txtTelefono.Text
                );

                facturaActual = new Factura(cliente);
            }

            // Aqui creo objeto producto con nombre y precio
            Producto producto = new Producto(txtProducto.Text, precio);

            // Agregar producto a la factura
            facturaActual.AgregarProducto(producto, cantidad);

            // Calcular subtotal del producto
            decimal subtotal = precio * cantidad;

            // Mostrar el producto en la tabla
            dgvDetalles.Rows.Add(txtProducto.Text, precio, cantidad, subtotal);
            
            // Limpiar campos para ingresar otro producto
            txtProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (facturaActual ==null)
            {
                MessageBox.Show("No hay productos en la factura. ");
            }
            decimal total = facturaActual.CalcularTotal();
            lblTotal.Text = total.ToString("C2");
        }

        private void button1_Click (object sender, EventArgs e)
        {
            facturaActual=null;

            dgvDetalles.Rows.Clear();

            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();

            lblTotal.Text="0";
        }
    }
}
