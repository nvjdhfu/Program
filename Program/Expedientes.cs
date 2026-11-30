using System;

namespace MesaDePartesUGEL
{
    public static class Expedientes
    {
        public const int MAX = 500;

        public static readonly string[] Oficinas =
            { "Administración", "AGP", "AGI", "Dirección", "Asesoría", "Personal" };

        public static readonly int[] Codigos = new int[MAX];
        public static readonly string[] Tipos = new string[MAX];
        public static readonly string[] Nombres = new string[MAX];
        public static readonly string[] Documentos = new string[MAX];
        public static readonly string[] Direcciones = new string[MAX];
        public static readonly string[] Telefonos = new string[MAX];
        public static readonly string[] Correos = new string[MAX];
        public static readonly string[] Asuntos = new string[MAX];
        public static readonly int[] OficinasDestino = new int[MAX];
        public static readonly int[] Folios = new int[MAX];
        public static readonly string[] Fechas = new string[MAX];

        public static int Cantidad = 0;

        public static void RegistrarExpediente()
        {
            if (Cantidad >= MAX)
            {
                Console.WriteLine("Capacidad llena. No se pueden registrar más expedientes.");
                return;
            }

            Console.WriteLine("\n--- Registro de expediente ---");
            string tipo = LeerTipo();
            string nombre = tipo == "Natural"
                ? LeerTexto("Apellidos y nombres: ")
                : LeerTexto("Razón social: ");
            string documento = LeerDocumento(tipo);
            string direccion = LeerTexto("Dirección: ");
            string telefono = LeerTelefono();
            string correo = LeerCorreo();
            string asunto = LeerTexto("Asunto del pedido: ");
            int oficina = LeerOficina();
            int folios = LeerFolios();

            int codigo = GenerarCodigo();

            Codigos[Cantidad] = codigo;
            Tipos[Cantidad] = tipo;
            Nombres[Cantidad] = nombre;
            Documentos[Cantidad] = documento;
            Direcciones[Cantidad] = direccion;
            Telefonos[Cantidad] = telefono;
            Correos[Cantidad] = correo;
            Asuntos[Cantidad] = asunto;
            OficinasDestino[Cantidad] = oficina;
            Folios[Cantidad] = folios;
            Fechas[Cantidad] = DateTime.Now.ToString("dd/MM/yyyy");
            Cantidad++;

            Console.WriteLine($"\nExpediente registrado. Su código es: {codigo:D8}");
        }

        public static int GenerarCodigo()
        {
            int mayor = 0;
            for (int i = 0; i < Cantidad; i++)
            {
                if (Codigos[i] > mayor)
                {
                    mayor = Codigos[i];
                }
            }
            return mayor + 1;
        }

        public static void ConsultarPorCodigo()
        {
            Console.Write("Código del expediente: ");
            string texto = (Console.ReadLine() ?? "").Trim();
            int codigoBuscado;
            if (!int.TryParse(texto, out codigoBuscado))
            {
                Console.WriteLine("Código inválido.");
                return;
            }

            for (int i = 0; i < Cantidad; i++)
            {
                if (Codigos[i] == codigoBuscado)
                {
                    MostrarExpediente(i);
                    return;
                }
            }
            Console.WriteLine("Expediente no encontrado.");
        }

        public static void OrdenarListado()
        {
            if (Cantidad == 0)
            {
                Console.WriteLine("No hay expedientes registrados.");
                return;
            }

            Console.Write("Ordenar por (1 = código, 2 = nombre): ");
            string criterio = (Console.ReadLine() ?? "").Trim();
            if (criterio != "1" && criterio != "2")
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            for (int i = 0; i < Cantidad - 1; i++)
            {
                int menor = i;
                for (int j = i + 1; j < Cantidad; j++)
                {
                    bool esMenor;
                    if (criterio == "1")
                    {
                        esMenor = Codigos[j] < Codigos[menor];
                    }
                    else
                    {
                        esMenor = string.Compare(Nombres[j], Nombres[menor],
                            StringComparison.CurrentCultureIgnoreCase) < 0;
                    }
                    if (esMenor)
                    {
                        menor = j;
                    }
                }
                if (menor != i)
                {
                    IntercambiarPosiciones(i, menor);
                }
            }

            ListarExpedientes();
        }

