namespace Practica2POOS2
{
        public partial class Form1 : Form
        {
            // Lista para guardar todos los estudiantes agregados
            List<Estudiante> listaEstudiantes = new List<Estudiante>();

            public Form1()
            {
                InitializeComponent();
            }

            // Botón Agregar
            private void btnAgregar_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(txtNombre.Text) ||
                    string.IsNullOrEmpty(txtEdad.Text) ||
                    string.IsNullOrEmpty(txtCarrera.Text) ||
                    string.IsNullOrEmpty(txtCalificacion.Text))
                {
                    MessageBox.Show("Llena todos los campos.");
                    return;
                }

                // Creamos el objeto Estudiante
                Estudiante estudiante = new Estudiante(
                    txtNombre.Text,
                    int.Parse(txtEdad.Text),
                    txtCarrera.Text,
                    double.Parse(txtCalificacion.Text)
                );

                // Lo agregamos a la lista
                listaEstudiantes.Add(estudiante);

                // Lo mostramos en el ListBox
                lstEstudiantes.Items.Add(estudiante.ObtenerInfo() + " | " + estudiante.ObtenerEstatus());

                // Limpiamos los campos
                txtNombre.Clear();
                txtEdad.Clear();
                txtCarrera.Clear();
                txtCalificacion.Clear();
                txtNombre.Focus();
            }

            // Botón Limpiar lista
            private void btnLimpiar_Click(object sender, EventArgs e)
            {
                listaEstudiantes.Clear();
                lstEstudiantes.Items.Clear();
            }

            // Botón Mostrar total
            private void btnTotal_Click(object sender, EventArgs e)
            {
                int aprobados = 0;
                int reprobados = 0;

                foreach (Estudiante est in listaEstudiantes)
                {
                    if (est.Calificacion >= 60)
                        aprobados++;
                    else
                        reprobados++;
                }

                MessageBox.Show($"Total estudiantes: {listaEstudiantes.Count}\n" +
                                $"Aprobados: {aprobados}\n" +
                                $"Reprobados: {reprobados}");
            }
        }
    }