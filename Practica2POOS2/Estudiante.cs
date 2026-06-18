using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2POOS2
{
    public class Estudiante
    {
        // Atributos
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Carrera { get; set; }
        public double Calificacion { get; set; }

        // Constructor
        public Estudiante(string nombre, int edad, string carrera, double calificacion)
        {
            Nombre = nombre;
            Edad = edad;
            Carrera = carrera;
            Calificacion = calificacion;
        }

        public string ObtenerInfo()
        {
            return $"Nombre: {Nombre} | Edad: {Edad} | Carrera: {Carrera} | Calificación: {Calificacion}";
        }

        public string ObtenerEstatus()
        {
            if (Calificacion >= 60)
                return "Aprobado ✓";
            else
                return "Reprobado ✗";
        }
    }
}