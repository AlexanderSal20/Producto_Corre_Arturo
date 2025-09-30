using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Producto_Corre_Arturo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Repositorio<Estudiantes> repo = new Repositorio<Estudiantes>();
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrWhiteSpace(txtId.Text) ||
        string.IsNullOrWhiteSpace(txtNombre.Text) ||
        string.IsNullOrWhiteSpace(txtEdad.Text) ||
        string.IsNullOrWhiteSpace(txtCalificacion.Text))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de guardar.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Estudiantes est = new Estudiantes
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Calificacion = double.Parse(txtCalificacion.Text)
                };

                repo.Agregar(est);
                MessageBox.Show("Estudiante registrado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifica que los campos numéricos (ID, Edad, Calificación) tengan valores válidos.",
                    "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Repositorio lleno", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Mostrar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var est in repo.Listar())
            {
                listBox1.Items.Add(est);
            }
        }

        private void BUSCAR_Click(object sender, EventArgs e)
        {
            int idBuscado = int.Parse(txtId.Text);
            var est = repo.BuscarRecursivo(repo.Listar().ToList(), idBuscado, 0);

            if (est != null)
                MessageBox.Show("Encontrado: " + est.ToString());
            else
                MessageBox.Show("No se encontró el estudiante");
        }

        private void Promedio_Click(object sender, EventArgs e)
        {
            if (repo.Contar() == 0)
            {
                MessageBox.Show("No hay estudiantes registrados");
                return;
            }

            double suma = 0;
            foreach (var est in repo.Listar())
                suma += est.Calificacion;

            double promedio = suma / repo.Contar();
            MessageBox.Show("Promedio de calificaciones: " + promedio.ToString("F2"));
        }
    }
    }
