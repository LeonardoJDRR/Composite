using System;

namespace Composite
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("   SISTEMA DE ARMADO DE COMPUTADORAS");
            Console.WriteLine("   Patron de Diseño: COMPOSITE");
            Console.WriteLine("============================================\n");

           
            Componente cpu      = new Parte("Intel Core i9-14900K",  "CPU",            8500m);
            Componente cpu2     = new Parte("AMD Ryzen 5 7600X",     "CPU",            4200m);
            Componente ram1     = new Parte("Kingston 16GB DDR5",    "RAM",             950m);
            Componente ram2     = new Parte("Kingston 16GB DDR5",    "RAM",             950m);
            Componente ram3     = new Parte("Corsair 8GB DDR4",      "RAM",             450m);
            Componente gpu      = new Parte("NVIDIA RTX 4080",       "GPU",           18000m);
            Componente gpu2     = new Parte("AMD RX 6600",           "GPU",            5500m);
            Componente ssd      = new Parte("Samsung 1TB NVMe SSD",  "Almacenamiento", 1800m);
            Componente hdd      = new Parte("Seagate 2TB HDD",       "Almacenamiento",  800m);
            Componente mb1      = new Parte("ASUS ROG Maximus Z790",  "Tarjeta Madre",  6500m);
            Componente mb2      = new Parte("MSI B550 Tomahawk",     "Tarjeta Madre",  2200m);
            Componente fuente1  = new Parte("Corsair RM850x",        "Fuente",         2100m);
            Componente fuente2  = new Parte("EVGA 650W Bronze",      "Fuente",         1100m);
            Componente gabinete1= new Parte("NZXT H7 Flow",          "Gabinete",       2800m);
            Componente gabinete2= new Parte("Cougar MX330",          "Gabinete",        900m);
            Componente cooler1  = new Parte("Noctua NH-D15",         "Enfriamiento",   1500m);
            Componente cooler2  = new Parte("Cooler Master Hyper 212","Enfriamiento",   500m);

            Componente pcGamer = new PC("PC Gamer High-End");
            pcGamer.AgregarParte(cpu);
            pcGamer.AgregarParte(ram1);
            pcGamer.AgregarParte(ram2);
            pcGamer.AgregarParte(gpu);
            pcGamer.AgregarParte(ssd);
            pcGamer.AgregarParte(mb1);
            pcGamer.AgregarParte(fuente1);
            pcGamer.AgregarParte(gabinete1);
            pcGamer.AgregarParte(cooler1);

            Componente pcOficina = new PC("PC Oficina Economica");
            pcOficina.AgregarParte(cpu2);
            pcOficina.AgregarParte(ram3);
            pcOficina.AgregarParte(gpu2);
            pcOficina.AgregarParte(hdd);
            pcOficina.AgregarParte(mb2);
            pcOficina.AgregarParte(fuente2);
            pcOficina.AgregarParte(gabinete2);
            pcOficina.AgregarParte(cooler2);

            Componente pedido = new PC("Pedido Completo (2 PCs)");
            pedido.AgregarParte(pcGamer);
            pedido.AgregarParte(pcOficina);

            MostrarDetalle(pcGamer);
            MostrarDetalle(pcOficina);

            Console.WriteLine("============================================");
            Console.WriteLine($"  PEDIDO TOTAL: {pedido.Nombre}");
            Console.WriteLine($"  Precio total del pedido: ${pedido.ObtenerPrecio:N2} MXN");
            Console.WriteLine("============================================\n");

            Console.WriteLine("Presiona ENTER para salir...");
            Console.ReadLine();
        }

        static void MostrarDetalle(Componente pc)
        {
            Console.WriteLine($"\n  [{pc.Nombre}]");
            Console.WriteLine("  " + new string('-', 44));

            var partes = pc.ObtenerPartes();
            if (partes != null)
            {
                foreach (var parte in partes)
                {
                    Console.WriteLine($"  {parte.ObtenerTipo,-20} | {parte.Nombre,-30} | ${parte.ObtenerPrecio,10:N2} MXN");
                }
            }

            Console.WriteLine("  " + new string('-', 44));
            Console.WriteLine($"  {"PRECIO TOTAL",-20}   {"",30}   ${pc.ObtenerPrecio,10:N2} MXN");
        }
    }
}
