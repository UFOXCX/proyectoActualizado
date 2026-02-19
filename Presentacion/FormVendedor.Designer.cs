namespace Presentacion
{
    partial class FormVendedor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblid = new Label();
            lblName = new Label();
            lblIdentificacion = new Label();
            lblFechaNacimiento = new Label();
            lblFechaIngreso = new Label();
            txtId = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            lblTelefono = new Label();
            lblTitulo = new Label();
            dtpFechaIngreso = new DateTimePicker();
            txtTelefono = new TextBox();
            SuspendLayout();
            // 
            // lblid
            // 
            lblid.AutoSize = true;
            lblid.Location = new Point(527, 92);
            lblid.Name = "lblid";
            lblid.Size = new Size(17, 15);
            lblid.TabIndex = 0;
            lblid.Text = "Id";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(493, 177);
            lblName.Name = "lblName";
            lblName.Size = new Size(51, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Nombre";
            // 
            // lblIdentificacion
            // 
            lblIdentificacion.AutoSize = true;
            lblIdentificacion.Location = new Point(465, 127);
            lblIdentificacion.Name = "lblIdentificacion";
            lblIdentificacion.Size = new Size(79, 15);
            lblIdentificacion.TabIndex = 2;
            lblIdentificacion.Text = "Identificacion";
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(416, 227);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(119, 15);
            lblFechaNacimiento.TabIndex = 3;
            lblFechaNacimiento.Text = "Fecha de Nacimiento";
            lblFechaNacimiento.Click += label4_Click;
            // 
            // lblFechaIngreso
            // 
            lblFechaIngreso.AutoSize = true;
            lblFechaIngreso.Location = new Point(439, 276);
            lblFechaIngreso.Name = "lblFechaIngreso";
            lblFechaIngreso.Size = new Size(96, 15);
            lblFechaIngreso.TabIndex = 4;
            lblFechaIngreso.Text = "Fecha de Ingreso";
            // 
            // txtId
            // 
            txtId.Location = new Point(550, 84);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(550, 119);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(550, 169);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 7;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(550, 221);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(200, 23);
            dtpFechaNacimiento.TabIndex = 8;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(482, 318);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(53, 15);
            lblTelefono.TabIndex = 9;
            lblTelefono.Text = "Telefono";
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 15F);
            lblTitulo.Location = new Point(444, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(300, 50);
            lblTitulo.TabIndex = 10;
            lblTitulo.Text = "Registrar Vendedor";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpFechaIngreso
            // 
            dtpFechaIngreso.Location = new Point(550, 270);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(200, 23);
            dtpFechaIngreso.TabIndex = 11;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(550, 310);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 12;
            // 
            // FormVendedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1290, 642);
            Controls.Add(txtTelefono);
            Controls.Add(dtpFechaIngreso);
            Controls.Add(lblTitulo);
            Controls.Add(lblTelefono);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(txtId);
            Controls.Add(lblFechaIngreso);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(lblIdentificacion);
            Controls.Add(lblName);
            Controls.Add(lblid);
            Name = "FormVendedor";
            Text = "FormVendedor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblid;
        private Label lblName;
        private Label lblIdentificacion;
        private Label lblFechaNacimiento;
        private Label lblFechaIngreso;
        private TextBox txtId;
        private TextBox textBox2;
        private TextBox textBox3;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblTelefono;
        private Label lblTitulo;
        private DateTimePicker dtpFechaIngreso;
        private TextBox txtTelefono;
    }
}