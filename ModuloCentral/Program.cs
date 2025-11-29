using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Estudiante1_ModuloCentral.cs

using System.Timers;

namespace DetectorIncendios
{
    public class Program
    {
        private static Timer timerMonitoreo;
        private static Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("  Sistema Detector de Incendios v1.0");
            Console.WriteLine("======================================");
            Console.WriteLine("Iniciando monitoreo de sensores...\n");

            // Configurar el Timer (Ciclo cada 2 segundos)
            timerMonitoreo = new Timer(2000);
            timerMonitoreo.Elapsed += OnCicloMonitoreo;
            timerMonitoreo.AutoReset = true;
            timerMonitoreo.Start();

            Console.WriteLine("Sistema activo. Presione Enter para detener...\n");
            Console.ReadLine();

            // Detener el sistema
            timerMonitoreo.Stop();
            timerMonitoreo.Dispose();
            Console.WriteLine("\nSistema detenido correctamente.");
        }

        /// <summary>
        /// Método que se ejecuta cada vez que el Timer dispara el evento Elapsed
        /// Este es el "corazón" del sistema de monitoreo
        /// </summary>
        private static void OnCicloMonitoreo(object sender, ElapsedEventArgs e)
        {
            // Simular lecturas de los 4 sensores
            double humo = SimularLecturaSensor("Humo");
            double calor = SimularLecturaSensor("Calor");
            double flujo = SimularLecturaSensor("Flujo");
            double llama = SimularLecturaSensor("Llama");

            // Mostrar las lecturas en consola
            Console.WriteLine(string.Format("[{0}] Humo: {1:F2}% | Calor: {2:F2}°C | Flujo: {3:F2}m/s | Llama: {4:F2}%",
                DateTime.Now.ToString("HH:mm:ss"),
                humo,
                calor,
                flujo,
                llama));

            // AQUÍ SE INTEGRARÁ CON EL MÓDULO 2 (Evaluador)
            // Ejemplo de llamada futura:
            // bool hayIncendio = EvaluadorIncendios.EvaluarIndicadores(humo, calor, flujo, llama, out string razon);
            // if (hayIncendio)
            // {
            //     SistemaAlertas.DispararAlerta(razon);
            // }
        }

        /// <summary>
        /// Simula la lectura de un sensor generando valores aleatorios
        /// según el tipo de indicador solicitado
        /// </summary>
        /// <param name="tipoIndicador">Tipo de sensor: Humo, Calor, Flujo o Llama</param>
        /// <returns>Valor simulado del sensor</returns>
        public static double SimularLecturaSensor(string tipoIndicador)
        {
            // Switch tradicional compatible con C# 7.3
            switch (tipoIndicador)
            {
                case "Humo":
                    // Humo: 0-100% (valores normales: 0-40)
                    return random.Next(0, 100) + random.NextDouble();

                case "Calor":
                    // Calor: 15-80°C (valores normales: 15-35)
                    return random.Next(15, 80) + random.NextDouble();

                case "Flujo":
                    // Flujo de aire: 0-50 m/s (valores normales: 20-50)
                    return random.Next(0, 50) + random.NextDouble();

                case "Llama":
                    // Llama: 0-100% (valores normales: 0-30)
                    return random.Next(0, 100) + random.NextDouble();

                default:
                    // Valor por defecto si el tipo no es reconocido
                    return 0.0;
            }
        }
    }
}