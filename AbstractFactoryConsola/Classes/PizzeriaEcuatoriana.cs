namespace AbstractFactoryConsola.Classes{

    public class PizzeriaEcuatoriana : Pizzeria{

        public override Pizza CrearPizza(String tipoPizza = ""){

            if (tipoPizza == ""){
                return new PizzaDeCuy();
            }else{
                return new PizzaDePeperoni();
            }
        }

        public override Empanada CrearEmpanada(){
            return new EmpanadaDeViento();
        }
    }
}