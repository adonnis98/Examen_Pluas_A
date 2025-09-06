using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Pluas_A.Models
{
    [Table("Futbolistas")]
    public class Futbolista
    {
        private string? nombre;
        private string? apellido;
        private DateTime dateTime;
        private string? numeroCamisa;

        public Futbolista(string nombres, string apellidos, DateTime fechaNacimiento, string posicion, int golesAnotados, decimal valorMercado, int numeroCamisa)
        {
            Nombres = nombres;
            Apellidos = apellidos;
            FechaNacimiento = fechaNacimiento;
            Posicion = posicion;
            GolesAnotados = golesAnotados;
            ValorMercado = valorMercado;
            Edad = CalcularEdad(fechaNacimiento);
            NumeroCamisa = numeroCamisa;
        }

        public Futbolista(string? nombre, string? apellido, DateTime dateTime, string? posicion, int golesAnotados, decimal valorMercado, string? numeroCamisa)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.dateTime = dateTime;
            Posicion = posicion;
            GolesAnotados = golesAnotados;
            ValorMercado = valorMercado;
            this.numeroCamisa = numeroCamisa;
        }

        private int CalcularEdad(DateTime fechaNacimiento)
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > hoy.AddYears(-edad))
            {
                edad--;
            }
            return edad;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int FutbolistaId { get; set; }

        [Required]
        [Column("NOMBRES")]
        [MaxLength(100)]
        public string Nombres { get; set; }

        [Required]
        [Column("APELLIDOS")]
        [MaxLength(100)]
        public string Apellidos { get; set; }

        [Required]
        [Column("FechaNacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [Column("POSICIÓN")]
        [MaxLength(100)]
        public string Posicion { get; set; }

        [Required]
        [Column("GOLES_ANOTADOS")]
        [MaxLength(100)]
        public int GolesAnotados { get; set; }

        [Required]
        [Column("VALOR_MERCADO")]
        [DataType("Decimaal(10,2)")]
        public decimal ValorMercado { get; set; }


        public int Edad { get; set; }

        [Required]
        [Column("NUMERO_CAMISA")]
        [MaxLength(100)]
        public int NumeroCamisa { get; set; }

        public void Imprimirfutbolista()
        {
            Console.WriteLine($"ID: {FutbolistaId}");
            Console.WriteLine($"Nombres: {Nombres}");
            Console.WriteLine($"Apellidos: {Apellidos}");
            Console.WriteLine($"Fecha de Nacimiento: {FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Posicion: {Posicion}");
            Console.WriteLine($"Goles Anotados: {GolesAnotados}");
            Console.WriteLine($"Valor al MEcado: {ValorMercado}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Numero de Camisa: {NumeroCamisa}");
        }
    }
}
