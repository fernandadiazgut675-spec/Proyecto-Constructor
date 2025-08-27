using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Server;

namespace Proyecto_Constructor
{
    internal class Acciones
    {
        public Acciones(string nombre, string modelo, string marca, int numero, double peso, string color, double almacenamiento, string colorFunda)
        {
            this.nombre = nombre;
            Modelo = modelo;
            Marca = marca;
            this.numero = numero;
            this.peso = peso;
            this.color = color;
            this.almacenamiento = almacenamiento;
            this.colorFunda = colorFunda;
        }

        public string nombre { get; set; }
        public String Modelo { get; set; }
        public string Marca { get; set; }
        public int numero { get; set; }

        public double peso { get; set; }
        public string color { get; set; }
        public double almacenamiento { get; set; }
        public string colorFunda { get; set; }


    
    public void Mostrar() 
        {
            Console.WriteLine( $"nombre{nombre}iphone");
            Console.WriteLine($"Modelo {Modelo}15pro");
            Console.WriteLine($"Marca {Marca}iphone");
            Console.WriteLine($"Numero {numero}777258618");
            Console.WriteLine($"Modelo {Modelo}15pro");
            Console.WriteLine($"Marca{Marca}iphone");
            Console.WriteLine($"peso  {peso }1.5");
            Console.WriteLine($"color  {color }gris");
            Console.WriteLine($"almacenamiento {almacenamiento}256Gb");
            Console.WriteLine($"Color de funda  {colorFunda}Rosa");
        }
    }
}
