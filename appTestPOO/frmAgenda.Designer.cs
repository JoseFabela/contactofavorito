namespace appTestPOO
{
  partial class frmAgenda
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
      this.groupBoxDatos = new System.Windows.Forms.GroupBox();
      this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
      this.txtEmail = new System.Windows.Forms.TextBox();
      this.txtTelefono = new System.Windows.Forms.TextBox();
      this.txtNombre = new System.Windows.Forms.TextBox();
      this.lblFechaNacimiento = new System.Windows.Forms.Label();
      this.lblEmail = new System.Windows.Forms.Label();
      this.lblTelefono = new System.Windows.Forms.Label();
      this.lblNombre = new System.Windows.Forms.Label();
      this.btnAgregar = new System.Windows.Forms.Button();
      this.btnEliminar = new System.Windows.Forms.Button();
      this.btnBuscar = new System.Windows.Forms.Button();
      this.btnMostrarTodos = new System.Windows.Forms.Button();
      this.btnLimpiar = new System.Windows.Forms.Button();
      this.lstContactos = new System.Windows.Forms.ListBox();
      this.lblContactos = new System.Windows.Forms.Label();
      this.txtBuscar = new System.Windows.Forms.TextBox();
      this.lblBuscar = new System.Windows.Forms.Label();
      this.groupBoxDatos.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBoxDatos
      // 
      this.groupBoxDatos.Controls.Add(this.dtpFechaNacimiento);
      this.groupBoxDatos.Controls.Add(this.txtEmail);
      this.groupBoxDatos.Controls.Add(this.txtTelefono);
      this.groupBoxDatos.Controls.Add(this.txtNombre);
      this.groupBoxDatos.Controls.Add(this.lblFechaNacimiento);
      this.groupBoxDatos.Controls.Add(this.lblEmail);
      this.groupBoxDatos.Controls.Add(this.lblTelefono);
      this.groupBoxDatos.Controls.Add(this.lblNombre);
      this.groupBoxDatos.Location = new System.Drawing.Point(12, 12);
      this.groupBoxDatos.Name = "groupBoxDatos";
      this.groupBoxDatos.Size = new System.Drawing.Size(350, 180);
      this.groupBoxDatos.TabIndex = 0;
      this.groupBoxDatos.TabStop = false;
      this.groupBoxDatos.Text = "Datos del Contacto";
      // 
      // dtpFechaNacimiento
      // 
      this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
      this.dtpFechaNacimiento.Location = new System.Drawing.Point(140, 140);
      this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
      this.dtpFechaNacimiento.Size = new System.Drawing.Size(190, 27);
      this.dtpFechaNacimiento.TabIndex = 7;
      // 
      // txtEmail
      // 
      this.txtEmail.Location = new System.Drawing.Point(140, 100);
      this.txtEmail.Name = "txtEmail";
      this.txtEmail.Size = new System.Drawing.Size(190, 27);
      this.txtEmail.TabIndex = 6;
      // 
      // txtTelefono
      // 
      this.txtTelefono.Location = new System.Drawing.Point(140, 65);
      this.txtTelefono.Name = "txtTelefono";
      this.txtTelefono.Size = new System.Drawing.Size(190, 27);
      this.txtTelefono.TabIndex = 5;
      // 
      // txtNombre
      // 
      this.txtNombre.Location = new System.Drawing.Point(140, 30);
      this.txtNombre.Name = "txtNombre";
      this.txtNombre.Size = new System.Drawing.Size(190, 27);
      this.txtNombre.TabIndex = 4;
      // 
      // lblFechaNacimiento
      // 
      this.lblFechaNacimiento.AutoSize = true;
      this.lblFechaNacimiento.Location = new System.Drawing.Point(15, 145);
      this.lblFechaNacimiento.Name = "lblFechaNacimiento";
      this.lblFechaNacimiento.Size = new System.Drawing.Size(119, 20);
      this.lblFechaNacimiento.TabIndex = 3;
      this.lblFechaNacimiento.Text = "Fecha Nacimiento:";
      // 
      // lblEmail
      // 
      this.lblEmail.AutoSize = true;
      this.lblEmail.Location = new System.Drawing.Point(15, 103);
      this.lblEmail.Name = "lblEmail";
      this.lblEmail.Size = new System.Drawing.Size(49, 20);
      this.lblEmail.TabIndex = 2;
      this.lblEmail.Text = "Email:";
      // 
      // lblTelefono
      // 
      this.lblTelefono.AutoSize = true;
      this.lblTelefono.Location = new System.Drawing.Point(15, 68);
      this.lblTelefono.Name = "lblTelefono";
      this.lblTelefono.Size = new System.Drawing.Size(70, 20);
      this.lblTelefono.TabIndex = 1;
      this.lblTelefono.Text = "Teléfono:";
      // 
      // lblNombre
      // 
      this.lblNombre.AutoSize = true;
      this.lblNombre.Location = new System.Drawing.Point(15, 33);
      this.lblNombre.Name = "lblNombre";
      this.lblNombre.Size = new System.Drawing.Size(67, 20);
      this.lblNombre.TabIndex = 0;
      this.lblNombre.Text = "Nombre:";
      // 
      // btnAgregar
      // 
      this.btnAgregar.Location = new System.Drawing.Point(12, 210);
      this.btnAgregar.Name = "btnAgregar";
      this.btnAgregar.Size = new System.Drawing.Size(110, 35);
      this.btnAgregar.TabIndex = 1;
      this.btnAgregar.Text = "Agregar";
      this.btnAgregar.UseVisualStyleBackColor = true;
      this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
      // 
      // btnEliminar
      // 
      this.btnEliminar.Location = new System.Drawing.Point(130, 210);
      this.btnEliminar.Name = "btnEliminar";
      this.btnEliminar.Size = new System.Drawing.Size(110, 35);
      this.btnEliminar.TabIndex = 2;
      this.btnEliminar.Text = "Eliminar";
      this.btnEliminar.UseVisualStyleBackColor = true;
      this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
      // 
      // btnBuscar
      // 
      this.btnBuscar.Location = new System.Drawing.Point(250, 275);
      this.btnBuscar.Name = "btnBuscar";
      this.btnBuscar.Size = new System.Drawing.Size(110, 35);
      this.btnBuscar.TabIndex = 3;
      this.btnBuscar.Text = "Buscar";
      this.btnBuscar.UseVisualStyleBackColor = true;
      this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
      // 
      // btnMostrarTodos
      // 
      this.btnMostrarTodos.Location = new System.Drawing.Point(12, 320);
      this.btnMostrarTodos.Name = "btnMostrarTodos";
      this.btnMostrarTodos.Size = new System.Drawing.Size(150, 35);
      this.btnMostrarTodos.TabIndex = 4;
      this.btnMostrarTodos.Text = "Mostrar Todos";
      this.btnMostrarTodos.UseVisualStyleBackColor = true;
      this.btnMostrarTodos.Click += new System.EventHandler(this.btnMostrarTodos_Click);
      // 
      // btnLimpiar
      // 
      this.btnLimpiar.Location = new System.Drawing.Point(250, 210);
      this.btnLimpiar.Name = "btnLimpiar";
      this.btnLimpiar.Size = new System.Drawing.Size(110, 35);
      this.btnLimpiar.TabIndex = 5;
      this.btnLimpiar.Text = "Limpiar";
      this.btnLimpiar.UseVisualStyleBackColor = true;
      this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
      // 
      // lstContactos
      // 
      this.lstContactos.FormattingEnabled = true;
      this.lstContactos.HorizontalScrollbar = true;
      this.lstContactos.ItemHeight = 20;
      this.lstContactos.Location = new System.Drawing.Point(380, 40);
      this.lstContactos.Name = "lstContactos";
      this.lstContactos.Size = new System.Drawing.Size(550, 404);
      this.lstContactos.TabIndex = 6;
      // 
      // lblContactos
      // 
      this.lblContactos.AutoSize = true;
      this.lblContactos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
      this.lblContactos.Location = new System.Drawing.Point(380, 12);
      this.lblContactos.Name = "lblContactos";
      this.lblContactos.Size = new System.Drawing.Size(172, 23);
      this.lblContactos.TabIndex = 7;
      this.lblContactos.Text = "Lista de Contactos:";
      // 
      // txtBuscar
      // 
      this.txtBuscar.Location = new System.Drawing.Point(80, 279);
      this.txtBuscar.Name = "txtBuscar";
      this.txtBuscar.Size = new System.Drawing.Size(160, 27);
      this.txtBuscar.TabIndex = 8;
      // 
      // lblBuscar
      // 
      this.lblBuscar.AutoSize = true;
      this.lblBuscar.Location = new System.Drawing.Point(12, 282);
      this.lblBuscar.Name = "lblBuscar";
      this.lblBuscar.Size = new System.Drawing.Size(58, 20);
      this.lblBuscar.TabIndex = 9;
      this.lblBuscar.Text = "Buscar:";
      // 
      // frmAgenda
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(950, 470);
      this.Controls.Add(this.lblBuscar);
      this.Controls.Add(this.txtBuscar);
      this.Controls.Add(this.lblContactos);
      this.Controls.Add(this.lstContactos);
      this.Controls.Add(this.btnLimpiar);
      this.Controls.Add(this.btnMostrarTodos);
      this.Controls.Add(this.btnBuscar);
      this.Controls.Add(this.btnEliminar);
      this.Controls.Add(this.btnAgregar);
      this.Controls.Add(this.groupBoxDatos);
      this.Name = "frmAgenda";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Agenda de Contactos";
      this.groupBoxDatos.ResumeLayout(false);
      this.groupBoxDatos.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox groupBoxDatos;
    private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.TextBox txtTelefono;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Label lblFechaNacimiento;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblTelefono;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.Button btnAgregar;
    private System.Windows.Forms.Button btnEliminar;
    private System.Windows.Forms.Button btnBuscar;
    private System.Windows.Forms.Button btnMostrarTodos;
    private System.Windows.Forms.Button btnLimpiar;
    private System.Windows.Forms.ListBox lstContactos;
    private System.Windows.Forms.Label lblContactos;
    private System.Windows.Forms.TextBox txtBuscar;
    private System.Windows.Forms.Label lblBuscar;
  }
}