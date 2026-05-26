using System;
class Program
{
    static void Main(string[] args)
    {
        List<Empleado> empleados = new List<Empleado>();
        empleados.Add(new EmpleadoAsalariado("Paola", "Piantini", "395-12-4585", 500.00m));
        empleados.Add(new EmpleadoPorHoras("Luis", "Mata", "092-71-6782", 20.00m, 50m));
        empleados.Add(new EmpleadoPorComision("Marino", "Ubiera", "945-23-3051", 50000.00m, 0.10m));
        empleados.Add(new EmpleadoAsalariadoPorComision("Martha", "Pena", "120-05-2398", 8000.00m, 0.08m, 550.00m));
        Console.WriteLine("======= REPORTE SEMANAL DE NOMINA =======");
        Console.WriteLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"));
        Console.WriteLine("==========================================\n");
        foreach (Empleado empleado in empleados)
        {
            Console.WriteLine(empleado.ToString());
            Console.WriteLine("Pago: {0:C}\n", empleado.CalcularPago());
        }
        Console.Write("¿Desea actualizar algún empleado? (s/n): ");
        string respuesta = Console.ReadLine();
        if (respuesta == "s")
        {
            Console.Write("Ingrese el número del empleado (1-4): ");
            int indice = int.Parse(Console.ReadLine()) - 1;
            Empleado seleccionado = empleados[indice];
            if (seleccionado is EmpleadoAsalariado emp)
            {
                Console.Write("Nuevo salario semanal: ");
                emp.SalarioSemanal = decimal.Parse(Console.ReadLine());
            }
            else if (seleccionado is EmpleadoPorHoras empH)
            {
                Console.Write("Nuevas horas trabajadas: ");
                empH.HorasTrabajadas = decimal.Parse(Console.ReadLine());
            }
            else if (seleccionado is EmpleadoAsalariadoPorComision empAC)
            {
                Console.Write("Nuevo salario base: ");
                empAC.SalarioBase = decimal.Parse(Console.ReadLine());
            }
            else if (seleccionado is EmpleadoPorComision empC)
            {
                Console.Write("Nuevas ventas brutas: ");
                empC.VentasBrutas = decimal.Parse(Console.ReadLine());
            }
            Console.WriteLine("\n--- Datos actualizados ---");
            Console.WriteLine(seleccionado);
            Console.WriteLine("Nuevo pago: {0:C}", seleccionado.CalcularPago());
        }
    }
}
