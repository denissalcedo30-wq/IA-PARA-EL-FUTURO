using System;
using System.Collections.Generic;
using System.Linq;

namespace IAParaElFuturo
{
    class Alimento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaVencimiento { get; set; }
    }

    class Beneficiario
    {
        public string Nombre { get; set; }
        public string DNI { get; set; }
    }

    class Program
    {
        static List<Alimento> inventario = new List<Alimento>()
        {
            new Alimento{Id=1,Nombre="Arroz",Cantidad=250,FechaVencimiento=new DateTime(2027,5,20)},
            new Alimento{Id=2,Nombre="Papa",Cantidad=500,FechaVencimiento=new DateTime(2026,12,15)},
            new Alimento{Id=3,Nombre="Leche",Cantidad=120,FechaVencimiento=new DateTime(2026,8,10)},
            new Alimento{Id=4,Nombre="Fideos",Cantidad=180,FechaVencimiento=new DateTime(2027,2,18)},
            new Alimento{Id=5,Nombre="Lentejas",Cantidad=140,FechaVencimiento=new DateTime(2027,1,30)},
            new Alimento{Id=6,Nombre="Aceite",Cantidad=90,FechaVencimiento=new DateTime(2027,6,25)},
            new Alimento{Id=7,Nombre="Azúcar",Cantidad=160,FechaVencimiento=new DateTime(2027,4,14)},
            new Alimento{Id=8,Nombre="Sal",Cantidad=200,FechaVencimiento=new DateTime(2028,7,15)},
            new Alimento{Id=9,Nombre="Harina",Cantidad=130,FechaVencimiento=new DateTime(2026,11,10)},
            new Alimento{Id=10,Nombre="Avena",Cantidad=95,FechaVencimiento=new DateTime(2027,3,12)},
            new Alimento{Id=11,Nombre="Atún",Cantidad=75,FechaVencimiento=new DateTime(2028,1,5)},
            new Alimento{Id=12,Nombre="Frijoles",Cantidad=110,FechaVencimiento=new DateTime(2027,9,22)},
            new Alimento{Id=13,Nombre="Quinua",Cantidad=80,FechaVencimiento=new DateTime(2027,12,8)},
            new Alimento{Id=14,Nombre="Maíz",Cantidad=140,FechaVencimiento=new DateTime(2027,10,1)},
            new Alimento{Id=15,Nombre="Galletas",Cantidad=210,FechaVencimiento=new DateTime(2026,10,30)},
            new Alimento{Id=16,Nombre="Yogurt",Cantidad=60,FechaVencimiento=new DateTime(2026,9,18)},
            new Alimento{Id=17,Nombre="Queso",Cantidad=70,FechaVencimiento=new DateTime(2026,8,28)},
            new Alimento{Id=18,Nombre="Pollo",Cantidad=85,FechaVencimiento=new DateTime(2026,7,30)},
            new Alimento{Id=19,Nombre="Huevos",Cantidad=300,FechaVencimiento=new DateTime(2026,9,5)},
            new Alimento{Id=20,Nombre="Manzanas",Cantidad=180,FechaVencimiento=new DateTime(2026,8,15)}
        };

        static List<Beneficiario> beneficiarios = new List<Beneficiario>();
        static List<string> historial = new List<string>();

        static void Main(string[] args)
        {
            Console.Title = "IA PARA EL FUTURO";

            while (true)
            {
                MostrarPanelPrincipal();

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        MostrarInventario();
                        break;

                    case "2":
                        SolicitarAlimento();
                        break;

                    case "3":
                        BuscarAlimento();
                        break;

                    case "4":
                        MostrarProximosVencer();
                        break;

                    case "5":
                        MostrarRankingStock();
                        break;

                    case "6":
                        RegistrarBeneficiario();
                        break;

                    case "7":
                        MostrarHistorial();
                        break;

                    case "8":
                        MostrarEstadisticas();
                        break;

                    case "9":
                        GenerarReporte();
                        break;

                    case "0":
                        Salir();
                        return;

                    default:
                        MensajeError("Opción no válida.");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }
        }

        static void MostrarPanelPrincipal()
        {
            Console.Clear();

            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                            IA PARA EL FUTURO                               ║");
            Console.WriteLine("║             Sistema Inteligente de Redistribución Alimentaria              ║");
            Console.WriteLine("║                   Ingeniería de Sistemas Computacionales                   ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\n┌──────────────── MENÚ PRINCIPAL ────────────────┐");
            Console.WriteLine("│ 1. Ver alimentos disponibles                   │");
            Console.WriteLine("│ 2. Solicitar alimentos                         │");
            Console.WriteLine("│ 3. Buscar alimento                             │");
            Console.WriteLine("│ 4. Alimentos próximos a vencer                 │");
            Console.WriteLine("│ 5. Ranking de stock                            │");
            Console.WriteLine("│ 6. Registrar beneficiario                      │");
            Console.WriteLine("│ 7. Historial de solicitudes                    │");
            Console.WriteLine("│ 8. Estadísticas generales                      │");
            Console.WriteLine("│ 9. Generar reporte                             │");
            Console.WriteLine("│ 0. Salir                                       │");
            Console.WriteLine("└────────────────────────────────────────────────┘");

            Console.ResetColor();

            Console.Write("\nSeleccione una opción: ");
        }

        static void MostrarInventario()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("════════════════ INVENTARIO DISPONIBLE ════════════════");
            Console.WriteLine("ID\tALIMENTO\tCANTIDAD\tVENCIMIENTO");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            foreach (var item in inventario)
            {
                Console.WriteLine($"{item.Id}\t{item.Nombre,-15}\t{item.Cantidad,-5}\t\t{item.FechaVencimiento:dd/MM/yyyy}");
            }

            Console.ResetColor();
        }

        static void SolicitarAlimento()
        {
            MostrarInventario();

            Console.Write("\nIngrese ID del alimento: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
                return;

            var alimento = inventario.FirstOrDefault(a => a.Id == id);

            if (alimento == null)
            {
                MensajeError("Alimento no encontrado.");
                return;
            }

            Console.Write("Cantidad requerida: ");

            if (!int.TryParse(Console.ReadLine(), out int cantidad))
                return;

            if (cantidad > alimento.Cantidad)
            {
                MensajeError("Stock insuficiente.");
                return;
            }

            alimento.Cantidad -= cantidad;

            historial.Add(
                $"{DateTime.Now:dd/MM/yyyy HH:mm} - Solicitud de {cantidad} unidades de {alimento.Nombre}");

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n✓ Solicitud realizada correctamente.");
            Console.WriteLine($"Alimento: {alimento.Nombre}");
            Console.WriteLine($"Cantidad entregada: {cantidad}");
            Console.WriteLine($"Stock restante: {alimento.Cantidad}");

            Console.ResetColor();
        }

        static void BuscarAlimento()
        {
            Console.Clear();

            Console.Write("Ingrese nombre del alimento: ");

            string nombre = Console.ReadLine();

            var resultados = inventario
                .Where(x => x.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToList();

            if (!resultados.Any())
            {
                MensajeError("No se encontraron resultados.");
                return;
            }

            foreach (var item in resultados)
            {
                Console.WriteLine($"\n{item.Nombre}");
                Console.WriteLine($"Stock: {item.Cantidad}");
                Console.WriteLine($"Vence: {item.FechaVencimiento:dd/MM/yyyy}");
            }
        }

        static void MostrarProximosVencer()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("ALIMENTOS PRÓXIMOS A VENCER\n");

            var lista = inventario
                .OrderBy(x => x.FechaVencimiento)
                .Take(10);

            foreach (var item in lista)
            {
                Console.WriteLine($"{item.Nombre,-15} {item.FechaVencimiento:dd/MM/yyyy}");
            }

            Console.ResetColor();
        }

        static void MostrarRankingStock()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("TOP PRODUCTOS CON MAYOR STOCK\n");

            var ranking = inventario
                .OrderByDescending(x => x.Cantidad);

            int posicion = 1;

            foreach (var item in ranking)
            {
                Console.WriteLine($"{posicion}. {item.Nombre} - {item.Cantidad} unidades");
                posicion++;
            }

            Console.ResetColor();
        }

        static void RegistrarBeneficiario()
        {
            Console.Clear();

            Beneficiario b = new Beneficiario();

            Console.Write("Nombre completo: ");
            b.Nombre = Console.ReadLine();

            Console.Write("DNI: ");
            b.DNI = Console.ReadLine();

            beneficiarios.Add(b);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nBeneficiario registrado correctamente.");
            Console.ResetColor();
        }

        static void MostrarHistorial()
        {
            Console.Clear();

            Console.WriteLine("HISTORIAL DE SOLICITUDES\n");

            if (historial.Count == 0)
            {
                Console.WriteLine("No existen registros.");
                return;
            }

            foreach (string item in historial)
            {
                Console.WriteLine(item);
            }
        }

        static void MostrarEstadisticas()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("════════════ ESTADÍSTICAS GENERALES ════════════");

            Console.WriteLine($"Total de productos: {inventario.Count}");
            Console.WriteLine($"Stock total: {inventario.Sum(x => x.Cantidad)}");

            Console.WriteLine(
                $"Producto con mayor stock: {inventario.OrderByDescending(x => x.Cantidad).First().Nombre}");

            Console.WriteLine(
                $"Producto próximo a vencer: {inventario.OrderBy(x => x.FechaVencimiento).First().Nombre}");

            Console.WriteLine($"Beneficiarios registrados: {beneficiarios.Count}");

            Console.ResetColor();
        }

        static void GenerarReporte()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine("════════════ REPORTE GENERAL ════════════");
            Console.WriteLine($"Fecha: {DateTime.Now:dd/MM/yyyy}");
            Console.WriteLine($"Total Productos: {inventario.Count}");
            Console.WriteLine($"Stock Total: {inventario.Sum(x => x.Cantidad)}");
            Console.WriteLine($"Beneficiarios: {beneficiarios.Count}");
            Console.WriteLine($"Solicitudes Registradas: {historial.Count}");

            Console.ResetColor();
        }

        static void MensajeError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n✗ {mensaje}");
            Console.ResetColor();
        }

        static void Salir()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("      Gracias por usar IA PARA EL FUTURO");
            Console.WriteLine("Reduciendo el desperdicio alimentario");
            Console.WriteLine("y fortaleciendo la seguridad alimentaria.");
            Console.WriteLine("═══════════════════════════════════════════════");

            Console.ResetColor();
        }
    }
}