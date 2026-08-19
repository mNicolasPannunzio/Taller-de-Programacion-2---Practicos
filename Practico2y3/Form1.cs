using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practico2y3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void TDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Valida que solo se ingresen números o la tecla de borrar (Control)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Cancela la pulsación si no es un número
            }
        }

        private void TApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Valida que solo se ingresen letras, espacios o borrar
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Valida que solo se ingresen letras, espacios o borrar
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void BGuardar_Click(object sender, EventArgs e)
        {
            // Verificar si algún campo está vacío
            if (TDni.Text == "" || TApellido.Text == "" || TNombre.Text == "")
            {
                MessageBox.Show("Debe Completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                LModificar.Text = TNombre.Text + " " + TApellido.Text;

                // En C#, MsgBoxResult es DialogResult.
                DialogResult ask;

                ask = MessageBox.Show($"¿Seguro que desea insertar un nuevo Cliente?", "Confirmar Insercion", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (ask == DialogResult.Yes)
                {
                    MessageBox.Show($"El Cliente: {TNombre.Text} {TApellido.Text} se insertó correctamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            // Guardamos el nombre completo en una variable temporal
            string nombreCompleto = TNombre.Text + " " + TApellido.Text;

            DialogResult ask = MessageBox.Show($"Está apunto de eliminar el Cliente: {nombreCompleto}", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (ask == DialogResult.Yes)
            {
                TDni.Clear();
                TApellido.Clear();
                TNombre.Clear();
                TTelefono.Clear();
                CBNaranja.Checked = false;
                CBVisa.Checked = false;
                CBMastercard.Checked = false;
                LModificar.Text = "Modificar";

                MessageBox.Show($"El Cliente: {nombreCompleto} se eliminó correctamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RBVaron_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.icon_men_94;
        }

        private void RBMujer_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = Properties.Resources.icon_woman_94;
        }

        private void BSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
