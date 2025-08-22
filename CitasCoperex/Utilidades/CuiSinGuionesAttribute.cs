using CitasCoperex.Utilidades.Validators;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CitasCoperex.Utilidades
{
    /// <summary>
    /// Atributo de validación para CUI que verifica:
    /// - Formato correcto (13 dígitos)
    /// - Dígito verificador válido
    /// - Códigos de departamento y municipio válidos
    /// - Limpia automáticamente guiones y espacios
    /// </summary>
    public class CuiSinGuionesAttribute : ValidationAttribute
    {
        private readonly ICuiValidator _validator;
        private readonly bool _allowEmpty;

        /// <summary>
        /// Constructor del atributo de validación CUI
        /// </summary>
        /// <param name="allowEmpty">Si se permite que el campo esté vacío (por defecto true, usar [Required] por separado)</param>
        public CuiSinGuionesAttribute(bool allowEmpty = true)
        {
            _validator = new CuiValidator();
            _allowEmpty = allowEmpty;
            ErrorMessage = "El CUI debe ser válido (13 dígitos, sin guiones)";
        }

        public override bool IsValid(object? value)
        {
            // Si el valor es nulo o vacío
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return _allowEmpty; // Si se permite vacío, es válido; si no, es inválido
            }

            try
            {
                string cui = value.ToString()!.Trim();

                // Limpiar el CUI de cualquier guión, espacio o carácter no numérico
                string cuiLimpio = Regex.Replace(cui, @"[^0-9]", "");

                // Verificar formato básico primero (13 dígitos)
                if (!Regex.IsMatch(cuiLimpio, @"^\d{13}$"))
                {
                    return false;
                }

                return _validator.IsValid(cuiLimpio);
            }
            catch (FormatException)
            {
                // Error de formato en la validación
                return false;
            }
            catch (Exception)
            {
                // Cualquier otro error en la validación
                return false;
            }
        }

        public override string FormatErrorMessage(string name)
        {
            // Obtener información detallada del error si es posible
            return ErrorMessage ?? $"El campo {name} debe ser un CUI válido de 13 dígitos";
        }

        /// <summary>
        /// Versión mejorada que proporciona mensajes de error más específicos
        /// </summary>
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Si el valor es nulo o vacío
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                if (_allowEmpty)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("El CUI es obligatorio");
                }
            }

            try
            {
                string cui = value.ToString()!.Trim();

                // Limpiar el CUI
                string cuiLimpio = Regex.Replace(cui, @"[^0-9]", "");

                // Verificar formato básico
                if (string.IsNullOrEmpty(cuiLimpio))
                {
                    return new ValidationResult("El CUI debe contener al menos números");
                }

                if (cuiLimpio.Length != 13)
                {
                    return new ValidationResult($"El CUI debe tener exactamente 13 dígitos (tiene {cuiLimpio.Length})");
                }

                // Usar el validador completo y obtener información detallada
                var cuiInfo = _validator.GetCuiInfo(cuiLimpio);

                if (cuiInfo == null)
                {
                    return new ValidationResult("Error al validar el CUI");
                }

                if (!cuiInfo.EsValido)
                {
                    // Proporcionar el mensaje de error específico del validador
                    string mensajeError = !string.IsNullOrEmpty(cuiInfo.MensajeError)
                        ? cuiInfo.MensajeError
                        : "Por favor ingrese un CUI válido";

                    return new ValidationResult($"CUI inválido: {mensajeError}");
                }

                // CUI válido
                return ValidationResult.Success;
            }
            catch (FormatException ex)
            {
                return new ValidationResult($"Formato de CUI inválido: {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ValidationResult($"Error al validar CUI: {ex.Message}");
            }
        }
    }
}
