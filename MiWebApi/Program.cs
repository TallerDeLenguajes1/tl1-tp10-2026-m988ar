using System.Text.Json;
using EspacioMonstruos;

string url = "https://mhw-db.com/monsters";
HttpClient cliente = new HttpClient();
JsonSerializerOptions opciones = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNameCaseInsensitive = true
};

HttpResponseMessage respuesta = await cliente.GetAsync(url);
respuesta.EnsureSuccessStatusCode();

string body = await respuesta.Content.ReadAsStringAsync();
List<Monster> Monstruos = JsonSerializer.Deserialize<List<Monster>>(body, opciones);

foreach (var monstruo in Monstruos)
{
    System.Console.WriteLine($"Nombre:{monstruo.Name}");
    System.Console.WriteLine($"Especie:{monstruo.Species}");
    System.Console.WriteLine($"Tipo:{monstruo.Species}");
    System.Console.WriteLine($"Descripcion:{monstruo.Description}");
    System.Console.WriteLine("------------");
}


string jsonMonstruos = JsonSerializer.Serialize(Monstruos, opciones);
string archivo = "Monsters.json";
File.WriteAllText(archivo, jsonMonstruos);