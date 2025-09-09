namespace Evaluacion.consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadLitros;
            for (int contadorDias = 1; contadorDias < 7; contadorDias++)
            {
                Console.WriteLine($"Dia {contadorDias}");

                do
                {
                    Console.WriteLine("Tipos de combustibles");
                    Console.WriteLine("1-Premium");
                    Console.WriteLine("2-Super");
                    Console.Write("Ingrese el tipo de combustible que se utilizó: ");
                  
                    if (int.TryParse(Console.ReadLine(), out int opcionCombustible))
                    {
                        if (opcionCombustible==1 || opcionCombustible==2)
                        {
                            Console.WriteLine("Ingrese la cantidad de litros cargados: ");
                        }
                        else
                        {
                            Console.WriteLine("Las opciones deben ser entre 1 y 2");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Se produjo un error!!");
                    }
                }
                while (true);
            }
        }
    }
}
