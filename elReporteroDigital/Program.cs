using System;
using System.ComponentModel;
using System.Data;
using System.Net;
using System.Runtime.InteropServices;

namespace NoticieroElChismoso
{
    // Excepción personalizada para indicar que el servicio no está disponible
    public class ServicioNoDisponible : Exception
    {
        public ServicioNoDisponible(string mensaje) : base(mensaje) { }
    }

    public class Reportero
    {
        // Evento que se dispara cuando el reportero termina su trabajo
        public event Action ReporteroCompletado;

        // Evento que se dispara para reportar el progreso de la descarga
        public event Action<int> BarraProgreso;

        // Método asíncrono que simula la descarga de un artículo
        public async Task<string> DownloadArticleTextAsync()
        {
            Console.WriteLine("Descargando Texto");
            await Task.Delay(2000); // Simula tiempo de descarga

            Random rnd = new Random();
            if (rnd.Next(1, 3) == 1) // Posibilidad de error
            {
                Console.WriteLine("");
                throw new ServicioNoDisponible("bro, ni para ejecutar un codigo en consola sirves, Vete para Mercadeo." +
                    "Ahora si es verdad que me di cuenta que la Humanidad tiene fallos, eres el vivo Ejemplo.");
            }

            // Texto de artículo simulado
            return "Un ataque de ransomware contra Collins Aerospace, una división de RTX, paralizó los sistemas de check-in \n" +
                  "y gestión de equipajes en varios aeropuertos europeos, incluidos Heathrow (Londres), Berlín y Bruselas, lo que \n " +
                  "generó retrasos, cancelaciones y el uso de procedimientos manuales para continuar operaciones.";
        }

        // Método asíncrono que simula la descarga de URLs de imágenes
        public async Task<List<string>> DonwloadImageUrlsAsync()
        {
            Console.WriteLine("Descargando Imagenes");

            // Simula el progreso de descarga
            for (int i = 0; i <= 100; i += 20)
            {
                BarraProgreso?.Invoke(i);
                await Task.Delay(400);
            }

            // Lista de imágenes simuladas
            return new List<string> { "Foto1.jpg", "Foto2.jpg", "Foto3.png" };
        }

        // Método asíncrono que simula análisis de palabras clave
        public async Task<string> AnalyzeKeyWordsAsync()
        {
            await Task.Delay(1500);
            return "Palabra Clave: Ransomware";
        }

        // Método que dispara el evento ReporteroCompletado
        public async Task RepListo()
        {
            ReporteroCompletado?.Invoke();
        }
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            var re = new Reportero();

            try
            {
                // Suscripción al evento de progreso
                re.BarraProgreso += (progreso) =>
                {
                    Console.Write($"\rDescargando: {progreso}%");
                    Console.WriteLine("");
                };

                // Iniciar tareas de descarga
                var textotask = re.DownloadArticleTextAsync();
                var imagenestask = re.DonwloadImageUrlsAsync();

                await Task.WhenAll(textotask, imagenestask); // Esperar a que ambas tareas terminen

                Console.WriteLine("");

                var texto = await textotask;
                var imagenes = await imagenestask;

                // Mostrar texto del artículo
                Console.WriteLine(texto);
                Console.WriteLine("");

                // Mostrar las imágenes descargadas
                foreach (var img in imagenes)
                {
                    Console.WriteLine(img);
                }

                Console.WriteLine("");

                // Analizar palabras clave y mostrar resultado
                var palabraClave = await re.AnalyzeKeyWordsAsync();
                Console.WriteLine($"\n{palabraClave}");

                // Suscripción al evento de finalización del reportero
                re.ReporteroCompletado += () =>
                {
                    Console.WriteLine("\nEl Reportero ha terminado su trabajo.");
                };

                // Disparar evento de reportero listo
                re.RepListo();
            }
            catch (ServicioNoDisponible ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
        }
    }
}