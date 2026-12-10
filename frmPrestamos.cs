using System;
using System.Windows.Forms;

namespace BibliotecaPrestamos
{
    public partial class frmPrestamos : Form
    {
        // Fecha limite del prestamo actual
        DateTime fechaLimite;
        // Dice si hay un prestamo registrado
        bool prestamoActivo = false;
        // Acumulador de la mora cobrada
        double moraTotal = 0;

        public frmPrestamos()
        {
            InitializeComponent();
        }

        // Revisa si el codigo tiene 4 digitos
        private bool CodigoValido(string codigo)
        {
            if (codigo.Length != 4)
            {
                return false;
            }

            foreach (char c in codigo)
            {
                if (char.IsDigit(c) == false)
                {
                    return false;
                }
            }

            return true;
        }

        // Valida los datos del prestamo con ErrorProvider
        private bool ValidarPrestamo()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (txtEstudiante.Text.Trim() == "")
            {
                errorProvider1.SetError(txtEstudiante, "El estudiante está vacío.");
                valido = false;
            }

            if (CodigoValido(txtCodigo.Text.Trim()) == false)
            {
                errorProvider1.SetError(txtCodigo, "El código no tiene 4 dígitos.");
                valido = false;
            }

            if (txtTitulo.Text.Trim() == "")
            {
                errorProvider1.SetError(txtTitulo, "El título está vacío.");
                valido = false;
            }

            int dias;
            if (int.TryParse(txtDias.Text, out dias) == false || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "No es un entero entre 1 y 15.");
                valido = false;
            }

            if (valido == false)
            {
                MessageBox.Show("Hay campos inválidos. Revise los campos marcados.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return valido;
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (ValidarPrestamo() == false)
            {
                return;
            }

            int dias = int.Parse(txtDias.Text);

            // Fecha limite = fecha del prestamo + dias
            fechaLimite = dtpFecha.Value.Date.AddDays(dias);
            lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");

            prestamoActivo = true;

            // Bloquear los datos del prestamo
            txtEstudiante.Enabled = false;
            txtCodigo.Enabled = false;
            txtTitulo.Enabled = false;
            txtDias.Enabled = false;
            dtpFecha.Enabled = false;
            btnPrestar.Enabled = false;
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (prestamoActivo == false)
            {
                MessageBox.Show("No hay un préstamo registrado.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.Clear();

            // La devolucion no puede ser antes del prestamo
            if (dtpDevolucion.Value.Date < dtpFecha.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion, "Es anterior a la fecha del préstamo.");
                MessageBox.Show("Hay campos inválidos. Revise los campos marcados.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Confirma la devolución?",
                "Devolver", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                return;
            }

            DateTime devuelto = dtpDevolucion.Value.Date;
            int diasRetraso = 0;

            if (devuelto > fechaLimite)
            {
                diasRetraso = (devuelto - fechaLimite).Days;
            }

            // Mora = RD$25 por cada dia de retraso
            double mora = diasRetraso * 25;
            moraTotal = moraTotal + mora;

            lblRetraso.Text = "Retraso: " + diasRetraso + " dias mora RD$" + mora.ToString("F2");

            if (diasRetraso > 0)
            {
                MessageBox.Show("El libro se entrega con retraso.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show("Días de retraso: " + diasRetraso +
                "\nMora a pagar: RD$" + mora.ToString("F2") +
                "\nMora total acumulada: RD$" + moraTotal.ToString("F2"),
                "Devolución", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Desbloquear los campos para el siguiente prestamo
            txtEstudiante.Enabled = true;
            txtCodigo.Enabled = true;
            txtTitulo.Enabled = true;
            txtDias.Enabled = true;
            dtpFecha.Enabled = true;
            btnPrestar.Enabled = true;
            prestamoActivo = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir?",
                "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
