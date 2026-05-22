using System;

namespace TrabajoAMano
{
    //Codigo trabajado en clases para practicar la instanciacion
    public class empleado
    {
        public virtual double CalcularSalario()
        {
            return 0;
        }
    }
    public class empleadofijo : empleado
    {
        public override double CalcularSalario()
        {
            return 30000;
        }
    }
    public class empleadoporhora: empleado
    {
        public override double CalcularSalario()
        {
            return 160 * 300;
        }
    }
    class program
    {
        static void Main(string[] args)
        {
            empleadofijo emp1= new empleadofijo();
            empleadoporhora emp2= new empleadoporhora();

            double resultado1 = emp1.CalcularSalario();
            double resultado2= emp2.CalcularSalario();

            Console.WriteLine("Empleado fijo: "+ resultado1);
            Console.WriteLine("Empleado por hora: " + resultado2);

        }
        
    }

}