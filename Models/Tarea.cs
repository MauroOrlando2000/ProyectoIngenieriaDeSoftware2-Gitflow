namespace GestorDeTareas.Models;
using System.Text.Json.Serialization;
public class Tarea
{
    private string _nombre = string.Empty;

    [JsonInclude]
    public int ID {get; private set;}
    public string Nombre {get => _nombre; set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de la tarea no puede ser nulo o espacios vacios");
            _nombre = value.Trim();
        }
    }
    public string? Descripcion {get; set;}
    public bool Estado {get; private set;}

    public Tarea() {}
    public Tarea(int id, string name, string? desc)
    {
        ID = id;
        Nombre = name;
        Descripcion = desc;
        Estado = false;
    }
    public void CompletarTarea()
    {
        Estado = true;
    }
    public void CambiarNombre(string name)
    {
        Nombre = name;
    }
    public void MostrarTareaPorPantalla()
    {
        Console.WriteLine($"Tarea {ID}");
        Console.WriteLine($"Nombre: {Nombre}");
        if (Descripcion == null)
        {
            Console.WriteLine("Descripcion: Sin descripción");
        }
        else
        {
            Console.WriteLine($"Descripción: {Descripcion}");
        }
        if (Estado == true)
        {
            Console.WriteLine("Estado: Completada\n\n");
        }
        else
        {
            Console.WriteLine("Estado: No completada\n\n");
        }
    }
}