namespace ConsoleApp4;

/// <summary>
/// Clase que representa una reservación en el sistema
/// </summary>
class Reservacion
{
    public string NombreCliente { get; set; }
    public int CantidadPersonas { get; set; }
    public string Restaurante { get; set; }
    public string Turno { get; set; }

    public override string ToString()
    {
        return $"👤 {NombreCliente} - {CantidadPersonas} personas";
    }
}

