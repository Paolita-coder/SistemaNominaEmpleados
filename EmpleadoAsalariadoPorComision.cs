using System;
public class EmpleadoAsalariadoPorComision : EmpleadoPorComision
{
    public decimal SalarioBase { get; set; }
    public EmpleadoAsalariadoPorComision(string primerNombre, string apellidoPaterno, string numeroSeguridadSocial, decimal ventasBrutas, decimal tarifaDeComision, decimal salarioBase)
        : base(primerNombre, apellidoPaterno, numeroSeguridadSocial, ventasBrutas, tarifaDeComision)
    {
        this.SalarioBase = salarioBase;
    }
    public override decimal CalcularPago()
    {
        return base.CalcularPago() + (SalarioBase * 1.1m);
    }
    public override string ToString()
    {
        return string.Format("{0} | Salario Base: {1:C}", base.ToString(), SalarioBase);
    }
}
