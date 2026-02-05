namespace appTestPOO
{
    public partial class Form1 : Form
    {
        private Contacto contacto;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrearContacto_Click(object sender, EventArgs e)
        {
            try
            {
                // Crear la dirección
                Direccion direccion = new Direccion(
                    txtCalle.Text,
                    txtCiudad.Text,
                    txtEstado.Text,
                    txtCodigoPostal.Text
                );

                // Crear el contacto
                contacto = new Contacto(
                    txtNombre.Text,
                    txtTelefono.Text,
                    txtEmail.Text,
                    dtpFechaNacimiento.Value,
                    direccion
                );

                txtResultado.Text = "Contacto creado exitosamente.\r\n";
                txtResultado.Text += $"Edad calculada: {contacto.Age} años";
                MessageBox.Show("Contacto creado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear el contacto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarInfo_Click(object sender, EventArgs e)
        {
            if (contacto == null)
            {
                MessageBox.Show("Primero debe crear un contacto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtResultado.Clear();
            txtResultado.Text = "=== INFORMACIÓN DEL CONTACTO ===\r\n\r\n";
            txtResultado.Text += contacto.ToString() + "\r\n";
            txtResultado.Text += $"Fecha de Nacimiento: {contacto.FechaNacimiento.ToShortDateString()}\r\n";
            txtResultado.Text += $"Edad: {contacto.Age} años\r\n";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFechaNacimiento.Value = DateTime.Today;
            txtCalle.Clear();
            txtCiudad.Clear();
            txtEstado.Clear();
            txtCodigoPostal.Clear();
            txtResultado.Clear();
            lblEdad.Text = "Edad:";
            contacto = null;
        }

        private void dtpFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dtpFechaNacimiento.Value.Year;
            if (dtpFechaNacimiento.Value > today.AddYears(-age)) age--;
            lblEdad.Text = $"Edad: {age} años";
        }
    }
}
