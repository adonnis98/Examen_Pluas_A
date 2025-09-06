using Examen_Pluas_A.Models;
using Examen_Pluas_A.Context;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using Microsoft.Extensions.Primitives;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

Menu();
static void Menu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Seleccione una opción:");
        Console.WriteLine("1. Agregar a un Futbolista: ");
        Console.WriteLine("2. Buscar Futbolista por id: ");
        Console.WriteLine("3. Listar Futbolistas: ");
        Console.WriteLine("4. Actualizar datos de Futbolista: ");
        Console.WriteLine("5. Eliminar Futbolista: ");
        Console.WriteLine("0. Salir");
        Console.WriteLine("Seleccione una opción: ");
        string opcion = Console.ReadLine();
        switch (opcion)
        {
            case "1":
                AgregarFutbolista();
                break;
            case "2":
                BuscarFutbolista();
                break;
            case "3":
                ListarFutbolista();
                break;
            case "4":
                ActualizarFutbolista();
                break;
            case "5":
                EliminarFutbolista();
                break;
            case "0":
                return;
                break;
            default:
                Console.WriteLine("Opción no válida, intente de nuevo.");
                break;
        }

    }
}

static void EliminarFutbolista()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("=        Eliminar un Futbolista       =");
    Console.WriteLine("==================================");
    string nombre = Console.ReadLine();
    var db = new Context_Examen();
    var futbolista = db.Futbolistas.FirstOrDefault(p => p.Nombres == nombre);
    if (futbolista != null)
    {
        db.Futbolistas.Remove(futbolista);
        db.SaveChanges();
        Console.WriteLine($"El futbolista con nombre {nombre} ha sido eliminado.");
    }
    else
    {
        Console.WriteLine($"No se encontró un futbolista con el nombre {nombre}.");
    }
    Console.ReadLine();
}

static void ActualizarFutbolista()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("=  Actualizar datos de un futbolista  =");
    Console.WriteLine("==================================");
    string nombre = Console.ReadLine();
    var db = new Context_Examen();
    var futbolista = db.Futbolistas.FirstOrDefault(p => p.Nombres == nombre);
    if (futbolista != null)
    {
        Console.WriteLine("Ingrese el nuevo nombre: ");
        futbolista.Nombres = Console.ReadLine();
        Console.WriteLine("Ingrese el nuevo apellido: ");
        futbolista.Apellidos = Console.ReadLine();
        Console.WriteLine("Ingrese la nueva posicion: ");
        futbolista.Posicion = Console.ReadLine();
        Console.WriteLine("Ingrese la nueva edad: ");
        futbolista.Edad = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingrese la nueva fecha de nacimiento (yyyy-MM-dd): ");
        futbolista.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());
        Console.WriteLine("Ingrese el valor del futbolista: ");
        futbolista.ValorMercado = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Ingrese la nueva edad del futbolista: ");
        int edad = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el nuevo numero de camisa asignado: ");
        string numeroCamisa = Console.ReadLine();
        db.SaveChanges();
        Console.WriteLine($"Los datos del futbolista con nombre {futbolista.Nombres} han sido actualizados.");
    }
    else
    {
        Console.WriteLine($"Los datos del perro con nombre  {futbolista.Nombres}  han sido actualizados.");
    }
    Console.ReadLine();
}

static void ListarFutbolista()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("=       Listado de futbolistas        =");
    Console.WriteLine("==================================");
    var db = new Context_Examen();

    var Futbolista = db.Futbolistas.ToList();
    foreach (var Futbolistas in Futbolista)
    {
        Futbolistas.Imprimirfutbolista();
        Console.WriteLine("-------------------------------");
    }
    Console.ReadLine();
}

static void BuscarFutbolista()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("=       Buscar futbolista por Nombre      =");
    Console.WriteLine("==================================");
    string nombre = Console.ReadLine();
    var db = new Context_Examen();
    var Futbolista = db.Futbolistas.FirstOrDefault(p => p.Nombres == nombre);
    if (Futbolista != null)
    {
        Futbolista.Imprimirfutbolista();
    }
    else
    {
        Console.WriteLine($"No se encontró al futbolista con el nombre {nombre}.");
    }
    Console.ReadLine();
}

static void AgregarFutbolista()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("=       Gestión de Futbolistas    =");
    Console.WriteLine("==================================");
    Console.Write("Ingrese el nombre que desee Asignar: ");
    string nombre = Console.ReadLine();
    Console.WriteLine();
    Console.Write("Ingrese el apellido que desee asignar: ");
    string apellido = Console.ReadLine();
    Console.Write("Ingrese la fecha de nacimineto (YYYY-MM-DD): ");
    DateTime fechaNacimiento = DateTime.Parse(Console.ReadLine());
    Console.Write("Ingrese la posicion asignada: ");
    string posicion = Console.ReadLine();
    Console.Write("Ingrese la cantidad de goles anotados: ");
    int golesAnotados = int.Parse(Console.ReadLine());
    Console.Write("Ingrese el valor del futbolista: ");
    decimal valorMercado = Convert.ToDecimal(Console.ReadLine());
    Console.Write("Ingrese el NUmero de camisa asignado: ");
    string numeroCamisa = Console.ReadLine();

    Futbolista objFutbolistas = new Futbolista(nombre, apellido, Convert.ToDateTime(fechaNacimiento), posicion, golesAnotados,valorMercado, numeroCamisa );
    var db = new Context_Examen();
    db.Futbolistas.Add(objFutbolistas);
    db.SaveChanges();
    Console.WriteLine($"El Futbolista {nombre}  {apellido} ha sido agregado con éxito.");
    Console.ReadLine();

}