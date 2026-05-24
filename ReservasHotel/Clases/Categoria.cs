using System;

namespace ReservasHotel.Clases
{
    public class Categoria
    {
        // --- ATRIBUTOS ---
        private int _id;
        private string _nombre;
        private string _descripcion;
        private decimal _costoPorNoche;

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

        public string Descripcion
        {
            get { return _descripcion; }
            set { _descripcion = value; }
        }

        public decimal CostoPorNoche
        {
            get { return _costoPorNoche; }
            set { _costoPorNoche = value; }
        }

        // --- CONSTRUCTOR ---
        public Categoria(int id, string nombre, string descripcion, decimal costoPorNoche)
        {
            _id = id;
            _nombre = nombre;
            _descripcion = descripcion;
            _costoPorNoche = costoPorNoche;
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Nombre: {_nombre}");
            Console.WriteLine($"Descripcion: {_descripcion}");
            Console.WriteLine($"Costo por Noche: ${_costoPorNoche:F2}");
        }
    }
}
