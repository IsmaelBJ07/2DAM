using System;
using System.Collections.Generic;

delegate int Multiplicar(int numero1, int numero2);
delegate bool VerificarPalindromo(string palabra);
delegate double ConvertirTemperatura(double celsius);
delegate bool EsMayorQueDiez(int numero);
delegate bool CompararLongitud(string palabra1, string palabra2);
delegate int CalcularFactorial(int numero);
delegate int ContarCaracteres(string palabra);
delegate string Operacion(int numero);
delegate bool Filtro(Producto producto);
delegate bool FiltroEmpleado(Empleado empleado);
delegate bool FiltroLibros(Libro libro);
delegate bool FiltroVehiculo(Vehiculo vehiculo);

class Program
{
    static void Main()
    {
        Ejercicio01();
        Console.WriteLine();

        Ejercicio02();
        Console.WriteLine();

        Ejercicio03();
        Console.WriteLine();

        Ejercicio04();
        Console.WriteLine();

        Ejercicio05();
        Console.WriteLine();

        Ejercicio06();
        Console.WriteLine();

        Ejercicio07();
        Console.WriteLine();

        Ejercicio08();
        Console.WriteLine();

        Ejercicio09();
        Console.WriteLine();

        Ejercicio10();
        Console.WriteLine();

        Ejercicio11();
        Console.WriteLine();

        Ejercicio12();
    }

    // Ejercicio01
    static void Ejercicio01()
    {
        Multiplicar multiplicar = delegate(int numero1, int numero2)
        {
            return numero1 * numero2;
        };

        Console.WriteLine("3 x 4 = " + multiplicar(3, 4));
        Console.WriteLine("5 x 6 = " + multiplicar(5, 6));
    }

    // Ejercicio02
    static void Ejercicio02()
    {
        VerificarPalindromo esPalindromo = delegate(string palabra)
        {
            string palabraAlReves = "";

            for (int i = palabra.Length - 1; i >= 0; i--)
            {
                palabraAlReves = palabraAlReves + palabra[i];
            }

            return palabra == palabraAlReves;
        };

        Console.WriteLine("radar es palíndromo: " + esPalindromo("radar"));
        Console.WriteLine("puerta es palíndromo: " + esPalindromo("puerta"));
    }

    // Ejercicio03
    static void Ejercicio03()
    {
        ConvertirTemperatura convertir = delegate(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        };

        Console.WriteLine("0 grados Celsius son " + convertir(0) + " grados Fahrenheit.");
        Console.WriteLine("30 grados Celsius son " + convertir(30) + " grados Fahrenheit.");
    }

    // Ejercicio04
    static void Ejercicio04()
    {
        EsMayorQueDiez comprobar = delegate(int numero)
        {
            return numero > 10;
        };

        Console.WriteLine("8 es mayor que 10: " + comprobar(8));
        Console.WriteLine("15 es mayor que 10: " + comprobar(15));
    }

    // Ejercicio05
    static void Ejercicio05()
    {
        CompararLongitud comparar = delegate(string palabra1, string palabra2)
        {
            return palabra1.Length == palabra2.Length;
        };

        Console.WriteLine("gato y perro tienen la misma longitud: " + comparar("gato", "perro"));
    }

    // Ejercicio06
    static void Ejercicio06()
    {
        CalcularFactorial factorial = null;

        factorial = delegate(int numero)
        {
            if (numero <= 1)
            {
                return 1;
            }

            return numero * factorial(numero - 1);
        };

        Console.WriteLine("El factorial de 4 es: " + factorial(4));
        Console.WriteLine("El factorial de 6 es: " + factorial(6));
    }

    // Ejercicio07
    static void Ejercicio07()
    {
        ContarCaracteres contar = delegate(string palabra)
        {
            return palabra.Length;
        };

        Console.WriteLine("Caracteres de mundo: " + contar("mundo"));
        Console.WriteLine("Caracteres de programa: " + contar("programa"));
    }

    // Ejercicio08
    static void Ejercicio08()
    {
        Operacion parOImpar = delegate(int numero)
        {
            if (numero % 2 == 0)
            {
                return "El número es par.";
            }

            return "El número es impar.";
        };

        ProcesarNumero(7, parOImpar);
    }

