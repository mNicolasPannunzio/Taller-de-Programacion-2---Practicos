using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practico4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BFoto_Click(object sender, EventArgs e)
        {

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string rutaOrigen = openFileDialog1.FileName;
                string nombreArchivo = System.IO.Path.GetFileName(rutaOrigen);

                string carpetaDestino = System.IO.Path.Combine(Application.StartupPath, "C:\\Users\\nico8\\OneDrive\\Escritorio\\Lic. Sistemas\\3er año\\Taller de Programacion II\\Practica\\Practico4\\bin\\Debug\\Fotos");

                if (!System.IO.Directory.Exists(carpetaDestino))
                    System.IO.Directory.CreateDirectory(carpetaDestino);

                string rutaFinal = System.IO.Path.Combine(carpetaDestino, nombreArchivo);

                System.IO.File.Copy(rutaOrigen, rutaFinal, true);

                TBFoto.Text = rutaFinal;
                pictureBox1.ImageLocation = rutaFinal;
            }
        }

        private void TBNombre_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TBNombre.Text))
            {
                string textoEnMinuscula = TBNombre.Text.Trim().ToLower();

                TBNombre.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textoEnMinuscula);
            }
        }

        private void TBApellido_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TBApellido.Text))
            {
                string textoEnMinuscula = TBApellido.Text.Trim().ToLower();

                TBApellido.Text = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textoEnMinuscula);
            }
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN: Verificar que no haya casillas en blanco
            if (string.IsNullOrWhiteSpace(TBNombre.Text) ||
                string.IsNullOrWhiteSpace(TBApellido.Text) ||
                string.IsNullOrWhiteSpace(TBSaldo.Text) ||
                string.IsNullOrWhiteSpace(TBFoto.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.",
                                "Campos incompletos",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // 2. CONFIRMACIÓN:
            DialogResult confirmacion = MessageBox.Show( "¿Seguro que desea guardar estos datos?",
                "Confirmar Guardado",MessageBoxButtons.YesNo,MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            // 3. INSERCIÓN:
            double saldo = Convert.ToDouble(TBSaldo.Text);
            string sexo = RBHombre.Checked ? "Hombre" : "Mujer";

            // Agregar fila con los datos (Nombre, Apellido, Fecha, Sexo, Saldo, Imagen, Ruta, Botón Eliminar)
            int indiceFila = dataGridView1.Rows.Add(
                TBApellido.Text,
                TBNombre.Text,
                dateTimePicker1.Value.ToShortDateString(),
                sexo,
                "Eliminar",
                saldo,
                pictureBox1.Image,
                TBFoto.Text
            );

            if (saldo < 50)
            {
                dataGridView1.Rows[indiceFila].DefaultCellStyle.BackColor = Color.Red;
            }

            MessageBox.Show("¡Datos guardados con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Validar que no se haya hecho clic en el encabezado de las columnas
            if (e.RowIndex < 0) return;

            // 2. Verificar que la columna cliqueada sea la de tipo Botón "Eliminar"
            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                // 3. Preguntar al usuario si realmente desea eliminar la fila
                DialogResult confirmacion = MessageBox.Show(
                    "¿Desea realmente eliminar esta fila?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // 4. Si la respuesta es Afirmativa, borrar el registro[cite: 4]
                if (confirmacion == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
            }
        }
    }
}
