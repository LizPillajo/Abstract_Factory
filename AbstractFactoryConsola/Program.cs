using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AbstractFactoryConsola.Classes;

namespace AbstractFactoryConsola.Classes
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Pizzeria factory; //Instancia factory abstracta Pizzería
            string opcion, opcion2;

            do
            {

                Console.Clear();
                Console.WriteLine("Fábrica de Pizzas\n\n");
                Console.WriteLine("¿Qué origen de pizza deseas?\n");
                Console.WriteLine("1. Italiana\n2. Ecuatoriana\n0. Salir\n");

                opcion = Console.ReadLine(); //Selección de usuario

                switch (opcion)
                {
                    case "1": //Italiana

                        Console.WriteLine("¿Qué tipo de pizza deseas?\n");
                        Console.WriteLine("1. Clásica\n2. Napolitana\n3. Empanada\n0. Regresar\n");

                        opcion2 = Console.ReadLine(); //Selección del usuario

                        factory = new PizzeriaItaliana(); //Instancia abstracta Pizzeria Italiana

                        switch (opcion2)
                        {
                            case "1":
                                Pizza pizzaC = factory.CrearPizza(); //Instancia concreta Pizza Clásica
                                Console.WriteLine($"Pizza: {pizzaC.Descripcion}");
                                break;
                            case "2":
                                Pizza pizzaN = factory.CrearPizza("nap"); //Instancia concreta Pizza Napolitana
                                Console.WriteLine($"Pizza: {pizzaN.Descripcion}");
                                break;
                            case "3":
                                Empanada empanada = factory.CrearEmpanada(); //Instancia concreta Empanada
                                Console.WriteLine($"Empanada: {empanada.Descripcion}");
                                break;
                        }
                        Console.ReadKey();
                        break;
                    case "2": //Ecuatoriana (pendiente)
                        
                        Console.WriteLine("¿Qué tipo de pizza deseas?\n");
                        Console.WriteLine("1. Cuy\n2. Peperoni\n3. Empanada\n0. Regresar\n");

                        opcion2 = Console.ReadLine(); //Selección del usuario

                        factory = new PizzeriaEcuatoriana(); //Instancia abstracta Pizzeria Ecuatoriana

                        switch (opcion2)
                        {
                            case "1":
                                Pizza pizzaC = factory.CrearPizza(); //Instancia concreta Pizza de Cuy
                                Console.WriteLine($"Pizza: {pizzaC.Descripcion}");
                                break;
                            case "2":
                                Pizza pizzaP = factory.CrearPizza("pep"); //Instancia concreta Pizza de Peperoni
                                Console.WriteLine($"Pizza: {pizzaP.Descripcion}");
                                break;
                            case "3":
                                Empanada empanada = factory.CrearEmpanada(); //Instancia concreta Empanada de Viento
                                Console.WriteLine($"Empanada: {empanada.Descripcion}");
                                break;
                        }
                        Console.ReadKey();
                        break;
                }
            }
            while (opcion != "0");

        }
    }
}
