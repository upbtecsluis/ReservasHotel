using System;
using System.Collections.Generic;
using ReservasHotel.Clases;

class Program
{
    // --- LISTAS PARA ALMACENAR LOS DATOS EN MEMORIA ---
    static List<Categoria> categorias = new List<Categoria>();
    static List<Alojamiento> alojamientos = new List<Alojamiento>();
    static List<Cliente> clientes = new List<Cliente>();
    static List<Empleado> empleados = new List<Empleado>();
    static List<Servicio> servicios = new List<Servicio>();
    static List<Reserva> reservas = new List<Reserva>();

    // --- CONTADORES PARA IDs AUTOMATICOS ---
    static int nextIdCategoria = 1;
    static int nextIdAlojamiento = 1;
    static int nextIdCliente = 1;
    static int nextIdEmpleado = 1;
    static int nextIdServicio = 1;
    static int nextIdReserva = 1;
    static int nextIdCobro = 1;

    static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("    SISTEMA DE RESERVAS DE HOTEL");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Registrar Categoria");
            Console.WriteLine("2. Registrar Alojamiento");
            Console.WriteLine("3. Registrar Cliente");
            Console.WriteLine("4. Registrar Empleado");
            Console.WriteLine("5. Registrar Servicio");
            Console.WriteLine("6. Crear Reserva");
            Console.WriteLine("7. Agregar Servicio a Reserva");
            Console.WriteLine("8. Generar Cobro de Reserva");
            Console.WriteLine("9. Mostrar Informacion");
            Console.WriteLine("0. Salir");
            Console.WriteLine("========================================");
            Console.Write("Seleccione una opcion: ");

