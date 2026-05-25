using System;

namespace Ejercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables generales
            string cedula, nombre;
            int tipoEmpleado;
            double horas, precioHora;

            // Variables de cálculo
            double salarioOrdinario;
            double aumento;
            double salarioBruto;
            double deduccionCCSS;
            double salarioNeto;

            // Variable para continuar
            string continuar = "S";

            // Estadísticas Operarios
            int cantOperarios = 0;
            double acumOperarios = 0;

            // Estadísticas Técnicos
            int cantTecnicos = 0;
            double acumTecnicos = 0;

            // Estadísticas Profesionales
            int cantProfesionales = 0;
            double acumProfesionales = 0;

            while (continuar.ToUpper() == "S")
            {
                Console.WriteLine("===== REGISTRO DE EMPLEADO =====");

                Console.Write("Digite la cédula: ");
                cedula = Console.ReadLine()!;

                Console.Write("Digite el nombre del empleado: ");
                nombre = Console.ReadLine()!;

                Console.WriteLine("\nTipo de empleado");
                Console.WriteLine("1 - Operario");
                Console.WriteLine("2 - Técnico");
                Console.WriteLine("3 - Profesional");

                Console.Write("Digite el tipo de empleado: ");
                tipoEmpleado = int.Parse(Console.ReadLine()!);

                Console.Write("Digite la cantidad de horas laboradas: ");
                horas = double.Parse(Console.ReadLine()!);

                Console.Write("Digite el salario por hora: ");
                precioHora = double.Parse(Console.ReadLine()!);

                // Salario ordinario
                salarioOrdinario = horas * precioHora;

                // Calcular aumento
                if (tipoEmpleado == 1)
                {
                    aumento = salarioOrdinario * 0.15;
                }
                else if (tipoEmpleado == 2)
                {
                    aumento = salarioOrdinario * 0.10;
                }
                else
                {
                    aumento = salarioOrdinario * 0.05;
                }

                // Salario bruto
                salarioBruto = salarioOrdinario + aumento;

                // Deducción CCSS
                deduccionCCSS = salarioBruto * 0.0917;

                // Salario neto
                salarioNeto = salarioBruto - deduccionCCSS;

                // Mostrar resultados
                Console.WriteLine("\n===== RESULTADOS =====");

                Console.WriteLine("Cédula: " + cedula);
                Console.WriteLine("Nombre Empleado: " + nombre);

                if (tipoEmpleado == 1)
                {
                    Console.WriteLine("Tipo Empleado: Operario");
                }
                else if (tipoEmpleado == 2)
                {
                    Console.WriteLine("Tipo Empleado: Técnico");
                }
                else
                {
                    Console.WriteLine("Tipo Empleado: Profesional");
                }

                Console.WriteLine("Salario por Hora: " + precioHora);
                Console.WriteLine("Cantidad de Horas: " + horas);
                Console.WriteLine("Salario Ordinario: " + salarioOrdinario);
                Console.WriteLine("Aumento: " + aumento);
                Console.WriteLine("Salario Bruto: " + salarioBruto);
                Console.WriteLine("Deducción CCSS: " + deduccionCCSS);
                Console.WriteLine("Salario Neto: " + salarioNeto);

                // Estadísticas
                if (tipoEmpleado == 1)
                {
                    cantOperarios++;
                    acumOperarios += salarioNeto;
                }
                else if (tipoEmpleado == 2)
                {
                    cantTecnicos++;
                    acumTecnicos += salarioNeto;
                }
                else
                {
                    cantProfesionales++;
                    acumProfesionales += salarioNeto;
                }

                Console.Write("\n¿Desea registrar otro empleado? (S/N): ");
                continuar = Console.ReadLine()!;

                Console.WriteLine();
            }

            // Promedios
            double promOperarios = 0;
            double promTecnicos = 0;
            double promProfesionales = 0;

            if (cantOperarios > 0)
            {
                promOperarios = acumOperarios / cantOperarios;
            }

            if (cantTecnicos > 0)
            {
                promTecnicos = acumTecnicos / cantTecnicos;
            }

            if (cantProfesionales > 0)
            {
                promProfesionales = acumProfesionales / cantProfesionales;
            }

            // Mostrar estadísticas finales
            Console.WriteLine("\n===== ESTADÍSTICAS FINALES =====");

            Console.WriteLine("\nOPERARIOS");
            Console.WriteLine("Cantidad Empleados: " + cantOperarios);
            Console.WriteLine("Acumulado Salario Neto: " + acumOperarios);
            Console.WriteLine("Promedio Salario Neto: " + promOperarios);

            Console.WriteLine("\nTÉCNICOS");
            Console.WriteLine("Cantidad Empleados: " + cantTecnicos);
            Console.WriteLine("Acumulado Salario Neto: " + acumTecnicos);
            Console.WriteLine("Promedio Salario Neto: " + promTecnicos);

            Console.WriteLine("\nPROFESIONALES");
            Console.WriteLine("Cantidad Empleados: " + cantProfesionales);
            Console.WriteLine("Acumulado Salario Neto: " + acumProfesionales);
            Console.WriteLine("Promedio Salario Neto: " + promProfesionales);

            Console.WriteLine("\nPrograma finalizado...");
            Console.ReadKey();
        }
    }
}