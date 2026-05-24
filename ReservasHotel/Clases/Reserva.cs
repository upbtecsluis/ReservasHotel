using System;
using System.Collections.Generic;

namespace ReservasHotel.Clases
{
    public class Reserva
    {
        // --- ATRIBUTOS ---
        private int _id;
        private DateTime _fechaIngreso;
        private DateTime _fechaSalida;
        private Cliente _cliente;
        private Alojamiento _alojamiento;
        private Empleado _empleado;
        private List<Servicio> _servicios;
        private Cobro? _cobro;

        // --- PROPIEDADES (Encapsulamiento) ---
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public DateTime FechaIngreso
        {
            get { return _fechaIngreso; }
            set { _fechaIngreso = value; }
        }

        public DateTime FechaSalida
        {
            get { return _fechaSalida; }
            set { _fechaSalida = value; }
        }

        public Cliente Cliente
        {
            get { return _cliente; }
            set { _cliente = value; }
        }

        public Alojamiento Alojamiento
        {
            get { return _alojamiento; }
            set { _alojamiento = value; }
        }

        public Empleado Empleado
        {
            get { return _empleado; }
            set { _empleado = value; }
        }

        public List<Servicio> Servicios
        {
            get { return _servicios; }
            set { _servicios = value; }
        }

        public Cobro? Cobro
        {
            get { return _cobro; }
            set { _cobro = value; }
        }

        // --- CONSTRUCTOR ---
        public Reserva(int id, DateTime fechaIngreso, DateTime fechaSalida,
                       Cliente cliente, Alojamiento alojamiento, Empleado empleado)
        {
            _id = id;
            _fechaIngreso = fechaIngreso;
            _fechaSalida = fechaSalida;
            _cliente = cliente;
            _alojamiento = alojamiento;
            _empleado = empleado;
            _servicios = new List<Servicio>();
            _cobro = null;  // Se genera después
        }

        // --- METODOS ---
        public void AgregarServicio(Servicio servicio)
        {
            _servicios.Add(servicio);
            Console.WriteLine($"Servicio '{servicio.Nombre}' agregado a la reserva ID {_id}");
        }

        public void GenerarCobro(int idCobro)
        {
            int noches = (int)(_fechaSalida - _fechaIngreso).TotalDays;
            if (noches <= 0) noches = 1;

            decimal subtotal = noches * _alojamiento.Categoria.CostoPorNoche;

            foreach (Servicio s in _servicios)
            {
                subtotal += s.Costo;
            }

            // Aplicar IVA del 19%
            decimal total = subtotal * 1.19m;

            _cobro = new Cobro(idCobro, DateTime.Now, subtotal, total, this);
            Console.WriteLine($"Cobro generado exitosamente para la reserva ID {_id}");
        }

        public void MostrarInfo()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine($"RESERVA ID: {_id}");
            Console.WriteLine($"Fecha Ingreso: {_fechaIngreso:dd/MM/yyyy}");
            Console.WriteLine($"Fecha Salida: {_fechaSalida:dd/MM/yyyy}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("CLIENTE:");
            _cliente.MostrarInfo();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("ALOJAMIENTO:");
            _alojamiento.MostrarInfo();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("EMPLEADO:");
            _empleado.MostrarInfo();
            Console.WriteLine("----------------------------------------");

            if (_servicios.Count > 0)
            {
                Console.WriteLine("SERVICIOS ADICIONALES:");
                foreach (Servicio s in _servicios)
                {
                    Console.WriteLine($"  - {s.Nombre} (${s.Costo:F2})");
                }
            }
            else
            {
                Console.WriteLine("Servicios Adicionales: Ninguno");
            }

            Console.WriteLine("----------------------------------------");
            if (_cobro != null)
            {
                Console.WriteLine("COBRO:");
                _cobro.MostrarInfo();
            }
            else
            {
                Console.WriteLine("Cobro: Pendiente");
            }
            Console.WriteLine("========================================\n");
        }
    }
}
