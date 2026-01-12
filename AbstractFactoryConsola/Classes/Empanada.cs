namespace AbstractFactoryConsola.Classes
{
    public abstract class Empanada
    {
        protected string _descripcion;
        public object Descripcion
        {
            get
            {
                //Define un objeto llamado _descripción para la empanada
                return _descripcion;
            }
        }
    }
}
