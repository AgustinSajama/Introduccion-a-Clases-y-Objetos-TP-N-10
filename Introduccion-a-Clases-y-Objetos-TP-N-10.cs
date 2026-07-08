using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ejercicios 1, 2 y 3: Clase Persona");
        Persona p1 = new Persona();
        p1.Nombre = "Ana";
        p1.Edad = 25;

        Persona p2 = new Persona();
        p2.Nombre = "Luis";
        p2.Edad = 15;

        p1.Presentarse();
        Console.WriteLine($"Es mayor: {p1.EsMayor()}");
        
        p2.Presentarse();
        Console.WriteLine($"Es mayor: {p2.EsMayor()}\n");

        Console.WriteLine("Ejercicios 4 y 5: Clase Rectangulo");
        Rectangulo rect = new Rectangulo();
        rect.Ancho = 5.5;
        rect.Alto = 10.0;
        
        Console.WriteLine($"Area: {rect.Area()}");
        Console.WriteLine($"Perimetro: {rect.Perimetro()}\n");

        Console.WriteLine("Ejercicios 6, 7, 8 y 9: Clase Auto");
        Auto a1 = new Auto();
        a1.Marca = "Toyota";
        a1.Modelo = "Corolla";
        a1.Año = 2020;

        Auto a2 = new Auto();
        a2.Marca = "Ford";
        a2.Modelo = "Focus";
        a2.Año = 2018;

        Auto a3 = new Auto();
        a3.Marca = "Chevrolet";
        a3.Modelo = "Cruze";
        a3.Año = 2022;

        a1.MostrarDescripcion();
        a2.MostrarDescripcion();
        a3.MostrarDescripcion();
        Console.WriteLine();

        Console.WriteLine("Ejercicio 10: Array de Personas");
        Persona p3 = new Persona();
        p3.Nombre = "Carlos";
        p3.Edad = 30;

        Persona[] grupo = { p1, p2, p3 };

        foreach (Persona persona in grupo)
        {
            persona.Presentarse();
        }
    }
}

public class Persona
{
    public string Nombre;
    public int Edad;

    public void Presentarse()
    {
        Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años.");
    }

    public bool EsMayor()
    {
        return Edad >= 18;
    }
}

public class Rectangulo
{
    public double Ancho;
    public double Alto;

    public double Area()
    {
        return Ancho * Alto;
    }

    public double Perimetro()
    {
        return 2 * (Ancho + Alto);
    }
}

public class Auto
{
    public string Marca;
    public string Modelo;
    public int Año; 

    public void MostrarDescripcion()
    {
        Console.WriteLine($"Auto: {Marca} {Modelo}, Año {Año}");
    }
}