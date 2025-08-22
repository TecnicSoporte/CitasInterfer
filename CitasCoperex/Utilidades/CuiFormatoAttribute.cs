using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CitasCoperex.Utilidades
{
    public class CuiFormatoAttribute : ValidationAttribute
    {
        public CuiFormatoAttribute()
        {
            ErrorMessage = "El CUI debe contener solo números (13 dígitos, sin guiones)";
        }

        public override bool IsValid(object? value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return true; // Si es Requerido, esa validación se maneja por separado

            string cui = value.ToString()!.Trim();

            // Limpiar y verificar solo formato
            string cuiLimpio = Regex.Replace(cui, @"[^0-9]", "");
            return Regex.IsMatch(cuiLimpio, @"^\d{13}$");
        }
    }
}
