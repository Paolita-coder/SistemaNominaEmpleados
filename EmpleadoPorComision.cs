using System;
public class EmpleadoPorComision : Empleado
{
    public decimal VentasBrutas { get; set; }
    public decimal TarifaDeComision { get; set; }
    public EmpleadoPorComision(string primerNombre, string apellidoPaterno, string numeroSeguridadSocial, decimal ventasBrutas, decimal tarifaDeComision)
        : base(primerNombre, apellidoPaterno, numeroSeguridadSocial)
    {
        this.VentasBrutas = ventasBrutas;
        this.TarifaDeComision = tarifaDeComision;
    }
    public override decimal CalcularPago()
    {
        return VentasBrutas * TarifaDeComision;
    }
    public override string ToString()
    {
        return string.Format("{0} | Ventas Brutas: {1:C}, Tarifa de Comisión: {2:P}", base.ToString(), VentasBrutas, TarifaDeComision);
    }
}