            string? entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out opcion))
            {
                opcion = -1;
            }

            Console.Clear();

            switch (opcion)
            {
                case 1: RegistrarCategoria(); break;
                case 2: RegistrarAlojamiento(); break;
                case 3: RegistrarCliente(); break;
                case 4: RegistrarEmpleado(); break;
                case 5: RegistrarServicio(); break;
                case 6: CrearReserva(); break;
                case 7: AgregarServicioReserva(); break;
                case 8: GenerarCobroReserva(); break;
                case 9: MostrarInformacion(); break;
                case 0: Console.WriteLine("Saliendo del sistema..."); break;
                default: Console.WriteLine("Opcion no valida. Intente de nuevo."); break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }

    // ============================================================
    // 1. REGISTRAR CATEGORIA
    // ============================================================
    static void RegistrarCategoria()
    {
        Console.WriteLine("--- REGISTRO DE CATEGORIA ---\n");

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Descripcion: ");
        string descripcion = Console.ReadLine()!;

        Console.Write("Costo por Noche: $");
        decimal costo = decimal.Parse(Console.ReadLine()!);

        Categoria nueva = new Categoria(nextIdCategoria, nombre, descripcion, costo);
        categorias.Add(nueva);

        Console.WriteLine($"\nCategoria registrada con ID {nextIdCategoria}");
        nextIdCategoria++;
    }

    // ============================================================
    // 2. REGISTRAR ALOJAMIENTO
    // ============================================================
    static void RegistrarAlojamiento()
    {
        if (categorias.Count == 0)
        {
            Console.WriteLine("ERROR: Debe registrar al menos una categoria primero.");
            return;
        }

        Console.WriteLine("--- REGISTRO DE ALOJAMIENTO ---\n");

        Console.Write("Numero de Alojamiento: ");
        string numero = Console.ReadLine()!;

        Console.WriteLine("\nCategorias disponibles:");
        foreach (Categoria c in categorias)
        {
            Console.WriteLine($"  {c.Id}. {c.Nombre} - ${c.CostoPorNoche:F2}/noche");
        }
        Console.Write("Seleccione ID de Categoria: ");
        int idCat = int.Parse(Console.ReadLine()!);

        Categoria? categoria = categorias.Find(c => c.Id == idCat);
        if (categoria == null)
        {
            Console.WriteLine("ERROR: Categoria no encontrada.");
            return;
        }

        Alojamiento nuevo = new Alojamiento(nextIdAlojamiento, numero, categoria);
        alojamientos.Add(nuevo);

        Console.WriteLine($"\nAlojamiento registrado con ID {nextIdAlojamiento}");
        nextIdAlojamiento++;
    }

    // ============================================================
    // 3. REGISTRAR CLIENTE
    // ============================================================
    static void RegistrarCliente()
    {
        Console.WriteLine("--- REGISTRO DE CLIENTE ---\n");

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Documento: ");
        string documento = Console.ReadLine()!;

        Console.Write("Telefono: ");
        string telefono = Console.ReadLine()!;

        Console.Write("Email: ");
        string email = Console.ReadLine()!;

        Cliente nuevo = new Cliente(nextIdCliente, nombre, documento, telefono, email);
        clientes.Add(nuevo);

        Console.WriteLine($"\nCliente registrado con ID {nextIdCliente}");
        nextIdCliente++;
    }

    // ============================================================
    // 4. REGISTRAR EMPLEADO
    // ============================================================
    static void RegistrarEmpleado()
    {
        Console.WriteLine("--- REGISTRO DE EMPLEADO ---\n");

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Cargo: ");
        string cargo = Console.ReadLine()!;

        Empleado nuevo = new Empleado(nextIdEmpleado, nombre, cargo);
        empleados.Add(nuevo);

        Console.WriteLine($"\nEmpleado registrado con ID {nextIdEmpleado}");
        nextIdEmpleado++;
    }

    // ============================================================
    // 5. REGISTRAR SERVICIO
    // ============================================================
    static void RegistrarServicio()
    {
        Console.WriteLine("--- REGISTRO DE SERVICIO ---\n");

        Console.Write("Nombre (Restaurante, Spa, Lavanderia, Parqueadero, etc.): ");
        string nombre = Console.ReadLine()!;

        Console.Write("Descripcion: ");
        string descripcion = Console.ReadLine()!;

        Console.Write("Costo: $");
        decimal costo = decimal.Parse(Console.ReadLine()!);

        Servicio nuevo = new Servicio(nextIdServicio, nombre, descripcion, costo);
        servicios.Add(nuevo);

        Console.WriteLine($"\nServicio registrado con ID {nextIdServicio}");
        nextIdServicio++;
    }

    // ============================================================
    // 6. CREAR RESERVA
    // ============================================================
    static void CrearReserva()
    {
        if (clientes.Count == 0 || alojamientos.Count == 0 || empleados.Count == 0)
        {
            Console.WriteLine("ERROR: Debe registrar clientes, alojamientos y empleados primero.");
            return;
        }

        Console.WriteLine("--- CREACION DE RESERVA ---\n");

        // Seleccionar Cliente
        Console.WriteLine("Clientes disponibles:");
        foreach (Cliente c in clientes)
        {
            Console.WriteLine($"  {c.Id}. {c.Nombre} - Doc: {c.Documento}");
        }
        Console.Write("Seleccione ID de Cliente: ");
        int idCli = int.Parse(Console.ReadLine()!);
        Cliente? cliente = clientes.Find(c => c.Id == idCli);
        if (cliente == null) { Console.WriteLine("ERROR: Cliente no encontrado."); return; }

        // Seleccionar Alojamiento
        Console.WriteLine("\nAlojamientos disponibles:");
        foreach (Alojamiento a in alojamientos)
        {
            string disp = a.Disponible ? "Disponible" : "Ocupado";
            Console.WriteLine($"  {a.Id}. {a.Numero} - {a.Categoria.Nombre} - {disp}");
        }
        Console.Write("Seleccione ID de Alojamiento: ");
        int idAlo = int.Parse(Console.ReadLine()!);
        Alojamiento? alojamiento = alojamientos.Find(a => a.Id == idAlo);
        if (alojamiento == null) { Console.WriteLine("ERROR: Alojamiento no encontrado."); return; }

        if (!alojamiento.Disponible)
        {
            Console.WriteLine("ERROR: El alojamiento no esta disponible.");
            return;
        }

        // Seleccionar Empleado
        Console.WriteLine("\nEmpleados disponibles:");
        foreach (Empleado e in empleados)
        {
            Console.WriteLine($"  {e.Id}. {e.Nombre} - {e.Cargo}");
        }
        Console.Write("Seleccione ID de Empleado: ");
        int idEmp = int.Parse(Console.ReadLine()!);
        Empleado? empleado = empleados.Find(e => e.Id == idEmp);
        if (empleado == null) { Console.WriteLine("ERROR: Empleado no encontrado."); return; }

        // Fechas
        Console.Write("\nFecha de Ingreso (dd/mm/aaaa): ");
        DateTime ingreso = DateTime.Parse(Console.ReadLine()!);

        Console.Write("Fecha de Salida (dd/mm/aaaa): ");
        DateTime salida = DateTime.Parse(Console.ReadLine()!);

        // Crear la reserva
        Reserva nueva = new Reserva(nextIdReserva, ingreso, salida, cliente, alojamiento, empleado);
        alojamiento.Disponible = false;  // Marcar alojamiento como ocupado
        reservas.Add(nueva);

        Console.WriteLine($"\nReserva creada con ID {nextIdReserva}");
        nextIdReserva++;
    }

    // ============================================================
    // 7. AGREGAR SERVICIO A RESERVA
    // ============================================================
    static void AgregarServicioReserva()
    {
        if (reservas.Count == 0 || servicios.Count == 0)
        {
            Console.WriteLine("ERROR: Debe tener reservas y servicios registrados.");
            return;
        }

        Console.WriteLine("--- AGREGAR SERVICIO A RESERVA ---\n");

        Console.WriteLine("Reservas disponibles:");
        foreach (Reserva r in reservas)
        {
            Console.WriteLine($"  {r.Id}. Cliente: {r.Cliente.Nombre} - Alojamiento: {r.Alojamiento.Numero}");
        }
        Console.Write("Seleccione ID de Reserva: ");
        int idRes = int.Parse(Console.ReadLine()!);
        Reserva? reserva = reservas.Find(r => r.Id == idRes);
        if (reserva == null) { Console.WriteLine("ERROR: Reserva no encontrada."); return; }

        Console.WriteLine("\nServicios disponibles:");
        foreach (Servicio s in servicios)
        {
            Console.WriteLine($"  {s.Id}. {s.Nombre} - ${s.Costo:F2}");
        }
        Console.Write("Seleccione ID de Servicio: ");
        int idSer = int.Parse(Console.ReadLine()!);
        Servicio? servicio = servicios.Find(s => s.Id == idSer);
        if (servicio == null) { Console.WriteLine("ERROR: Servicio no encontrado."); return; }

        reserva.AgregarServicio(servicio);
    }

    // ============================================================
    // 8. GENERAR COBRO DE RESERVA
    // ============================================================
    static void GenerarCobroReserva()
    {
        if (reservas.Count == 0)
        {
            Console.WriteLine("ERROR: No hay reservas registradas.");
            return;
        }

        Console.WriteLine("--- GENERAR COBRO DE RESERVA ---\n");

        // Mostrar solo reservas sin cobro
        Console.WriteLine("Reservas sin cobro:");
        foreach (Reserva r in reservas)
        {
            if (r.Cobro == null)
            {
                Console.WriteLine($"  {r.Id}. Cliente: {r.Cliente.Nombre} - Alojamiento: {r.Alojamiento.Numero}");
            }
        }

        Console.Write("Seleccione ID de Reserva: ");
        int idRes = int.Parse(Console.ReadLine()!);
        Reserva? reserva = reservas.Find(r => r.Id == idRes);
        if (reserva == null) { Console.WriteLine("ERROR: Reserva no encontrada."); return; }

        if (reserva.Cobro != null)
        {
            Console.WriteLine("ERROR: Esta reserva ya tiene un cobro generado.");
            return;
        }

        reserva.GenerarCobro(nextIdCobro);
        reserva.Alojamiento.Disponible = true;  // Liberar alojamiento
        nextIdCobro++;
    }

    // ============================================================
    // 9. MOSTRAR INFORMACION
    // ============================================================
    static void MostrarInformacion()
    {
        Console.WriteLine("--- MOSTRAR INFORMACION ---\n");
        Console.WriteLine("1. Mostrar Categorias");
        Console.WriteLine("2. Mostrar Alojamientos");
        Console.WriteLine("3. Mostrar Clientes");
        Console.WriteLine("4. Mostrar Empleados");
        Console.WriteLine("5. Mostrar Servicios");
        Console.WriteLine("6. Mostrar Reservas");
        Console.WriteLine("0. Volver al menu principal");
        Console.Write("\nSeleccione una opcion: ");

        int opc = int.Parse(Console.ReadLine()!);
        Console.Clear();

        switch (opc)
        {
            case 1:
                Console.WriteLine("--- CATEGORIAS ---\n");
                if (categorias.Count == 0) { Console.WriteLine("No hay categorias registradas."); }
                foreach (Categoria c in categorias) { c.MostrarInfo(); Console.WriteLine(); }
                break;

            case 2:
                Console.WriteLine("--- ALOJAMIENTOS ---\n");
                if (alojamientos.Count == 0) { Console.WriteLine("No hay alojamientos registrados."); }
                foreach (Alojamiento a in alojamientos) { a.MostrarInfo(); Console.WriteLine(); }
                break;

            case 3:
                Console.WriteLine("--- CLIENTES ---\n");
                if (clientes.Count == 0) { Console.WriteLine("No hay clientes registrados."); }
                foreach (Cliente c in clientes) { c.MostrarInfo(); Console.WriteLine(); }
                break;

            case 4:
                Console.WriteLine("--- EMPLEADOS ---\n");
                if (empleados.Count == 0) { Console.WriteLine("No hay empleados registrados."); }
                foreach (Empleado e in empleados) { e.MostrarInfo(); Console.WriteLine(); }
                break;

            case 5:
                Console.WriteLine("--- SERVICIOS ---\n");
                if (servicios.Count == 0) { Console.WriteLine("No hay servicios registrados."); }
                foreach (Servicio s in servicios) { s.MostrarInfo(); Console.WriteLine(); }
                break;

            case 6:
                Console.WriteLine("--- RESERVAS ---\n");
                if (reservas.Count == 0) { Console.WriteLine("No hay reservas registradas."); }
                foreach (Reserva r in reservas) { r.MostrarInfo(); }
                break;

            case 0:
                break;

            default:
                Console.WriteLine("Opcion no valida.");
                break;
        }
    }
}
