using System;

public abstract class Empleado
{

    public string PrimerNombre { get; set; }
    public string ApellidoPaterno { get; set; }
    public string NumeroSeguridadSocial { get; set; }

    public Empleado(string primerNombre, string apellidoPaterno, string numeroSeguridadSocial)
    {
        if (string.IsNullOrWhiteSpace(primerNombre))
            throw new ArgumentException("El primer nombre no puede estar vacío.");
        this.PrimerNombre = primerNombre;
        if (string.IsNullOrWhiteSpace(apellidoPaterno))
            throw new ArgumentException("El apellido paterno no puede estar vacío.");
        this.ApellidoPaterno = apellidoPaterno;
        if (string.IsNullOrWhiteSpace(numeroSeguridadSocial))
            throw new ArgumentException("El número de seguridad social no puede estar vacío.");
        this.NumeroSeguridadSocial = numeroSeguridadSocial;

    }

    public abstract decimal CalcularPago();
    public override string ToString()
    {
        return string.Format("Empleado: {0} {1} {2}", PrimerNombre, ApellidoPaterno, NumeroSeguridadSocial);
    }
}


