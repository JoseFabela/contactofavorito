namespace appTestPOO
{
    partial class Form1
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
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.lblEdad = new System.Windows.Forms.Label();
      this.lblFechaNacimiento = new System.Windows.Forms.Label();
      this.lblEmail = new System.Windows.Forms.Label();
      this.lblTelefono = new System.Windows.Forms.Label();
      this.lblNombre = new System.Windows.Forms.Label();
      this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
      this.txtEmail = new System.Windows.Forms.TextBox();
      this.txtTelefono = new System.Windows.Forms.TextBox();
      this.txtNombre = new System.Windows.Forms.TextBox();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.txtCalle = new System.Windows.Forms.TextBox();
      this.txtCiudad = new System.Windows.Forms.TextBox();
      this.txtEstado = new System.Windows.Forms.TextBox();
      this.txtCodigoPostal = new System.Windows.Forms.TextBox();
      this.lblCalle = new System.Windows.Forms.Label();
      this.lblCiudad = new System.Windows.Forms.Label();
      this.lblEstado = new System.Windows.Forms.Label();
      this.lblCodigoPostal = new System.Windows.Forms.Label();
      this.btnCrearContacto = new System.Windows.Forms.Button();
      this.btnMostrarInfo = new System.Windows.Forms.Button();
      this.btnLimpiar = new System.Windows.Forms.Button();
      this.txtResultado = new System.Windows.Forms.TextBox();
      this.lblResultado = new System.Windows.Forms.Label();
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.lblEdad);
      this.groupBox1.Controls.Add(this.lblFechaNacimiento);
      this.groupBox1.Controls.Add(this.lblEmail);
      this.groupBox1.Controls.Add(this.lblTelefono);
      this.groupBox1.Controls.Add(this.lblNombre);
      this.groupBox1.Controls.Add(this.dtpFechaNacimiento);
      this.groupBox1.Controls.Add(this.txtEmail);
      this.groupBox1.Controls.Add(this.txtTelefono);
      this.groupBox1.Controls.Add(this.txtNombre);
      this.groupBox1.Location = new System.Drawing.Point(20, 20);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(400, 220);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Datos del Contacto";
      // 
      // txtNombre
      // 
      this.txtNombre.Location = new System.Drawing.Point(120, 30);
      this.txtNombre.Name = "txtNombre";
      this.txtNombre.Size = new System.Drawing.Size(260, 27);
      this.txtNombre.TabIndex = 0;
      // 
      // txtTelefono
      // 
      this.txtTelefono.Location = new System.Drawing.Point(120, 70);
      this.txtTelefono.Name = "txtTelefono";
      this.txtTelefono.Size = new System.Drawing.Size(260, 27);
      this.txtTelefono.TabIndex = 1;
      // 
      // txtEmail
      // 
      this.txtEmail.Location = new System.Drawing.Point(120, 110);
      this.txtEmail.Name = "txtEmail";
      this.txtEmail.Size = new System.Drawing.Size(260, 27);
      this.txtEmail.TabIndex = 2;
      // 
      // dtpFechaNacimiento
      // 
      this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
      this.dtpFechaNacimiento.Location = new System.Drawing.Point(120, 150);
      this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
      this.dtpFechaNacimiento.Size = new System.Drawing.Size(260, 27);
      this.dtpFechaNacimiento.TabIndex = 3;
      this.dtpFechaNacimiento.ValueChanged += new System.EventHandler(this.dtpFechaNacimiento_ValueChanged);
      // 
      // lblNombre
      // 
      this.lblNombre.AutoSize = true;
      this.lblNombre.Location = new System.Drawing.Point(20, 33);
      this.lblNombre.Name = "lblNombre";
      this.lblNombre.Size = new System.Drawing.Size(67, 20);
      this.lblNombre.TabIndex = 4;
      this.lblNombre.Text = "Nombre:";
      // 
      // lblTelefono
      // 
      this.lblTelefono.AutoSize = true;
      this.lblTelefono.Location = new System.Drawing.Point(20, 73);
      this.lblTelefono.Name = "lblTelefono";
      this.lblTelefono.Size = new System.Drawing.Size(70, 20);
      this.lblTelefono.TabIndex = 5;
      this.lblTelefono.Text = "Teléfono:";
      // 
      // lblEmail
      // 
      this.lblEmail.AutoSize = true;
      this.lblEmail.Location = new System.Drawing.Point(20, 113);
      this.lblEmail.Name = "lblEmail";
      this.lblEmail.Size = new System.Drawing.Size(49, 20);
      this.lblEmail.TabIndex = 6;
      this.lblEmail.Text = "Email:";
      // 
      // lblFechaNacimiento
      // 
      this.lblFechaNacimiento.AutoSize = true;
      this.lblFechaNacimiento.Location = new System.Drawing.Point(20, 155);
      this.lblFechaNacimiento.Name = "lblFechaNacimiento";
      this.lblFechaNacimiento.Size = new System.Drawing.Size(88, 20);
      this.lblFechaNacimiento.TabIndex = 7;
      this.lblFechaNacimiento.Text = "Fecha Nac.:";
      // 
      // lblEdad
      // 
      this.lblEdad.AutoSize = true;
      this.lblEdad.Location = new System.Drawing.Point(120, 185);
      this.lblEdad.Name = "lblEdad";
      this.lblEdad.Size = new System.Drawing.Size(45, 20);
      this.lblEdad.TabIndex = 8;
      this.lblEdad.Text = "Edad:";
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.lblCodigoPostal);
      this.groupBox2.Controls.Add(this.lblEstado);
      this.groupBox2.Controls.Add(this.lblCiudad);
      this.groupBox2.Controls.Add(this.lblCalle);
      this.groupBox2.Controls.Add(this.txtCodigoPostal);
      this.groupBox2.Controls.Add(this.txtEstado);
      this.groupBox2.Controls.Add(this.txtCiudad);
      this.groupBox2.Controls.Add(this.txtCalle);
      this.groupBox2.Location = new System.Drawing.Point(440, 20);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(380, 220);
      this.groupBox2.TabIndex = 1;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "Dirección";
      // 
      // txtCalle
      // 
      this.txtCalle.Location = new System.Drawing.Point(130, 30);
      this.txtCalle.Name = "txtCalle";
      this.txtCalle.Size = new System.Drawing.Size(230, 27);
      this.txtCalle.TabIndex = 0;
      // 
      // txtCiudad
      // 
      this.txtCiudad.Location = new System.Drawing.Point(130, 70);
      this.txtCiudad.Name = "txtCiudad";
      this.txtCiudad.Size = new System.Drawing.Size(230, 27);
      this.txtCiudad.TabIndex = 1;
      // 
      // txtEstado
      // 
      this.txtEstado.Location = new System.Drawing.Point(130, 110);
      this.txtEstado.Name = "txtEstado";
      this.txtEstado.Size = new System.Drawing.Size(230, 27);
      this.txtEstado.TabIndex = 2;
      // 
      // txtCodigoPostal
      // 
      this.txtCodigoPostal.Location = new System.Drawing.Point(130, 150);
      this.txtCodigoPostal.Name = "txtCodigoPostal";
      this.txtCodigoPostal.Size = new System.Drawing.Size(230, 27);
      this.txtCodigoPostal.TabIndex = 3;
      // 
      // lblCalle
      // 
      this.lblCalle.AutoSize = true;
      this.lblCalle.Location = new System.Drawing.Point(20, 33);
      this.lblCalle.Name = "lblCalle";
      this.lblCalle.Size = new System.Drawing.Size(46, 20);
      this.lblCalle.TabIndex = 4;
      this.lblCalle.Text = "Calle:";
      // 
      // lblCiudad
      // 
      this.lblCiudad.AutoSize = true;
      this.lblCiudad.Location = new System.Drawing.Point(20, 73);
      this.lblCiudad.Name = "lblCiudad";
      this.lblCiudad.Size = new System.Drawing.Size(60, 20);
      this.lblCiudad.TabIndex = 5;
      this.lblCiudad.Text = "Ciudad:";
      // 
      // lblEstado
      // 
      this.lblEstado.AutoSize = true;
      this.lblEstado.Location = new System.Drawing.Point(20, 113);
      this.lblEstado.Name = "lblEstado";
      this.lblEstado.Size = new System.Drawing.Size(57, 20);
      this.lblEstado.TabIndex = 6;
      this.lblEstado.Text = "Estado:";
      // 
      // lblCodigoPostal
      // 
      this.lblCodigoPostal.AutoSize = true;
      this.lblCodigoPostal.Location = new System.Drawing.Point(20, 153);
      this.lblCodigoPostal.Name = "lblCodigoPostal";
      this.lblCodigoPostal.Size = new System.Drawing.Size(104, 20);
      this.lblCodigoPostal.TabIndex = 7;
      this.lblCodigoPostal.Text = "Código Postal:";
      // 
      // btnCrearContacto
      // 
      this.btnCrearContacto.Location = new System.Drawing.Point(20, 260);
      this.btnCrearContacto.Name = "btnCrearContacto";
      this.btnCrearContacto.Size = new System.Drawing.Size(150, 40);
      this.btnCrearContacto.TabIndex = 2;
      this.btnCrearContacto.Text = "Crear Contacto";
      this.btnCrearContacto.UseVisualStyleBackColor = true;
      this.btnCrearContacto.Click += new System.EventHandler(this.btnCrearContacto_Click);
      // 
      // btnMostrarInfo
      // 
      this.btnMostrarInfo.Location = new System.Drawing.Point(190, 260);
      this.btnMostrarInfo.Name = "btnMostrarInfo";
      this.btnMostrarInfo.Size = new System.Drawing.Size(150, 40);
      this.btnMostrarInfo.TabIndex = 3;
      this.btnMostrarInfo.Text = "Mostrar Info";
      this.btnMostrarInfo.UseVisualStyleBackColor = true;
      this.btnMostrarInfo.Click += new System.EventHandler(this.btnMostrarInfo_Click);
      // 
      // btnLimpiar
      // 
      this.btnLimpiar.Location = new System.Drawing.Point(360, 260);
      this.btnLimpiar.Name = "btnLimpiar";
      this.btnLimpiar.Size = new System.Drawing.Size(150, 40);
      this.btnLimpiar.TabIndex = 4;
      this.btnLimpiar.Text = "Limpiar";
      this.btnLimpiar.UseVisualStyleBackColor = true;
      this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
      // 
      // txtResultado
      // 
      this.txtResultado.Location = new System.Drawing.Point(20, 340);
      this.txtResultado.Multiline = true;
      this.txtResultado.Name = "txtResultado";
      this.txtResultado.ReadOnly = true;
      this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
      this.txtResultado.Size = new System.Drawing.Size(800, 180);
      this.txtResultado.TabIndex = 5;
      // 
      // lblResultado
      // 
      this.lblResultado.AutoSize = true;
      this.lblResultado.Location = new System.Drawing.Point(20, 315);
      this.lblResultado.Name = "lblResultado";
      this.lblResultado.Size = new System.Drawing.Size(78, 20);
      this.lblResultado.TabIndex = 6;
      this.lblResultado.Text = "Resultado:";
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(842, 549);
      this.Controls.Add(this.lblResultado);
      this.Controls.Add(this.txtResultado);
      this.Controls.Add(this.btnLimpiar);
      this.Controls.Add(this.btnMostrarInfo);
      this.Controls.Add(this.btnCrearContacto);
      this.Controls.Add(this.groupBox2);
      this.Controls.Add(this.groupBox1);
      this.Name = "Form1";
      this.Text = "Prueba de Clase Contacto";
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.TextBox txtTelefono;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.Label lblTelefono;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblFechaNacimiento;
    private System.Windows.Forms.Label lblEdad;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.TextBox txtCalle;
    private System.Windows.Forms.TextBox txtCiudad;
    private System.Windows.Forms.TextBox txtEstado;
    private System.Windows.Forms.TextBox txtCodigoPostal;
    private System.Windows.Forms.Label lblCalle;
    private System.Windows.Forms.Label lblCiudad;
    private System.Windows.Forms.Label lblEstado;
    private System.Windows.Forms.Label lblCodigoPostal;
    private System.Windows.Forms.Button btnCrearContacto;
    private System.Windows.Forms.Button btnMostrarInfo;
    private System.Windows.Forms.Button btnLimpiar;
    private System.Windows.Forms.TextBox txtResultado;
    private System.Windows.Forms.Label lblResultado;
  }
}
