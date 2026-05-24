using System;

namespace ReservasHotel.Clases
{
    public class Empleado
    {
        // --- ATRIBUTOS ---
        private int _id;
        private string _nombre;
        private string _cargo;

        // --- PROPIEDADES (Encapsulamiento) ---
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public string Cargo
        {
            get { return _cargo; }
            set { _cargo = value; }
        }

        // --- CONSTRUCTOR ---
        public Empleado(int id, string nombre, string cargo)
        {
            _id = id;
            _nombre = nombre;
            _cargo = cargo;
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Nombre: {_nombre}");
            Console.WriteLine($"Cargo: {_cargo}");
        }
    }
}
