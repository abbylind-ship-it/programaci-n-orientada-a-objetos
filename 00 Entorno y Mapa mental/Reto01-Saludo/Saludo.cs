var saludo = new Saludo();

Console.WriteLine(saludo.Decir("Alix"));
class Saludo
{
    public string Decir(string nombre)
    {
        return $"Hola, {nombre}";
    }
}