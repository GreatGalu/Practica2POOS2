namespace Practica2POOS2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Controles
            lblNombre = new Label();
            lblEdad = new Label();
            lblCarrera = new Label();
            lblCalificacion = new Label();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            txtCarrera = new TextBox();
            txtCalificacion = new TextBox();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            btnTotal = new Button();
            lstEstudiantes = new ListBox();
            lblLista = new Label();

            // ---- Labels ----
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(10, 15);
            lblNombre.Size = new Size(90, 20);

            lblEdad.Text = "Edad:";
            lblEdad.Location = new Point(10, 50);
            lblEdad.Size = new Size(90, 20);

            lblCarrera.Text = "Carrera:";
            lblCarrera.Location = new Point(10, 85);
            lblCarrera.Size = new Size(90, 20);

            lblCalificacion.Text = "Calificación:";
            lblCalificacion.Location = new Point(10, 120);
            lblCalificacion.Size = new Size(90, 20);

            // ---- TextBoxes ----
            txtNombre.Location = new Point(110, 12);
            txtNombre.Size = new Size(200, 23);

            txtEdad.Location = new Point(110, 47);
            txtEdad.Size = new Size(80, 23);

            txtCarrera.Location = new Point(110, 82);
            txtCarrera.Size = new Size(200, 23);

            txtCalificacion.Location = new Point(110, 117);
            txtCalificacion.Size = new Size(80, 23);

            // ---- Botones ----
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(10, 160);
            btnAgregar.Size = new Size(90, 30);
            btnAgregar.Click += new EventHandler(btnAgregar_Click);

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(115, 160);
            btnLimpiar.Size = new Size(90, 30);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);

            btnTotal.Text = "Ver Resumen";
            btnTotal.Location = new Point(220, 160);
            btnTotal.Size = new Size(100, 30);
            btnTotal.Click += new EventHandler(btnTotal_Click);

            // ---- ListBox ----
            lblLista.Text = "Estudiantes registrados:";
            lblLista.Location = new Point(10, 205);
            lblLista.Size = new Size(180, 20);

            lstEstudiantes.Location = new Point(10, 228);
            lstEstudiantes.Size = new Size(560, 150);
            lstEstudiantes.HorizontalScrollbar = true;

            // ---- Form ----
            this.Text = "Registro de Estudiantes - POO";
            this.Size = new Size(600, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(lblNombre);
            this.Controls.Add(lblEdad);
            this.Controls.Add(lblCarrera);
            this.Controls.Add(lblCalificacion);
            this.Controls.Add(txtNombre);
            this.Controls.Add(txtEdad);
            this.Controls.Add(txtCarrera);
            this.Controls.Add(txtCalificacion);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnLimpiar);
            this.Controls.Add(btnTotal);
            this.Controls.Add(lblLista);
            this.Controls.Add(lstEstudiantes);
        }

        // Declaración de controles
        private Label lblNombre, lblEdad, lblCarrera, lblCalificacion, lblLista;
        private TextBox txtNombre, txtEdad, txtCarrera, txtCalificacion;
        private Button btnAgregar, btnLimpiar, btnTotal;
        private ListBox lstEstudiantes;
    }
}