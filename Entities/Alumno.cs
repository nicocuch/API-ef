using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Alumno
    {
        private int id;
        private string name;
        private string surname;
        private int dni;
        private int comision;

        public Alumno()
        {

        }

        public Alumno(int id, string name, string surname, int dni, int comision)
        {
            this.id = id;
            this.name = name;
            this.surname = surname;
            this.dni = dni;
            this.comision = comision;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Surname { get => surname; set => surname = value; }
        public int Dni { get => dni; set => dni = value; }
        public int Comision { get => comision; set => comision = value; }
    }
}
