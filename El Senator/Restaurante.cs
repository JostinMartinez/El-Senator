namespace ConsoleApp4;

/// <summary>
/// Clase que gestiona los restaurantes y sus capacidades
/// </summary>
class Restaurante
{
    public string Nombre { get; set; }
    public string Especialidad { get; set; }
    public int CapacidadMaxima { get; set; }

    public Restaurante(string nombre, string especialidad, int capacidad)
    {
        Nombre = nombre;
        Especialidad = especialidad;
        CapacidadMaxima = capacidad;
    }
}

