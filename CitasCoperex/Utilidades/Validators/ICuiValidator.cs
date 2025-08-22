namespace CitasCoperex.Utilidades.Validators
{
    public interface ICuiValidator: IValidator
    {
        /// <summary>
        /// Obtiene información detallada del departamento y municipio basado en el CUI
        /// </summary>
        CuiInfo? GetCuiInfo(string cui);
    }
}
