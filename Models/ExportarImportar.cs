using System.Text.Json;

namespace GestorDeTareas.Models;
public class ExportarImportar
{
    public void ExportarJson(List<Tarea> tareas, string ruta)
    {
        var options = new JsonSerializerOptions {WriteIndented = true };
        string Json = JsonSerializer.Serialize(tareas, options);
        File.WriteAllText(ruta, Json);
    }

    public List<Tarea> ImportarJson(string ruta)
    {
        string Json = File.ReadAllText(ruta);
        var tareas = JsonSerializer.Deserialize<List<Tarea>>(Json);
        return tareas;
    }
}