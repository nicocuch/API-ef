using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public static class Listas  /*<- QUÉ ES STATIC?: Una clase u objeto estático no se puede instanciar en varias partes del código, solamente se instancia una vez y luego es llamado directamente sin necesidad de instanciarlo. Esto permite conservar los valores y no pisarlos al hacer el new.*/
    {
        private static List<Alumno> listAlumnos;
        private static List<Profesor> listProfesores;
        static Listas()
        {
            listAlumnos = new List<Alumno>();
            listProfesores = new List<Profesor>();
        }
        public static List<Alumno> ListAlumnos { get => listAlumnos; set => listAlumnos = value; }
        public static List<Profesor> ListProfesores { get => listProfesores; set => listProfesores = value; }
    }
}
