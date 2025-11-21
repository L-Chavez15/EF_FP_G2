using Supermercado_Clases;
using System.Collections.Generic;
namespace EF_FP_G2
{
    public partial class Form1 : Form
    {
        private string ruta = "cliente.txt";
        private string rutaP = "producto.txt";
        public List<Clientes> listaClientes = new List<Clientes>();
        public List<Productos> listaProductos = new List<Productos>();
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            G2_RegistrarClientes();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }
        private void G2_RegistrarClientes()
        {
            try
            {
                Clientes G2_C = new Clientes();
                G2_C.Nombres = txtNombre.Text;
                G2_C.Apellidos = txtApellidos.Text;
                G2_C.DNI = Convert.ToInt32(txtDni.Text);
                G2_C.Celular = Convert.ToInt32(txtTelefono.Text);
                listaClientes.Add(G2_C);
                MessageBox.Show("Cliente Registrado");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR INESPERADO: {ex.Message}", "Error");
                throw;
            }
        }

        private void btnRegistrarProductos_Click(object sender, EventArgs e)
        {
            G2_RegistrarProductos();
            LimpiarCampos();
        }
        private void G2_RegistrarProductos()
        {
            Productos G2_P = new Productos();
            G2_P.Nombre = txtNombreP.Text;
            G2_P.Precio = Convert.ToDouble(txtPrecio.Text);
            G2_P.Stock = Convert.ToInt32(txtStock.Text);
            listaProductos.Add(G2_P);
            MessageBox.Show("Producto Registrado");
        }

        private void tsbListadoCliente_Click(object sender, EventArgs e)
        {
            ListarClientesSecuencial();
            Form2 listaClientesForm = new Form2();
            listaClientesForm.Show();
        }
        public void ListarClientesSecuencial()
        {
            listaClientes.Clear();
            dgvListadeClientes.DataSource = null;
            dgvListadeClientes.DataSource = listaClientes;


        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ListarProductoAleatorio();
            Form3 listaProductosForm = new Form3();
            listaProductosForm.Show();
        }
        public void ListarProductoAleatorio()
        {

        }
    }
}
