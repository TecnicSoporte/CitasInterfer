namespace CitasCoperex.Utilidades
{
    public class CuiRequeridoAttribute: CuiSinGuionesAttribute
    {
        public CuiRequeridoAttribute() : base(allowEmpty: false)
        {
            ErrorMessage = "El CUI es obligatorio y debe ser válido";
        }
    }
}
