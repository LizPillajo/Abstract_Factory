namespace AbstractFactoryConsola.Classes
{
    //Definición de clase abstracta Pizzería Primer nivel
    public abstract class Pizzeria
    {
        //Definición de productos (métodos) abstractos de la clase de primer nivel
        public abstract Pizza CrearPizza(string tipoPizza="");
        public abstract Empanada CrearEmpanada();
    }
}
