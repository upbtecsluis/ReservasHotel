using System;

namespace ReservasHotel.Clases
{
    public class Servicio
    {
        // --- ATRIBUTOS ---
        private int _id;
        private string _nombre;
        private string _descripcion;
        private decimal _costo;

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

        public decimal Costo
        {
            get { return _costo; }
            set { _costo = value; }
        }

        // --- CONSTRUCTOR ---
        public Servicio(int id, string nombre, string descripcion, decimal costo)
        {
            _id = id;
            _nombre = nombre;
            _descripcion = descripcion;
            _costo = costo;
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Nombre: {_nombre}");
            Console.WriteLine($"Descripcion: {_descripcion}");
            Console.WriteLine($"Costo: ${_costo:F2}");
        }
    }
}