    static void ProcesarNumero(int numero, Operacion operacion)
    {
        Console.WriteLine(operacion(numero));
    }

    // Ejercicio09
    static void Ejercicio09()
    {
        List<Producto> productos = new List<Producto>();
        productos.Add(new Producto { Nombre = "Cuaderno", Cantidad = 10 });
        productos.Add(new Producto { Nombre = "Lápiz", Cantidad = 3 });
        productos.Add(new Producto { Nombre = "Goma", Cantidad = 7 });

        Filtro filtro = delegate(Producto producto)
        {
            return producto.Cantidad > 5;
        };

        MostrarProductosFiltrados(productos, filtro);
    }

    static void MostrarProductosFiltrados(List<Producto> productos, Filtro filtro)
    {
        for (int i = 0; i < productos.Count; i++)
        {
            if (filtro(productos[i]))
            {
                Console.WriteLine(productos[i].Nombre + ": " + productos[i].Cantidad);
            }
        }
    }

    // Ejercicio10
    static void Ejercicio10()
    {
        List<Empleado> empleados = new List<Empleado>();
        empleados.Add(new Empleado { Nombre = "Ana", Edad = 28 });
        empleados.Add(new Empleado { Nombre = "Luis", Edad = 35 });
        empleados.Add(new Empleado { Nombre = "Marta", Edad = 42 });

        FiltroEmpleado filtro = delegate(Empleado empleado)
        {
            return empleado.Edad > 30;
        };

        FiltrarEmpleados(empleados, filtro);
    }

    static void FiltrarEmpleados(List<Empleado> empleados, FiltroEmpleado filtro)
    {
        for (int i = 0; i < empleados.Count; i++)
        {
            if (filtro(empleados[i]))
            {
                Console.WriteLine(empleados[i].Nombre + ": " + empleados[i].Edad);
            }
        }
    }

    // Ejercicio11
    static void Ejercicio11()
    {
        List<Libro> libros = new List<Libro>();
        libros.Add(new Libro { Titulo = "Libro de aventuras", Categoria = "Ficción" });
        libros.Add(new Libro { Titulo = "Historia del mundo", Categoria = "Historia" });
        libros.Add(new Libro { Titulo = "Novela de misterio", Categoria = "Ficción" });

        FiltroLibros filtro = delegate(Libro libro)
        {
            return libro.Categoria == "Ficción";
        };

        MostrarLibrosPorCategoria(libros, filtro);
    }

    static void MostrarLibrosPorCategoria(List<Libro> libros, FiltroLibros filtro)
    {
        for (int i = 0; i < libros.Count; i++)
        {
            if (filtro(libros[i]))
            {
                Console.WriteLine(libros[i].Titulo + ": " + libros[i].Categoria);
            }
        }
    }

    // Ejercicio12
    static void Ejercicio12()
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>();
        vehiculos.Add(new Vehiculo { Marca = "Toyota", Modelo = "Corolla", AnioFabricacion = 2008 });
        vehiculos.Add(new Vehiculo { Marca = "Ford", Modelo = "Focus", AnioFabricacion = 2015 });
        vehiculos.Add(new Vehiculo { Marca = "Seat", Modelo = "Ibiza", AnioFabricacion = 2005 });

        FiltroVehiculo filtro = delegate(Vehiculo vehiculo)
        {
            return vehiculo.AnioFabricacion < 2010;
        };

        MostrarVehiculosAntiguos(vehiculos, filtro);
    }

    static void MostrarVehiculosAntiguos(List<Vehiculo> vehiculos, FiltroVehiculo filtro)
    {
        for (int i = 0; i < vehiculos.Count; i++)
        {
            if (filtro(vehiculos[i]))
            {
                Console.WriteLine(vehiculos[i].Marca + " " + vehiculos[i].Modelo + ": " + vehiculos[i].AnioFabricacion);
            }
        }
    }
}

class Producto
{
    public string Nombre { get; set; }
    public int Cantidad { get; set; }
}

class Empleado
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
}

class Libro
{
    public string Titulo { get; set; }
    public string Categoria { get; set; }
}

class Vehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int AnioFabricacion { get; set; }
}
