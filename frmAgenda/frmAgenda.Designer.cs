namespace frmAgenda
{
    partial class frmAgenda
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAgenda));
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dgvAgenda = new Guna.UI2.WinForms.Guna2DataGridView();
            btnAgregar = new Guna.UI2.WinForms.Guna2Button();
            btnEliminar = new Guna.UI2.WinForms.Guna2Button();
            btnSalir = new Guna.UI2.WinForms.Guna2Button();
            id = new DataGridViewTextBoxColumn();
            asunto = new DataGridViewTextBoxColumn();
            fecha = new DataGridViewTextBoxColumn();
            observacion = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Consolas", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(274, 6);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(297, 33);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Agenda de Actividades";
            // 
            // dgvAgenda
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvAgenda.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAgenda.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAgenda.ColumnHeadersHeight = 20;
            dgvAgenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvAgenda.Columns.AddRange(new DataGridViewColumn[] { id, asunto, fecha, observacion });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAgenda.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAgenda.GridColor = Color.FromArgb(231, 229, 255);
            dgvAgenda.Location = new Point(12, 46);
            dgvAgenda.Name = "dgvAgenda";
            dgvAgenda.RowHeadersVisible = false;
            dgvAgenda.RowHeadersWidth = 51;
            dgvAgenda.RowTemplate.Height = 25;
            dgvAgenda.Size = new Size(788, 410);
            dgvAgenda.TabIndex = 1;
            dgvAgenda.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvAgenda.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvAgenda.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvAgenda.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvAgenda.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvAgenda.ThemeStyle.BackColor = Color.White;
            dgvAgenda.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgvAgenda.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvAgenda.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvAgenda.ThemeStyle.HeaderStyle.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAgenda.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvAgenda.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvAgenda.ThemeStyle.HeaderStyle.Height = 20;
            dgvAgenda.ThemeStyle.ReadOnly = false;
            dgvAgenda.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvAgenda.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAgenda.ThemeStyle.RowsStyle.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAgenda.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvAgenda.ThemeStyle.RowsStyle.Height = 25;
            dgvAgenda.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvAgenda.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // btnAgregar
            // 
            btnAgregar.CustomizableEdges = customizableEdges1;
            btnAgregar.DisabledState.BorderColor = Color.DarkGray;
            btnAgregar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAgregar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAgregar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAgregar.Font = new Font("Segoe UI", 9F);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(12, 462);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnAgregar.Size = new Size(180, 45);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.CustomizableEdges = customizableEdges3;
            btnEliminar.DisabledState.BorderColor = Color.DarkGray;
            btnEliminar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEliminar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEliminar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEliminar.FillColor = Color.IndianRed;
            btnEliminar.Font = new Font("Segoe UI", 9F);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(326, 462);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnEliminar.Size = new Size(180, 45);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnSalir
            // 
            btnSalir.CustomizableEdges = customizableEdges5;
            btnSalir.DisabledState.BorderColor = Color.DarkGray;
            btnSalir.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSalir.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSalir.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSalir.Font = new Font("Segoe UI", 9F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(620, 462);
            btnSalir.Name = "btnSalir";
            btnSalir.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnSalir.Size = new Size(180, 45);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // 
            // id
            // 
            id.FillWeight = 106.951874F;
            id.HeaderText = "id";
            id.MinimumWidth = 6;
            id.Name = "id";
            // 
            // asunto
            // 
            asunto.FillWeight = 97.68271F;
            asunto.HeaderText = "Asunto";
            asunto.MinimumWidth = 6;
            asunto.Name = "asunto";
            // 
            // fecha
            // 
            fecha.FillWeight = 97.68271F;
            fecha.HeaderText = "Fecha";
            fecha.MinimumWidth = 6;
            fecha.Name = "fecha";
            fecha.ReadOnly = true;
            // 
            // observacion
            // 
            observacion.FillWeight = 97.68271F;
            observacion.HeaderText = "Observación";
            observacion.MinimumWidth = 6;
            observacion.Name = "observacion";
            observacion.ReadOnly = true;
            // 
            // frmAgenda
            // 
            AutoScaleDimensions = new SizeF(10F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 519);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvAgenda);
            Controls.Add(lblTitle);
            Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmAgenda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agenda";
            Load += frmAgenda_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAgenda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAgenda;
        private Guna.UI2.WinForms.Guna2Button btnAgregar;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2Button btnSalir;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn asunto;
        private DataGridViewTextBoxColumn fecha;
        private DataGridViewTextBoxColumn observacion;
    }
}
