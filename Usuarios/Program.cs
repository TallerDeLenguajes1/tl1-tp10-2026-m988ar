using System.Dynamic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Usuarios;


JsonSerializerOptions opciones = new JsonSerializerOptions
{
    /*Sirve para que igonore las mayusuculas o minsuculas en los nombres de la clase a la hora de comparar 
    con el nombre ene el archvio json*/
    PropertyNameCaseInsensitive = true, 
    WriteIndented = true
};
HttpClient cliente = new HttpClient();
int usuriosAGuardar = 5;
List<Usuario> listaUsuarios = new List<Usuario>();
List<Usuario> listaUsurariosGuardar = new List<Usuario>();

var url = "https://jsonplaceholder.typicode.com/users";
 HttpResponseMessage respuesta = await cliente.GetAsync(url);
 respuesta.EnsureSuccessStatusCode();

 string cuerpo = await respuesta.Content.ReadAsStringAsync();
 listaUsuarios = JsonSerializer.Deserialize<List<Usuario>>(cuerpo, opciones);

System.Console.WriteLine("LISTA DE PRIMEROS CINCO USUARIOS");
for (int i = 0; i < usuriosAGuardar; i++)
{
    System.Console.WriteLine($"Nombre:{listaUsuarios[i].Name}");
    System.Console.WriteLine($"Correo electronico:{listaUsuarios[i].Email}");
    System.Console.WriteLine($"Domciilio:{listaUsuarios[i].Address.City},{listaUsuarios[i].Address.Street},{listaUsuarios[i].Address.Suite}");
    System.Console.WriteLine("------------");
    listaUsurariosGuardar.Add(listaUsuarios[i]);
}

string archivo = "ClientesGuardados.json";
string jsontList = JsonSerializer.Serialize(listaUsurariosGuardar, opciones);
File.WriteAllText(archivo,jsontList);