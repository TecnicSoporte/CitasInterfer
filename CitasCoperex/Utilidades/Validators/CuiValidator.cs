using System.Text.RegularExpressions;

namespace CitasCoperex.Utilidades.Validators
{
    public class CuiValidator : ICuiValidator
    {
        private static readonly Regex _expression = new("[0-9]{13}", RegexOptions.Compiled);

        // Nombres de departamentos de Guatemala
        private static readonly string[] _departamentos = new string[]
        {
            "Guatemala",        // 01
            "El Progreso",      // 02
            "Sacatepéquez",     // 03
            "Chimaltenango",    // 04
            "Escuintla",        // 05
            "Santa Rosa",       // 06
            "Sololá",           // 07
            "Totonicapán",      // 08
            "Quetzaltenango",   // 09
            "Suchitepéquez",    // 10
            "Retalhuleu",       // 11
            "San Marcos",       // 12
            "Huehuetenango",    // 13
            "Quiché",           // 14
            "Baja Verapaz",     // 15
            "Alta Verapaz",     // 16
            "Petén",            // 17
            "Izabal",           // 18
            "Zacapa",           // 19
            "Chiquimula",       // 20
            "Jalapa",           // 21
            "Jutiapa"           // 22
        };

        // Cantidad de municipios por departamento
        private static readonly int[] _stateCityCounts = new int[]
        {
            17, // 01 - Guatemala
            8,  // 02 - El Progreso
            16, // 03 - Sacatepéquez
            16, // 04 - Chimaltenango
            13, // 05 - Escuintla
            14, // 06 - Santa Rosa
            19, // 07 - Sololá
            8,  // 08 - Totonicapán
            24, // 09 - Quetzaltenango
            21, // 10 - Suchitepéquez
            9,  // 11 - Retalhuleu
            30, // 12 - San Marcos
            32, // 13 - Huehuetenango
            21, // 14 - Quiché
            8,  // 15 - Baja Verapaz
            17, // 16 - Alta Verapaz
            14, // 17 - Petén
            5,  // 18 - Izabal
            11, // 19 - Zacapa
            11, // 20 - Chiquimula
            7,  // 21 - Jalapa
            17  // 22 - Jutiapa
        };

        /// <summary>
        /// Verifica que el formato del CUI sea el correcto.
        /// </summary>
        /// <param name="cui">Código Único de Identificación.</param>
        /// <returns>true si el cui cuenta con exactamente 13 dígitos, false en caso contrario.</returns>
        /// <exception cref="ArgumentNullException">Si el parámetro cui es nulo.</exception>
        public bool HasValidFormat(string cui)
        {
            if (cui == null)
                throw new ArgumentNullException(nameof(cui));

            return _expression.IsMatch(cui);
        }

        /// <summary>
        /// Verifica que el CUI sea válido según el formato especificado por RENAP.
        /// </summary>
        /// <param name="cui">Código Único de Identificación.</param>
        /// <returns>true si el CUI cumple con un formato válido, false en caso contrario.</returns>
        /// <exception cref="ArgumentNullException">Si el parámetro cui es nulo.</exception>
        /// <exception cref="FormatException">Si el parámetro cui no posee exactamente 13 dígitos.</exception>
        public bool IsValid(string cui)
        {
            if (cui == null)
                throw new ArgumentNullException(nameof(cui));

            if (!HasValidFormat(cui))
                throw new FormatException("El CUI debe tener exactamente 13 dígitos y no puede contener espacios en blanco, signos de puntuación ni letras.");

            return ValidateCuiInternal(cui).EsValido;
        }

        /// <summary>
        /// Obtiene información detallada del CUI incluyendo departamento y municipio.
        /// </summary>
        /// <param name="cui">Código Único de Identificación.</param>
        /// <returns>Información detallada del CUI o null si es inválido.</returns>
        public CuiInfo? GetCuiInfo(string cui)
        {
            if (string.IsNullOrWhiteSpace(cui))
                return null;

            return ValidateCuiInternal(cui);
        }

        /// <summary>
        /// Valida el CUI y retorna información detallada.
        /// </summary>
        private CuiInfo ValidateCuiInternal(string cui)
        {
            var info = new CuiInfo { Cui = cui };

            try
            {
                if (!HasValidFormat(cui))
                {
                    info.MensajeError = "El CUI debe tener exactamente 13 dígitos";
                    return info;
                }

                // Separar los dígitos en grupos
                string cuiNumber = cui.Substring(0, 8);
                string checker = cui.Substring(8, 1);
                string stateCodeString = cui.Substring(9, 2);
                string cityCodeString = cui.Substring(11, 2);

                // Obtener valores numéricos
                int stateCode = int.Parse(stateCodeString);
                int cityCode = int.Parse(cityCodeString);
                int checkerCode = int.Parse(checker);

                info.Numero = cuiNumber;
                info.DigitVerificador = checkerCode;
                info.CodigoDepartamento = stateCode;
                info.CodigoMunicipio = cityCode;

                // Validar códigos de departamento y municipio
                if (stateCode == 0 || cityCode == 0)
                {
                    //info.MensajeError = "Código de departamento o municipio incorrectos";
                    return info;
                }

                if (stateCode > _stateCityCounts.Length)
                {
                    // info.MensajeError = "Código de departamento fuera del rango";
                    return info;
                }

                if (cityCode > _stateCityCounts[stateCode - 1])
                {
                    //info.MensajeError = "Código de municipio incorrecto para el departamento";
                    return info;
                }

                // Asignar nombre del departamento
                info.NombreDepartamento = _departamentos[stateCode - 1];

                // Verificar el correlativo con base en algoritmo del complemento 11
                int total = 0;
                for (int i = 0; i < cuiNumber.Length; i++)
                {
                    total += (cuiNumber[i] - '0') * (i + 2);
                }

                int modulus = total % 11;
                info.EsValido = checkerCode == modulus;

                if (!info.EsValido)
                {
                    info.MensajeError = $"CUI incorrecto.";
                }

                return info;
            }
            catch (Exception ex)
            {
                info.MensajeError = $"Error al validar CUI: {ex.Message}";
                return info;
            }
        }
    }
}