        private static void IntercambiarPosiciones(int a, int b)
        {
            Intercambiar(Codigos, a, b);
            Intercambiar(Tipos, a, b);
            Intercambiar(Nombres, a, b);
            Intercambiar(Documentos, a, b);
            Intercambiar(Direcciones, a, b);
            Intercambiar(Telefonos, a, b);
            Intercambiar(Correos, a, b);
            Intercambiar(Asuntos, a, b);
            Intercambiar(OficinasDestino, a, b);
            Intercambiar(Folios, a, b);
            Intercambiar(Fechas, a, b);
        }

        private static void Intercambiar<T>(T[] arreglo, int a, int b)
        {
            T temporal = arreglo[a];
            arreglo[a] = arreglo[b];
            arreglo[b] = temporal;
        }

        private static void ListarExpedientes()
        {
            Console.WriteLine("\nCódigo   | Solicitante | Oficina | Fecha");
            for (int i = 0; i < Cantidad; i++)
            {
                Console.WriteLine($"{Codigos[i]:D8} | {Nombres[i]} | {Oficinas[OficinasDestino[i]]} | {Fechas[i]}");
            }
        }

        private static void MostrarExpediente(int i)
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Código:      {Codigos[i]:D8}");
            Console.WriteLine($"Solicitante: {Nombres[i]} ({Tipos[i]})");
            Console.WriteLine($"Documento:   {Documentos[i]}");
            Console.WriteLine($"Dirección:   {Direcciones[i]}");
            Console.WriteLine($"Teléfono:    {Telefonos[i]}");
            Console.WriteLine($"Correo:      {Correos[i]}");
            Console.WriteLine($"Asunto:      {Asuntos[i]}");
            Console.WriteLine($"Oficina:     {Oficinas[OficinasDestino[i]]}");
            Console.WriteLine($"Folios:      {Folios[i]}");
            Console.WriteLine($"Fecha:       {Fechas[i]}");
            Console.WriteLine("-----------------------------------");
        }

        private static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string valor = (Console.ReadLine() ?? "").Trim();
                if (Validaciones.EsTextoValido(valor))
                {
                    return valor;
                }
                Console.WriteLine("Dato inválido: no puede estar vacío ni contener el carácter |.");
            }
        }

        private static string LeerTipo()
        {
            while (true)
            {
                Console.Write("Tipo de solicitante (1 = Persona natural, 2 = Persona jurídica): ");
                string opcion = (Console.ReadLine() ?? "").Trim();
                if (opcion == "1")
                {
                    return "Natural";
                }
                if (opcion == "2")
                {
                    return "Juridica";
                }
                Console.WriteLine("Opción inválida.");
            }
        }

        private static string LeerDocumento(string tipo)
        {
            while (true)
            {
                Console.Write(tipo == "Natural" ? "DNI (8 dígitos): " : "RUC (11 dígitos): ");
                string documento = (Console.ReadLine() ?? "").Trim();
                bool valido = tipo == "Natural"
                    ? Validaciones.EsDniValido(documento)
                    : Validaciones.EsRucValido(documento);
                if (valido)
                {
                    return documento;
                }
                Console.WriteLine("Documento inválido. Revise la cantidad de dígitos.");
            }
        }

        private static string LeerTelefono()
        {
            while (true)
            {
                Console.Write("Teléfono (9 dígitos): ");
                string telefono = (Console.ReadLine() ?? "").Trim();
                if (Validaciones.EsTelefonoValido(telefono))
                {
                    return telefono;
                }
                Console.WriteLine("Teléfono inválido.");
            }
        }

        private static string LeerCorreo()
        {
            while (true)
            {
                Console.Write("Correo electrónico: ");
                string correo = (Console.ReadLine() ?? "").Trim();
                if (Validaciones.EsCorreoValido(correo))
                {
                    return correo;
                }
                Console.WriteLine("Correo inválido. El correo es obligatorio.");
            }
        }

        private static int LeerOficina()
        {
            Console.WriteLine("Oficina de destino:");
            for (int i = 0; i < Oficinas.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {Oficinas[i]}");
            }
            while (true)
            {
                Console.Write("Elija una oficina: ");
                int opcion;
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out opcion)
                    && opcion >= 1 && opcion <= Oficinas.Length)
                {
                    return opcion - 1;
                }
                Console.WriteLine("Opción inválida.");
            }
        }

        private static int LeerFolios()
        {
            while (true)
            {
                Console.Write("Cantidad de folios: ");
                int folios;
                if (int.TryParse((Console.ReadLine() ?? "").Trim(), out folios)
                    && folios >= 1 && folios <= 9999)
                {
                    return folios;
                }
                Console.WriteLine("Cantidad inválida (use un número entre 1 y 9999).");
            }
        }
    }
}
