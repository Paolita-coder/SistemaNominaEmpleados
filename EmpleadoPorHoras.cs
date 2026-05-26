using System;
public class EmpleadoPorHoras : Empleado
{
    public decimal TarifaPorHora { get; set; }
    public decimal HorasTrabajadas { get; set; }
    public EmpleadoPorHoras(string primerNombre, string apellidoPaterno, string numeroSeguridadSocial, decimal tarifaPorHora, decimal horasTrabajadas)
        : base(primerNombre, apellidoPaterno, numeroSeguridadSocial)
    {
        this.TarifaPorHora = tarifaPorHora;
        this.HorasTrabajadas = horasTrabajadas;
    }
    public override decimal CalcularPago()
    {
        if (HorasTrabajadas <= 40)
            return TarifaPorHora * HorasTrabajadas;
        else
            return (TarifaPorHora * 40) + ((HorasTrabajadas - 40) * TarifaPorHora * 1.5m);
    }
    public override string ToString()
    {
        return string.Format("{0} | Tarifa por Hora: {1:C}, Horas Trabajadas: {2}", base.ToString(), TarifaPorHora, HorasTrabajadas);
    }
}