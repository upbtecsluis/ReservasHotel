using System;

namespace ReservasHotel.Clases
{
    public class Cliente
    {
        // --- ATRIBUTOS ---
        private int _id;
        private string _nombre;
        private string _documento;
        private string _telefono;
        private string _email;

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

        public string Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        public string Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        // --- CONSTRUCTOR ---
        public Cliente(int id, string nombre, string documento, string telefono, string email)
        {
            _id = id;
            _nombre = nombre;
            _documento = documento;
            _telefono = telefono;
            _email = email;
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {_id}");
            Console.WriteLine($"Nombre: {_nombre}");
            Console.WriteLine($"Documento: {_documento}");
            Console.WriteLine($"Telefono: {_telefono}");
            Console.WriteLine($"Email: {_email}");
        }
    }
}
