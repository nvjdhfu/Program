namespace MesaDePartesUGEL
{
    public static class Validaciones
    {
        public static bool EsDniValido(string dni)
        {
            return SoloDigitos(dni) && dni.Length == 8;
        }

        public static bool EsRucValido(string ruc)
        {
            return SoloDigitos(ruc) && ruc.Length == 11;
        }

        public static bool EsTelefonoValido(string telefono)
        {
            return SoloDigitos(telefono) && telefono.Length == 9;
        }

        public static bool EsCorreoValido(string correo)
        {
            if (!EsTextoValido(correo) || correo.Contains(" "))
            {
                return false;
            }
            int arroba = correo.IndexOf('@');
            int punto = correo.LastIndexOf('.');
            return arroba > 0 && punto > arroba + 1 && punto < correo.Length - 1;
        }

        public static bool EsTextoValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) && !texto.Contains("|");
        }

        private static bool SoloDigitos(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return false;
            }
            foreach (char c in texto)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}
