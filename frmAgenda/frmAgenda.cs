namespace frmAgenda
{
    public partial class frmAgenda : Form
    {
        public frmAgenda()
        {
            InitializeComponent();
            dgvAgenda.Columns[0].Visible = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAgregarActividad frmAgregarActividad = new frmAgregarActividad();
            frmAgregarActividad.ShowDialog();

            // Actualizo los datos a mostrar.
            updateDgv();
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
                Int32 id = Convert.ToInt32(dgvAgenda.CurrentRow.Cells["id"].Value);

                clsConexionDb conexion = new clsConexionDb();
                conexion.Eliminar(id);

                // Actualizo los datos a mostrar.
                updateDgv();
            }
        }

        private void updateDgv()
        {
            dgvAgenda.Rows.Clear();
            clsConexionDb clsConexionDb = new clsConexionDb();
            clsConexionDb.ListarDatos(dgvAgenda);
        }
    }
}
