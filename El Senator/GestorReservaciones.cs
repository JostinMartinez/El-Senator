using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ConsoleApp4;

/// <summary>
/// Clase que gestiona todas las reservaciones y la lógica de negocio
/// </summary>
class GestorReservaciones
{
    private List<Reservacion> reservaciones;
    private Dictionary<string, Restaurante> restaurantes;

    public GestorReservaciones()
    {
        reservaciones = new List<Reservacion>();
        restaurantes = InicializarRestaurantes();
    }

    /// <summary>
    /// Inicializa los 4 restaurantes con sus capacidades
    /// </summary>
    private Dictionary<string, Restaurante> InicializarRestaurantes()
    {
        return new Dictionary<string, Restaurante>
        {
            { "Ember", new Restaurante("Ember", "🥩 Carnes", 3) },
            { "Zao", new Restaurante("Zao", "🍣 Japonés", 4) },
            { "Grappa", new Restaurante("Grappa", "🍝 Italiano", 2) },
            { "Larimar", new Restaurante("Larimar", "🦞 Mariscos", 3) }
        };
    }

    /// <summary>
    /// Crea una nueva reservación con validaciones
    /// </summary>
    public void CrearReservacion(string nombre, int cantidad, string restaurante, string turno)
    {
        nombre = LimpiarString(nombre);

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("❌ El nombre no puede estar vacío.");
            return;
        }

        if (cantidad <= 0)
        {
            Console.WriteLine("❌ La cantidad de personas debe ser mayor a 0.");
            return;
        }

        if (!restaurantes.ContainsKey(restaurante))
        {
            Console.WriteLine("❌ Restaurante no válido.");
            return;
        }

        if (!EsTurnoValido(turno))
        {
            Console.WriteLine("❌ Turno no válido.");
            return;
        }

        int cuposUsados = ContarGrupos(restaurante, turno);
        int capacidad = restaurantes[restaurante].CapacidadMaxima;

        if (cuposUsados >= capacidad)
        {
            Console.WriteLine($"❌ No hay disponibilidad en {restaurante} para el {turno}.");
            return;
        }

        Reservacion nueva = new()
        {
            NombreCliente = nombre,
            CantidadPersonas = cantidad,
            Restaurante = restaurante,
            Turno = turno
        };

        reservaciones.Add(nueva);
        Console.WriteLine($"✅ Reservación confirmada para {nombre} en {restaurante} - {turno}");
    }

    /// <summary>
    /// Elimina una reservación buscando por nombre del cliente
    /// </summary>
    public void EliminarReservacion(string nombre)
    {
        nombre = LimpiarString(nombre);

        var reserva = reservaciones.FirstOrDefault(r => 
            r.NombreCliente.Equals(nombre, StringComparison.OrdinalIgnoreCase));

        if (reserva != null)
        {
            reservaciones.Remove(reserva);
            Console.WriteLine($"✅ Reservación de {nombre} eliminada.");
        }
        else
        {
            Console.WriteLine($"❌ No se encontró reservación para {nombre}.");
        }
    }

    /// <summary>
    /// Muestra la disponibilidad de cupos en todos los restaurantes para un turno específico
    /// </summary>
    public void MostrarDisponibilidad(string turno)
    {
        if (!EsTurnoValido(turno))
        {
            Console.WriteLine("❌ Turno no válido.");
            return;
        }

        Console.WriteLine($"\n📊 Disponibilidad para {turno}:");
        Console.WriteLine("════════════════════════════════════");

        foreach (var restaurante in restaurantes.Values)
        {
            int cuposUsados = ContarGrupos(restaurante.Nombre, turno);
            int disponibles = restaurante.CapacidadMaxima - cuposUsados;

            string estado = disponibles > 0 ? "✅" : "❌";
            Console.WriteLine($"{estado} {restaurante.Nombre} ({restaurante.Especialidad}): {disponibles}/{restaurante.CapacidadMaxima} grupos disponibles");
        }
    }

    /// <summary>
    /// Genera un reporte detallado de reservaciones para un restaurante y turno específico
    /// </summary>
    public void GenerarReporte(string restaurante, string turno)
    {
        if (!restaurantes.ContainsKey(restaurante))
        {
            Console.WriteLine("❌ Restaurante no válido.");
            return;
        }

        if (!EsTurnoValido(turno))
        {
            Console.WriteLine("❌ Turno no válido.");
            return;
        }

        var filtradas = reservaciones.Where(r => 
            r.Restaurante == restaurante && r.Turno == turno).ToList();

        Console.WriteLine($"\n═══ REPORTE: {restaurante} - {turno} ═══");
        var rest = restaurantes[restaurante];
        Console.WriteLine($"Especialidad: {rest.Especialidad}");
        Console.WriteLine("════════════════════════════════════");

        if (filtradas.Count == 0)
        {
            Console.WriteLine("No hay reservaciones para esta selección.");
            return;
        }

        int totalPersonas = 0;
        foreach (var res in filtradas)
        {
            Console.WriteLine(res.ToString());
            totalPersonas += res.CantidadPersonas;
        }

        Console.WriteLine("════════════════════════════════════");
        Console.WriteLine($"Total de grupos: {filtradas.Count}");
        Console.WriteLine($"Total de personas: {totalPersonas}");
    }

    /// <summary>
    /// Obtiene la lista de nombres de restaurantes disponibles
    /// </summary>
    public List<string> ObtenerNombresRestaurantes()
    {
        return restaurantes.Keys.ToList();
    }

    /// <summary>
    /// Cuenta cuántos grupos hay reservados en un restaurante para un turno
    /// </summary>
    private int ContarGrupos(string restaurante, string turno)
    {
        return reservaciones.Count(r => r.Restaurante == restaurante && r.Turno == turno);
    }

    /// <summary>
    /// Limpia una cadena de texto removiendo espacios extras
    /// </summary>
    private string LimpiarString(string texto)
    {
        return Regex.Replace(texto.Trim(), @"\s+", " ");
    }

    /// <summary>
    /// Valida si el turno es válido
    /// </summary>
    private bool EsTurnoValido(string turno)
    {
        return turno == "Turno A" || turno == "Turno B";
    }
}

