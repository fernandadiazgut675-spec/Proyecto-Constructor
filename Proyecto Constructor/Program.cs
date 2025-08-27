using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("nombre:");
            string nombre = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Modelo:");
            string Modelo = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Marca:");
            string Marca = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Numero:");
            string numero = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Peso:");
            string  peso = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Colores:");
            string color = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Almacenamiento:");
            string Almacenamiento  = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Color de Funda :");
            string colorFunda = Convert.ToString(Console.ReadLine());
            Acciones acc = new Acciones();
            
            acc.Mostrar();

       

    }
}
}
