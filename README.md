# Sistema de Reservas de Hotel para el taller 3

Sistema en consola desarrollado en C# con Programación Orientada a Objetos.

## Clases

| Clase | Descripción |
|---|---|
| Categoria | Tipo de alojamiento con costo por noche |
| Alojamiento | Habitación asignada a una categoría |
| Cliente | Huésped del hotel |
| Empleado | Trabajador que gestiona reservas |
| Servicio | Complemento (Restaurante, Spa, Lavandería, Parqueadero) |
| Reserva | Solicitud de hospedaje (clase central) |
| Cobro | Factura generada al finalizar la estadía |

## Relaciones

- Categoria 1 → * Alojamiento
- Alojamiento 1 → * Reserva
- Cliente 1 → * Reserva
- Empleado 1 → * Reserva
- Reserva * ↔ * Servicio
- Reserva 1 → 1 Cobro

## Estudiante

Luis Roberto Silva Fuentes
