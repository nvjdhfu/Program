using System;
using System.IO;

namespace MesaDePartesUGEL
{
    public static class Archivo
    {
        private static readonly string RUTA =
            Path.Combine(AppContext.BaseDirectory, "expedientes.txt");

        public static void CargarArchivo()
        {
            if (!File.Exists(RUTA))
            {
                return;
            }

            string[] lineas = File.ReadAllLines(RUTA);
            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea) || Expedientes.Cantidad >= Expedientes.MAX)
                {
                    continue;
                }

                string[] campos = linea.Split('|');
                if (campos.Length != 11)
                {
                    continue;
                }

                int codigo, oficina, folios;
                if (!int.TryParse(campos[0], out codigo)
                    || !int.TryParse(campos[8], out oficina)
                    || !int.TryParse(campos[9], out folios))
                {
                    continue;
                }
                if (oficina < 0 || oficina >= Expedientes.Oficinas.Length)
                {
                    continue;
                }

                int i = Expedientes.Cantidad;
                Expedientes.Codigos[i] = codigo;
                Expedientes.Tipos[i] = campos[1];
                Expedientes.Nombres[i] = campos[2];
                Expedientes.Documentos[i] = campos[3];
                Expedientes.Direcciones[i] = campos[4];
                Expedientes.Telefonos[i] = campos[5];
                Expedientes.Correos[i] = campos[6];
                Expedientes.Asuntos[i] = campos[7];
                Expedientes.OficinasDestino[i] = oficina;
                Expedientes.Folios[i] = folios;
                Expedientes.Fechas[i] = campos[10];
                Expedientes.Cantidad++;
            }
        }

        public static void GuardarArchivo()
        {
            string[] lineas = new string[Expedientes.Cantidad];
            for (int i = 0; i < Expedientes.Cantidad; i++)
            {
                lineas[i] = $"{Expedientes.Codigos[i]}|{Expedientes.Tipos[i]}|{Expedientes.Nombres[i]}|"
                          + $"{Expedientes.Documentos[i]}|{Expedientes.Direcciones[i]}|{Expedientes.Telefonos[i]}|"
                          + $"{Expedientes.Correos[i]}|{Expedientes.Asuntos[i]}|{Expedientes.OficinasDestino[i]}|"
                          + $"{Expedientes.Folios[i]}|{Expedientes.Fechas[i]}";
            }
            File.WriteAllLines(RUTA, lineas);
        }
    }
}
