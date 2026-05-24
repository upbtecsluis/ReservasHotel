using System;

namespace ReservasHotel.Clases
{
    public class Alojamiento
    {
        // --- ATRIBUTOS ---
        private int _id;
        private string _numero;
        private bool _disponible;
        private Categoria _categoria;

        // --- PROPIEDADES (Encapsulamiento) ---
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public bool Disponible
        {
            get { return _disponible; }
            set { _disponible = value; }
        }

        public Categoria Categoria
        {
            get { return _categoria; }
            set { _categoria = value; }
        }

        // --- CONSTRUCTOR ---
        public Alojamiento(int id, string numero, Categoria categoria)
        {
            _id = id;
            _numero = numero;
            _categoria = categoria;
            _disponible = true;  // Por defecto está disponible
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Numero: {_numero}");
            Console.WriteLine($"Disponible: {(_disponible ? "Si" : "No")}");
            Console.WriteLine($"Categoria: {_categoria.Nombre}");
            Console.WriteLine($"Costo por Noche: ${_categoria.CostoPorNoche:F2}");
        }
    }
}
