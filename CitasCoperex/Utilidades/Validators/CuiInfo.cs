namespace CitasCoperex.Utilidades.Validators
{
    public class CuiInfo
    {
        public string Cui { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public int DigitVerificador { get; set; }
        public int CodigoDepartamento { get; set; }
        public int CodigoMunicipio { get; set; }
        public string NombreDepartamento { get; set; } = string.Empty;
        public bool EsValido { get; set; }
        public string? MensajeError { get; set; }
    }
}
