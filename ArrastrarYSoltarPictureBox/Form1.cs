using System.Drawing;
using System.Windows.Forms;

namespace ArrastrarYSoltarPictureBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Habilitar la funcionalidad de arrastrar y soltar en el PictureBox y el Label
            pictureBox1.AllowDrop = true;
            label1.AllowDrop = true;

            // Ajustar la imagen al tamaño del PictureBox
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            // Verificar si los datos arrastrados son archivos
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Permitir la operación de arrastrar y soltar
                e.Effect = DragDropEffects.All;
            }
            else
            {
                // No permitir la operación de arrastrar y soltar
                e.Effect = DragDropEffects.None;
            }
        }

        private void pictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            // Verificar si los datos arrastrados son archivos
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                Image img;
                // Cargar la imagen desde el archivo arrastrado
                try
                {
                    img = Image.FromFile(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
                } catch
                {
                    MessageBox.Show("El archivo arrastrado no es una imagen válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Asignar la imagen al PictureBox
                pictureBox1.Image = img;
                // Ocultar el Label
                label1.Visible = false;
            }
        }

        private void label1_DragEnter(object sender, DragEventArgs e)
        {
            // Verificar si los datos arrastrados son archivos
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Permitir la operación de arrastrar y soltar
                e.Effect = DragDropEffects.All;
            }
            else
            {
                // No permitir la operación de arrastrar y soltar
                e.Effect = DragDropEffects.None;
            }
        }

        private void label1_DragDrop(object sender, DragEventArgs e)
        {
            // Verificar si los datos arrastrados son archivos
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Cargar la imagen desde el archivo arrastrado
                Image img = Image.FromFile(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
                // Asignar la imagen al PictureBox
                pictureBox1.Image = img;
                // Ocultar el Label
                label1.Visible = false;
            }
        }
    }
}