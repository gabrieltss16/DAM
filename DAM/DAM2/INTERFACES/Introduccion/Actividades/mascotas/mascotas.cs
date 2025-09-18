public class Mascota
{
    public string Nombre;
    public int Edad;
    public string Tipo;

    public Mascota(string nombre, int edad, string tipo)
    {
        Nombre = nombre;
        Edad = edad;
        Tipo = tipo;
    }

    public void EdadHumana()
    {
        switch (Tipo)
        {
            case "Perro":
                Console.WriteLine($"Mascota: {Nombre}, Edad Humana: {Edad * 7}");
                break;
            case "Gato":
                Console.WriteLine($"Mascota: {Nombre}, Edad Humana: {Edad * 6}");
                break;
            default:
                Console.WriteLine($"Mascota: {Nombre}, Edad Humana: {Edad}");
                break;
        }
    }
}