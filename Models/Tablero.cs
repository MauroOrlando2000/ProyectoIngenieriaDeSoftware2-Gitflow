namespace GestorDeTareas.Models;
public class Tablero
{
    private int _contadorID;
    private List<Tarea> _listado {get; set;}
    public Tablero()
    {
        _contadorID = 1;
        _listado = new List<Tarea>();
    }
    public Tablero(List<Tarea> tareas)
    {
        _listado = tareas;
        _contadorID = tareas.Max(item => item.ID) + 1;
    }
    public void CrearTarea(string name, string? desc)
    {
        Tarea nuevaTarea = new Tarea(_contadorID, name, desc);
        _listado.Add(nuevaTarea);
        _contadorID++;
    }
    public bool BorrarTarea(int id)
    {
        Tarea? Borrar = _listado.Find(tarea => tarea.ID == id);
        if (Borrar == null) return false;
        return _listado.Remove(Borrar);
    }
    public Tarea? BuscarTareaPorNombre(string name)
    {
        return _listado.Find(tarea => tarea.Nombre == name);
    }
    public Tarea? BuscarPorID(int id)
    {
        return _listado.Find(tarea => tarea.ID == id);
    }
    public int CantidadDeTareas()
    {
        return _listado.Count;
    }
    public int CantidadDeTareasCompletadas()
    {
        int contador = 0;
        foreach (var tarea in _listado)
        {
            if (tarea.Estado == true){contador++;}
        }
        return contador;
    }
    public int CantidadDeTareasNoCompletadas()
    {
        int contador = 0;
        foreach (var tarea in _listado)
        {
            if (tarea.Estado == false){contador++;}
        }
        return contador;
    }
    public void ListarTareas()
    {
        if (_listado.Count == 0)
        {
            Console.WriteLine("**NO HAY TAREAS QUE MOSTRAR**\n\n");
        }
        else
        {
            foreach (var tarea in _listado)
            {
                tarea.MostrarTareaPorPantalla();
            }
        }
    }
    public void CompletarTarea(int id)
    {
        Tarea? TareaBuscada = _listado.Find(item => item.ID == id);
        if(TareaBuscada is not null)
        {
            TareaBuscada.CompletarTarea();
        }
        else
        {
            Console.WriteLine("**TAREA NO ENCONTRADA**");
        }
    }
    public List<Tarea> DevolverTareas()
    {
        return _listado;
    }
}