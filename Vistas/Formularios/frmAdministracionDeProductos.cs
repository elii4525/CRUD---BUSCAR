using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmAdministracionDeProductos : Form
    {
        public frmAdministracionDeProductos()
        {
            InitializeComponent();
        }
        //Metodo para cargar categoria 
        private void cargarEspecialidad()
        {
            //Para los comboBox
            cbCategoriaP.DataSource = null;
            cbCategoriaP.DataSource = Categoria.cargarCategoria();
            //Ahora voy a usar el displayMember 
            cbCategoriaP.DisplayMember = "nombre";
            cbCategoriaP.ValueMember = "Id";
            //El -1 es para que no aparezca nada al momento de cargar la lista 
            cbCategoriaP.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = Producto.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmAdministracionDeProductos_Load(object sender, EventArgs e)
        {
            MostrarProductos();
            cargarEspecialidad();
        }

        private void MostrarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = Producto.CargarProductos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Producto p = new Producto();
                p.Nombre = txtNombreP.Text;
                p.Cantidad = int.Parse(txtCantidadP.Text);
                p.CategoriaId = Convert.ToInt32(cbCategoriaP.SelectedValue);
                p.InsertarProductos();
                MostrarProductos();
                MessageBox.Show("Excelente datos registrados", "Datos correctos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex, "Error de informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto();
            p.Nombre = txtNombreP.Text;
            p.Cantidad = int.Parse(txtCantidadP.Text);
            p.Id = int.Parse(dgvProductos.CurrentRow.Cells[0].Value.ToString());
            p.CategoriaId = Convert.ToInt32(cbCategoriaP.SelectedValue);

            if (p.ActualizarProductos() == true)
            {
                MostrarProductos();
            }
            else
            {
                MessageBox.Show("Hubo un error", "Error");
            }
        }

        private void dgvProductos_DoubleClick(object sender, EventArgs e)
        {
            txtNombreP.Text = dgvProductos.CurrentRow.Cells[1].Value.ToString();
            txtCantidadP.Text = dgvProductos.CurrentRow.Cells[3].Value.ToString();
            cbCategoriaP.Text = dgvProductos.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            txtNombreP.Clear();
            txtCantidadP.Clear();
            int id = int.Parse(dgvProductos.CurrentRow.Cells[0].Value.ToString());
            cbCategoriaP.SelectedIndex = -1;
            Producto p = new Producto();
            if (p.EliminarProductos(id) == true)
            {
                MessageBox.Show("Registro elimiando satisfactoriamente", "Éxito");
                MostrarProductos();
            }
            else
            {
                MessageBox.Show("Se produjo un error", "Advertencia");
            }
        }
    }
}
