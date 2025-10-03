using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndiceDeMasaCorporal.Console
{
    internal class Program
    {
        static void Main(string[] args)

        {// Se crea un objeto de la clase IMC llamado 'persona'
            IMC persona = new IMC();

            //se llaman a los metodos de las clases
            persona.PedirDatos();
            persona.CalcularIMC();
            persona.CondicionPersona();
        }
    }
}public class IMC   // Clase que maneja el cálculo y evaluación del IMC
{
    double estatura=0;
    double peso=0;
    double imc = 0;
    public void PedirDatos()
    {
        Console.WriteLine("Cual es tu peso en kg");
        peso = double.Parse(Console.ReadLine());
        Console.WriteLine("Cual es tu estatura en metros");
        estatura = double.Parse(Console.ReadLine());
    }
    public void CalcularIMC() // Método para calcular el IMC
    {

        imc = peso / (Math.Pow(estatura, 2));
        Console.WriteLine(imc);
    }
    public void CondicionPersona()  // Método para determinar la condición de la persona según el IMC
    {
        if (imc < 18.5 && imc > 0)
        {
            Console.WriteLine("Peso bajo");
        }
        else if (18.5 < imc && imc < 25)
        {
            Console.WriteLine("Peso normal");
        }
        else if (imc > 25 && imc < 30)
        {
            Console.WriteLine("Sobrepeso");
        }
        else if (imc > 30 && imc < 40)
        {
            Console.WriteLine("Obesidad");
        }
        else if (imc >= 40)
        {
            Console.WriteLine("Obesidad extrema");
        }
        else
        {
            Console.WriteLine("Ingrese un valor correcto");
        }
    }





}
