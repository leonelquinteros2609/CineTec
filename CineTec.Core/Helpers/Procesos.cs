using System;
using System.Globalization;

namespace CineTec.Core.Helpers
{
    public class Procesos
    {
        public static string? ParseFechaFlexible(string? fechaTexto)
        {
            if (string.IsNullOrWhiteSpace(fechaTexto))
                return null;

            fechaTexto = fechaTexto.Trim();

            string[] formatos = new[]
            {
                // Solo Fecha dd/mm/yyyy o dd-mm-yyyy o yyyy-mm-dd
                "d-M-yyyy",
                "dd-MM-yyyy",
                "yyyy-MM-dd",
                "yyyy/MM/dd",
                "d/M/yyyy",
                "dd/MM/yyyy",

                // Fecha y hora
                "d-M-yyyy h:mm:ss tt",
                "d-M-yyyy H:mm:ss",
                "d-M-yyyy HH:mm:ss",
                "dd-MM-yyyy HH:mm:ss",
                "dd-MM-yyyy h:mm:ss tt",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss",

                // mm/dd/yyyy
                "M-d-yyyy",
                "MM-dd-yyyy",
                "M/d/yyyy",
                "MM/dd/yyyy"
            };

            var cultura = new CultureInfo("es-BO");

            foreach (var formato in formatos)
            {
                if (DateTime.TryParseExact(fechaTexto, formato, cultura, DateTimeStyles.None, out DateTime resultado) ||
                    DateTime.TryParseExact(fechaTexto, formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out resultado))
                {
                    return resultado.ToString("yyyy-MM-dd");
                }
            }

            if (DateTime.TryParse(fechaTexto, out DateTime generalResult))
            {
                return generalResult.ToString("yyyy-MM-dd");
            }

            return null;
        }
    }
}
