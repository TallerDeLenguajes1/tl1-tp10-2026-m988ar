using System.Net;
using System.Text.Json;
using Tareas;
List<Tarea> listaTareas = new List<Tarea>();
string url = "https://jsonplaceholder.typicode.com/todos/";

HttpClient cliente = new HttpClient();

HttpResponseMessage respuesta = await cliente.GetAsync(url);
respuesta.EnsureSuccessStatusCode();
string responseBody = await respuesta.Content.ReadAsStringAsync();
listaTareas = JsonSerializer.Deserialize<List<Tarea>>(responseBody);
string estado;
foreach (var t in listaTareas)
{
    if (t.completed)
    {
        estado = "Completado";
    }
    else
    {
        estado = "Incompleto";
    }
    System.Console.WriteLine($"Nombre:{t.title} \n Estado:{estado}");
}
System.Console.WriteLine("Lista de tareas incompletas");
foreach (var t in listaTareas)
{
    if (!t.completed)
    {
        System.Console.WriteLine($"Nombre:{t.title}");
    }
}

System.Console.WriteLine("LIsta de tares completas");
foreach (var t in listaTareas)
{
    if (t.completed)
    {
        System.Console.WriteLine($"Nombre:{t.title}");
    }
}

//Esto de aca sirve para que deje una sangria al final de cada elemento del objeto y no quede en una linea
JsonSerializerOptions opciones =  new JsonSerializerOptions {WriteIndented = true};

string jsontList = JsonSerializer.Serialize(listaTareas, opciones);
string archivo = "tareas.json";
File.WriteAllText(archivo, jsontList);