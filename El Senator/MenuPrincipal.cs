using System;
using System.Collections.Generic;

namespace ConsoleApp4;

/// <summary>
/// Clase que gestiona la interfaz de usuario del sistema
/// </summary>
class MenuPrincipal
{
    private GestorReservaciones gestor;

    public MenuPrincipal()
    {
        gestor = new GestorReservaciones();
    }

    /// <summary>
    /// Ejecuta el ciclo principal del programa
    /// </summary>
    public void Ejecutar()
    {
        bool ejecutando = true;

        while (ejecutando)
        {
            MostrarMenu();
            string opcion = Console.ReadLine()?.Trim().ToUpper() ?? "";

            switch (opcion)
            {
                case "1":
                    RealizarReservacion();
                    break;
                case "2":
                    EliminarReserva();
                    break;
                case "3":
                    VerDisponibilidad();
                    break;
                case "4":
                    ImprimirListado();
                    break;
                case "5":
                    ejecutando = false;
                    Console.WriteLine("\n¡Hasta luego!");
                    break;
                default:
                    Console.WriteLine("❌ Opción no válida. Intente de nuevo.\n");
                    break;
            }
        }
    }

    /// <summary>
    /// Muestra el menú principal
    /// </summary>
    private void MostrarMenu()
    {
        Console.WriteLine("\n═══════════════════════════════════════");
        Console.WriteLine("🏨 SISTEMA DE RESERVACIONES SENATOR");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("1. 🆕 Realizar Reservación");
        Console.WriteLine("2. ❌ Eliminar Reserva");
        Console.WriteLine("3. 👀 Ver Disponibilidad");
        Console.WriteLine("4. 🖨️  Imprimir Listado");
        Console.WriteLine("5. 🚪 Salir");
        Console.WriteLine("═══════════════════════════════════════");
        Console.Write("Seleccione una opción: ");
    }

    /// <summary>
    /// Flujo para realizar una nueva reservación
    /// </summary>
    private void RealizarReservacion()
    {
        Console.WriteLine("\n--- NUEVA RESERVACIÓN ---");

        Console.Write("Nombre del cliente: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Cantidad de personas: ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad))
        {
            Console.WriteLine("❌ Cantidad inválida.");
            return;
        }

        string restaurante = SeleccionarRestaurante();
        if (restaurante == null) return;

        string turno = SeleccionarTurno();
        if (turno == null) return;

        gestor.CrearReservacion(nombre, cantidad, restaurante, turno);
    }

    /// <summary>
    /// Flujo para eliminar una reservación
    /// </summary>
    private void EliminarReserva()
    {
        Console.WriteLine("\n--- ELIMINAR RESERVACIÓN ---");
        Console.Write("Nombre del cliente a eliminar: ");
        string nombre = Console.ReadLine() ?? "";

        gestor.EliminarReservacion(nombre);
    }

    /// <summary>
    /// Flujo para ver la disponibilidad de cupos
    /// </summary>
    private void VerDisponibilidad()
    {
        Console.WriteLine("\n--- DISPONIBILIDAD ---");

        string turno = SeleccionarTurno();
        if (turno == null) return;

        gestor.MostrarDisponibilidad(turno);
    }

    /// <summary>
    /// Flujo para imprimir un listado de reservaciones
    /// </summary>
    private void ImprimirListado()
    {
        Console.WriteLine("\n--- GENERAR REPORTE ---");

        string restaurante = SeleccionarRestaurante();
        if (restaurante == null) return;

        string turno = SeleccionarTurno();
        if (turno == null) return;

        gestor.GenerarReporte(restaurante, turno);
    }

    /// <summary>
    /// Permite al usuario seleccionar un restaurante
    /// </summary>
    private string SeleccionarRestaurante()
    {
        Console.WriteLine("\n🍽️  Restaurantes disponibles:");
        var restaurantes = gestor.ObtenerNombresRestaurantes();
        for (int i = 0; i < restaurantes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {restaurantes[i]}");
        }

        Console.Write("Seleccione restaurante (1-4): ");
        if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= 1 && opcion <= 4)
        {
            return restaurantes[opcion - 1];
        }

        Console.WriteLine("❌ Opción inválida.");
        return null;
    }

    /// <summary>
    /// Permite al usuario seleccionar un turno
    /// </summary>
    private string SeleccionarTurno()
    {
        Console.WriteLine("\n⏰ Turnos disponibles:");
        Console.WriteLine("1. Turno A (6:00 PM - 8:00 PM)");
        Console.WriteLine("2. Turno B (8:00 PM - 10:00 PM)");
        Console.Write("Seleccione turno (1-2): ");

        if (int.TryParse(Console.ReadLine(), out int opcion))
        {
            return opcion == 1 ? "Turno A" : opcion == 2 ? "Turno B" : null;
        }

        Console.WriteLine("❌ Opción inválida.");
        return null;
    }
}

