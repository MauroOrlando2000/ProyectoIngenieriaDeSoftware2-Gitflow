using GestorDeTareas.Models;

Tablero tablero;
ExportarImportar json = new ExportarImportar();
string rutaArchivo = "tareas.json";
bool Repetir = true;
string? entrada;
Tarea? tareaBuscada;
LimpiarBufferEntrada();

if (File.Exists(rutaArchivo))
{
    Console.WriteLine("**ARCHIVO CON DATOS ENCONTRADO**\n¿Desea cargar las tareas desde un json?: S=si, Otra entrada=no\n");
    entrada = Console.ReadLine();
    if (entrada == "S" || entrada == "s")
    {
        tablero = new Tablero(json.ImportarJson(rutaArchivo));
    }
    else
    {
        tablero = new Tablero();
    }
}
else
{
    tablero = new Tablero();
}

while(Repetir)
{
    Console.WriteLine("¿Que desea hacer?\n1=Mostrar las tareas\n2=Crear tarea nueva\n3=Buscar una tarea\n4=Borrar una tarea\n5=Exportar tareas\n6=Marcar una tarea como completada\n7=Estadisticas\nOtro numero=Terminar el programa\n");
    entrada = Console.ReadLine();
    switch(entrada)
    {
        case "1": tablero.ListarTareas(); break;
        case "2": string? name = "";
            while (Repetir)
            {
                Console.WriteLine("Escriba el nombre de la tarea (no puede ser nulo):");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("No puede ser un nombre vacio\n");
                }
                else
                {
                    Repetir = false;
                }
            }
            Console.WriteLine("Escriba una descripcion para la tarea:");
            string? desc = Console.ReadLine();
            tablero.CrearTarea(name, desc);
            Repetir = true;
            break;
        case "3": Console.WriteLine("1=Buscar tarea por ID\n2=Buscar Tarea por Nombre\n");
            entrada = Console.ReadLine();
            if (entrada == "1")
            {
                Console.WriteLine("Ingrese el ID de la tarea a buscar:");
                entrada = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("No puede ser nulo");
                }
                else
                {
                    tareaBuscada = tablero.BuscarPorID(int.Parse(entrada));
                    if (tareaBuscada is not null)
                    {
                        tareaBuscada.MostrarTareaPorPantalla();
                    }
                    else
                    {
                        Console.WriteLine("**NO SE ENCONTRO LA TAREA**\n");
                    }
                }
            }
            else if(entrada == "2")
            {
                Console.WriteLine("Ingrese el nombre de la tarea a buscar:");
                entrada = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("No puede ser nulo");
                }
                else
                {
                    tareaBuscada = tablero.BuscarTareaPorNombre(entrada);
                    if (tareaBuscada is not null)
                    {
                        tareaBuscada.MostrarTareaPorPantalla();
                    }
                    else
                    {
                        Console.WriteLine("**NO SE ENCONTRO LA TAREA**\n");
                    }
                }
            }
            break;
        case "4": Console.WriteLine("Escriba el ID de la tarea a borrar:");
            entrada = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("No puede ser nulo\n");
            }
            tareaBuscada = tablero.BuscarPorID(int.Parse(entrada));
            if (tareaBuscada is not null)
            {
                tareaBuscada.MostrarTareaPorPantalla();
                Console.WriteLine("¿Esta seguro que desea eliminar esta tarea?: S=si, Otra entrada=no\n");
                entrada = Console.ReadLine();
                if(entrada == "S" || entrada == "s") if(tablero.BorrarTarea(tareaBuscada.ID)) Console.WriteLine("Tarea borrada\n");
            }
            else
            {
                Console.WriteLine("**NO SE ENCONTRO LA TAREA**\n");
            }
            break;
        case "5": json.ExportarJson(tablero.DevolverTareas(), rutaArchivo); 
            Console.WriteLine($"**ARCHIVOS EXPORTADOS A {rutaArchivo}**");
            break;
        case "6": Console.WriteLine("Escriba el ID de la tarea a marcar como completada: ");
            entrada = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("No puede ser nulo\n");
            }
            tareaBuscada = tablero.BuscarPorID(int.Parse(entrada));
            if (tareaBuscada is not null)
            {
                tareaBuscada.MostrarTareaPorPantalla();
                Console.WriteLine("¿Desea marcar como completada esta tarea? S=si, Otra entrada=no: ");
                entrada = Console.ReadLine();
                if (entrada == "S" || entrada == "s")
                {
                    tablero.CompletarTarea(tareaBuscada.ID);
                }
            }
            else
            {
                Console.WriteLine("**TAREA NO ENCONTRADA**");
            }
            break;
        case "7": Console.WriteLine("¿Que estadistica desea ver?\n1=cantidad de tareas\n2=Cantidad de tareas completadas\n3=Cantidad de tareas no completadas\n");
            entrada = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("No puede ser nulo\n");
            }
            if(entrada == "1") Console.WriteLine(tablero.CantidadDeTareas());
            else if (entrada == "2") Console.WriteLine(tablero.CantidadDeTareasCompletadas());
            else if (entrada == "3") Console.WriteLine(tablero.CantidadDeTareasNoCompletadas());
            break;
        default: Repetir = false; break;
    }
}

static void LimpiarBufferEntrada()
{
    if (Console.IsInputRedirected) return;
    while (Console.KeyAvailable)
    {
        Console.ReadKey(intercept: true);
    }
}