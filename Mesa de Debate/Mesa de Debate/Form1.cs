using DataSerializers;
using DataSerializers.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;
using System.Configuration;

namespace Mesa_de_Debate
{
    public partial class Form1 : Form
    {

        private List<Estudiante> estudiantes = new List<Estudiante>();
        string csvPath = Path.Combine(Application.StartupPath, "Archivos", "estudiantes.csv");
        public Form1()
        {
            InitializeComponent();
            CargarDatos();
        }    
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
            cbDeportes.Checked = false;
            cbMusica.Checked = false;
            cbArte.Checked = false;
        }

        private bool ValidarDatos()
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                string.IsNullOrWhiteSpace(txtNota1.Text) ||
                string.IsNullOrWhiteSpace(txtNota2.Text) ||
                string.IsNullOrWhiteSpace(txtNota3.Text))
            {
                MessageBox.Show("Faltan campos obligatorios.");
                return false;
            }

            // Verifica género
            string genero = rbMasculino.Checked ? "Masculino" : (rbFemenino.Checked ? "Femenino" : "");
            if (string.IsNullOrEmpty(genero))
            {
                MessageBox.Show("Debes seleccionar el género.");
                return false;
            }
            return true;
        }

        private void CargarDatos()
        {
            try
            {
                // Cargar desde CSV
                estudiantes = CsvSerializer.Deserialize(csvPath);

                // Vincular DataGridView
                dgvEstudiantes.AutoGenerateColumns = true; // pon false si ya definiste columnas en el diseñador
                dgvEstudiantes.DataSource = null;
                dgvEstudiantes.DataSource = estudiantes;

                // Vincular ListBox de nombres
                lbxEstudiantes.DataSource = null;
                lbxEstudiantes.DataSource = estudiantes;
                lbxEstudiantes.DisplayMember = "Nombre";

                // Seleccionar el primer registro para que se ejecute SelectionChanged y se actualicen
                if (dgvEstudiantes.Rows.Count > 0)
                {
                    dgvEstudiantes.ClearSelection();
                    dgvEstudiantes.Rows[0].Selected = true;
                    dgvEstudiantes.CurrentCell = dgvEstudiantes.Rows[0].Cells[0];
                    // Llamada explícita por si el evento no se dispara automáticamente
                    dgvEstudiantes_SelectionChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (ValidarDatos() == true)
            {
                Estudiante nuevo = new Estudiante
                {
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Nota1 = double.Parse(txtNota1.Text),
                    Nota2 = double.Parse(txtNota2.Text),
                    Nota3 = double.Parse(txtNota3.Text),
                    Genero = rbMasculino.Checked ? "Masculino" : "Femenino"
                };

                if (cbDeportes.Checked) nuevo.Actividades.Add("Deportes");
                if (cbMusica.Checked) nuevo.Actividades.Add("Música");
                if (cbArte.Checked) nuevo.Actividades.Add("Arte");

                estudiantes.Add(nuevo);
                dgvEstudiantes.AutoGenerateColumns = true;
                dgvEstudiantes.DataSource = null;
                dgvEstudiantes.DataSource = estudiantes;
                lbxEstudiantes.DataSource = null;
                lbxEstudiantes.DataSource = estudiantes;
                lbxEstudiantes.DisplayMember = "Nombre";
                GuardarDatos();
                LimpiarFormulario();
            }           
        }

        private void GuardarDatos()
        {
            try
            {
                CsvSerializer.Serialize(estudiantes, csvPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
        }
        private void ActualizarEstado(Estudiante est)
        {
            // Mostrar promedio con 2 decimales
            lblPromedio.Text = $"Promedio: {est.Promedio:F2}";

            // Mostrar estado
            lblEstado.Text = $"Estado: {est.Estado}";

            // Cambiar imagen en función del promedio
            if (est.Promedio >= 3.0)
                pbEstado.Image = Image.FromFile(@"Imagenes\aprobado.png");   
            else
                pbEstado.Image = Image.FromFile(@"Imagenes\reprobado.png");  
        }

        private void dgvEstudiantes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null && dgvEstudiantes.CurrentRow.DataBoundItem is Estudiante seleccionado)
            {
                // TextBox
                txtNombre.Text = seleccionado.Nombre;
                txtEdad.Text = seleccionado.Edad.ToString();
                txtNota1.Text = seleccionado.Nota1.ToString();
                txtNota2.Text = seleccionado.Nota2.ToString();
                txtNota3.Text = seleccionado.Nota3.ToString();

                // RadioButton
                if (seleccionado.Genero == "Masculino")
                    rbMasculino.Checked = true;
                else if (seleccionado.Genero == "Femenino")
                    rbFemenino.Checked = true;

                // Actividades
                cbDeportes.Checked = seleccionado.Actividades.Contains("Deportes");
                cbMusica.Checked = seleccionado.Actividades.Contains("Música");
                cbArte.Checked = seleccionado.Actividades.Contains("Arte");

                // Estado y PictureBox
                ActualizarEstado(seleccionado);
            }
        }

        private void btnCorreo_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null)
            {
                // Obtener el objeto Estudiante de la fila seleccionada
                Estudiante estudianteSeleccionado = dgvEstudiantes.CurrentRow.DataBoundItem as Estudiante;

                if (estudianteSeleccionado != null)
                {
                    // Abrir el formulario de correo pasando el estudiante
                    Email formCorreo = new Email(estudianteSeleccionado);
                    formCorreo.Show();
                }
            }
            else
            {
                MessageBox.Show("Debes seleccionar un estudiante primero.");
            }
        }
    }
}
