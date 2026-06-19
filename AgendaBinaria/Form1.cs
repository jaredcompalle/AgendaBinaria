using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AgendaBinaria
{
    public partial class Form1 : Form
    {
        private string archivoAgenda = "agenda.bin";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSeleccionarFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog selector = new OpenFileDialog();
            selector.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp";

            try
            {
                if (selector.ShowDialog() == DialogResult.OK)
                {
                    picFoto.Image = Image.FromFile(selector.FileName);
                }
            }
            catch (OutOfMemoryException)
            {
                MessageBox.Show("El archivo seleccionado no es una imagen válida o está corrupto.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado al cargar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, llena los campos de nombre y teléfono.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (picFoto.Image == null)
                {
                    throw new InvalidOperationException("Es obligatorio seleccionar una foto para el contacto.");
                }

                byte[] imagenBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    picFoto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    imagenBytes = ms.ToArray();
                }

                using (BinaryWriter bw = new BinaryWriter(File.Open(archivoAgenda, FileMode.Append)))
                {
                    bw.Write(txtNombre.Text);        
                    bw.Write(txtTelefono.Text);   
                    bw.Write(imagenBytes.Length);   
                    bw.Write(imagenBytes);      
                }

                MessageBox.Show("¡Contacto guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtTelefono.Clear();
                picFoto.Image = null;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("No tienes permisos para escribir en el directorio actual.", "Error de Permisos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Error de Entrada/Salida al escribir en disco: {ex.Message}", "Error de Disco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            lstContactos.Items.Clear();

            try
            {
                using (BinaryReader br = new BinaryReader(File.Open(archivoAgenda, FileMode.Open)))
                {
                    while (br.BaseStream.Position < br.BaseStream.Length)
                    {
                        string nombre = br.ReadString();
                        string telefono = br.ReadString();

                        int longitudImagen = br.ReadInt32(); 
                        byte[] imagenBytes = br.ReadBytes(longitudImagen); 

                        lstContactos.Items.Add($"{nombre} - Tél: {telefono} (Foto guardada: {longitudImagen} bytes)");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("El archivo de la agenda no existe todavía. Registra un contacto primero.", "Archivo No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (EndOfStreamException)
            {
                MessageBox.Show("El archivo binario terminó de forma abrupta. Los datos podrían estar corruptos.", "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar los datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}