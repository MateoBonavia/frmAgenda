using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmAgenda
{
    public partial class frmAgregarActividad : Form
    {
        public frmAgregarActividad()
        {
            InitializeComponent();
        }

        private void btnCancelarAgregar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptarAgregar_Click(object sender, EventArgs e)
        {
            bool verificado = verificar();

            if (!verificado) return;

            //MessageBox.Show($"ACTIVIDAD ===> {txtActividadAgregar.Text} - FECHA ===> {dtpFechaAgregar.Text}");

            clsConexionDb clsConexionDb = new clsConexionDb();

            clsConexionDb.DbConnection();

            clsConexionDb.DbConnection();

            bool exito = clsConexionDb.Agregar(txtActividadAgregar.Text, dtpFechaAgregar.Value, txtObsAgregar.Text);

            if (exito)
            {
                MessageBox.Show("Actividad agregada correctamente");
                txtActividadAgregar.Text = "";
                txtObsAgregar.Text = "";
                dtpFechaAgregar.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("Error al agregar la actividad");
            }
        }

        // Verificar si los capos de actividad y fecha estan completos.
        private bool verificar()
        {
            if (txtActividadAgregar.Text == "")
            {
                MessageBox.Show("Complete el apartado de actividad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void frmAgregarActividad_Load(object sender, EventArgs e)
        {
            dtpFechaAgregar.MinDate = DateTime.Now;
            //int fecha = "hoy";
        }
    }
}
