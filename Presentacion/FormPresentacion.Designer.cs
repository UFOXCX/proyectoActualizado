namespace Presentacion
{
    partial class FormPresentacion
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
            tituloFrmPrincipal = new Label();
            btnCategorias = new Button();
            btnVendedores = new Button();
            btnVehiculos = new Button();
            btnClientes = new Button();
            btnVehiculosxSucursales = new Button();
            btnSucursales = new Button();
            btnConsultas = new Button();
            SuspendLayout();
            // 
            // tituloFrmPrincipal
            // 
            tituloFrmPrincipal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            tituloFrmPrincipal.Location = new Point(173, 45);
            tituloFrmPrincipal.Name = "tituloFrmPrincipal";
            tituloFrmPrincipal.Size = new Size(449, 67);
            tituloFrmPrincipal.TabIndex = 0;
            tituloFrmPrincipal.Text = "SISTEMA DE GESTION AUTOMARKET";
            tituloFrmPrincipal.TextAlign = ContentAlignment.TopCenter;
            tituloFrmPrincipal.Click += label1_Click;
            // 
            // btnCategorias
            // 
            btnCategorias.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCategorias.Location = new Point(228, 205);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(143, 52);
            btnCategorias.TabIndex = 1;
            btnCategorias.Text = "Categoria";
            btnCategorias.UseVisualStyleBackColor = true;
            // 
            // btnVendedores
            // 
            btnVendedores.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVendedores.Location = new Point(439, 192);
            btnVendedores.Name = "btnVendedores";
            btnVendedores.Size = new Size(143, 52);
            btnVendedores.TabIndex = 2;
            btnVendedores.Text = "Vendedores";
            btnVendedores.UseVisualStyleBackColor = true;
            // 
            // btnVehiculos
            // 
            btnVehiculos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehiculos.Location = new Point(439, 125);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(143, 52);
            btnVehiculos.TabIndex = 3;
            btnVehiculos.Text = "Vehiculos";
            btnVehiculos.UseVisualStyleBackColor = true;
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClientes.Location = new Point(228, 125);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(143, 52);
            btnClientes.TabIndex = 4;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            // 
            // btnVehiculosxSucursales
            // 
            btnVehiculosxSucursales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVehiculosxSucursales.Location = new Point(439, 278);
            btnVehiculosxSucursales.Name = "btnVehiculosxSucursales";
            btnVehiculosxSucursales.Size = new Size(143, 52);
            btnVehiculosxSucursales.TabIndex = 5;
            btnVehiculosxSucursales.Text = "Vehiculos por Sucursales";
            btnVehiculosxSucursales.UseVisualStyleBackColor = true;
            // 
            // btnSucursales
            // 
            btnSucursales.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSucursales.Location = new Point(228, 278);
            btnSucursales.Name = "btnSucursales";
            btnSucursales.Size = new Size(143, 52);
            btnSucursales.TabIndex = 6;
            btnSucursales.Text = "Sucursales";
            btnSucursales.UseVisualStyleBackColor = true;
            // 
            // btnConsultas
            // 
            btnConsultas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConsultas.Location = new Point(333, 353);
            btnConsultas.Name = "btnConsultas";
            btnConsultas.Size = new Size(143, 52);
            btnConsultas.TabIndex = 7;
            btnConsultas.Text = "Consultas";
            btnConsultas.UseVisualStyleBackColor = true;
            // 
            // FormPresentacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConsultas);
            Controls.Add(btnSucursales);
            Controls.Add(btnVehiculosxSucursales);
            Controls.Add(btnClientes);
            Controls.Add(btnVehiculos);
            Controls.Add(btnVendedores);
            Controls.Add(btnCategorias);
            Controls.Add(tituloFrmPrincipal);
            Name = "FormPresentacion";
            Text = "FormPresentacion";
            ResumeLayout(false);
        }

        #endregion

        private Label tituloFrmPrincipal;
        private Button btnCategorias;
        private Button btnVendedores;
        private Button btnVehiculos;
        private Button btnClientes;
        private Button btnVehiculosxSucursales;
        private Button btnSucursales;
        private Button btnConsultas;
    }
}