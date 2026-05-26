using System;
public class EmpleadoAsalariado : Empleado
{
    public decimal SalarioSemanal { get; set; }
    public EmpleadoAsalariado(string primerNombre, string apellidoPaterno, string numeroSeguridadSocial, decimal salarioSemanal)
        : base(primerNombre, apellidoPaterno, numeroSeguridadSocial)
    {
        if (salarioSemanal < 0)
            throw new ArgumentException("El salario semanal no puede ser negativo.");
        this.SalarioSemanal = salarioSemanal;
    }
    public override decimal CalcularPago()
    {
        return SalarioSemanal;
    }
    public override string ToString()
    {
        return string.Format("{0} | Salario Semanal: {1:C}", base.ToString(), SalarioSemanal);
    }
}