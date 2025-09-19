namespace frmAgenda
{
    public partial class frmAgenda : Form
    {
        public frmAgenda()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAgregarActividad frmAgregarActividad = new frmAgregarActividad();
            frmAgregarActividad.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAgenda_Load(object sender, EventArgs e)
        {
            clsConexionDb clsConexionDb = new clsConexionDb();

            clsConexionDb.DbConnection();

            clsConexionDb.ListarDatos(dgvAgenda);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvAgenda.CurrentRow != null) { 
                // TODO: Eliminar.
            }
        }
    }
}
