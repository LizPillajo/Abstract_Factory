namespace AbstractFactoryConsola.Classes
{
    public class PizzeriaItaliana : Pizzeria
    {
        //Método (interfaz) para  crear pizzas
        public override Pizza CrearPizza(string tipoPizza = "")
        {
            if (tipoPizza == "")
            {
                return new PizzaClasica();
            }
            else
            {
                return new PizzaNapolitana();
            }
        }

        //Método (interfaz) para  crear empanadas
        public override Empanada CrearEmpanada()
        {
            return new EmpanadaCapresse();
        }
    }
}
