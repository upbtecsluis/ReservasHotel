using System;

namespace ReservasHotel.Clases
{
    public class Cobro
    {
        // --- ATRIBUTOS ---
        private int _id;
        private DateTime _fecha;
        private decimal _subtotal;
        private decimal _total;
        private Reserva _reserva;

        // --- PROPIEDADES (Encapsulamiento) ---
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public DateTime Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        public decimal Subtotal
        {
            get { return _subtotal; }
            set { _subtotal = value; }
        }

        public decimal Total
        {
            get { return _total; }
            set { _total = value; }
        }

        public Reserva Reserva
        {
            get { return _reserva; }
            set { _reserva = value; }
        }

        // --- CONSTRUCTOR ---
        public Cobro(int id, DateTime fecha, decimal subtotal, decimal total, Reserva reserva)
        {
            _id = id;
            _fecha = fecha;
            _subtotal = subtotal;
            _total = total;
            _reserva = reserva;
        }

        // --- METODOS ---
        public void MostrarInfo()
        {
            Console.WriteLine($"ID Cobro: {_id}");
            Console.WriteLine($"Fecha: {_fecha:dd/MM/yyyy}");
            Console.WriteLine($"Subtotal: ${_subtotal:F2}");
            Console.WriteLine($"Total: ${_total:F2}");
            Console.WriteLine($"Reserva ID: {_reserva.Id}");
        }
    }
}
