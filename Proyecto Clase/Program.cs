using Proyecto_Clase;

class Program
{
    static List<MiniSuper> minisupers = new();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Gestión MiniSuper ===");
            Console.WriteLine("1) Registrar");
            Console.WriteLine("2) Listar");
            Console.WriteLine("3) Buscar por nombre");
            Console.WriteLine("4) Editar");
            Console.WriteLine("5) Eliminar");
            Console.WriteLine("0) Salir");
            Console.Write("Opción: ");
            var op = Console.ReadLine();

            switch (op)
            {
                case "1": Registrar(); break;
                case "2": Listar(); break;
                case "3": Buscar(); break;
                case "4": Editar(); break;
                case "5": Eliminar(); break;
                case "0": return;
                default: Pausa("Opción inválida."); break;
            }
        }
    }

    static void Registrar()
    {
        Console.Write("Nombre: ");
        var nombre = LeerNoVacio();
        Console.Write("Dirección: ");
        var dir = LeerNoVacio();
        Console.Write("Teléfono: ");
        var tel = LeerTelefono();

        minisupers.Add(new MiniSuper(nombre, dir, tel));
        Pausa("Registrado.");
    }

    static void Listar()
    {
        if (minisupers.Count == 0)
        {
            Pausa("No hay registros.");
            return;
        }

        Console.WriteLine("----- Lista -----");
        for (int i = 0; i < minisupers.Count; i++)
            Console.WriteLine($"[{i}] {minisupers[i].Nombre} - {minisupers[i].Telefono}");

        Pausa();
    }

    static void Buscar()
    {
        Console.Write("Nombre a buscar: ");
        var q = Console.ReadLine()?.Trim().ToLower() ?? "";
        var resultados = minisupers
            .Where(m => m.Nombre.ToLower().Contains(q))
            .ToList();

        if (resultados.Count == 0) { Pausa("Sin coincidencias."); return; }

        foreach (var m in resultados)
        {
            Console.WriteLine(m);
            Console.WriteLine(new string('-', 20));
        }
        Pausa();
    }

    static void Editar()
    {
        Listar();
        Console.Write("Índice a editar: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 0 && idx < minisupers.Count)
        {
            var m = minisupers[idx];

            Console.Write($"Nuevo nombre ({m.Nombre}): ");
            var n = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(n)) m.Nombre = n.Trim();

            Console.Write($"Nueva dirección ({m.Direccion}): ");
            var d = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(d)) m.Direccion = d.Trim();

            Console.Write($"Nuevo teléfono ({m.Telefono}): ");
            var t = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(t))
            {
                var tt = SoloNumeros(t);
                if (tt.Length >= 7) m.Telefono = tt;
            }

            Pausa("Actualizado.");
        }
        else Pausa("Índice inválido.");
    }

    static void Eliminar()
    {
        Listar();
        Console.Write("Índice a eliminar: ");
        if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 0 && idx < minisupers.Count)
        {
            minisupers.RemoveAt(idx);
            Pausa("Eliminado.");
        }
        else Pausa("Índice inválido.");
    }


    static string LeerNoVacio()
    {
        while (true)
        {
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.Write("No puede estar vacío. Intenta de nuevo: ");
        }
    }

    static string LeerTelefono()
    {
        while (true)
        {
            var s = Console.ReadLine();
            var limpio = SoloNumeros(s);
            if (limpio.Length >= 8) return limpio;
            Console.Write("Teléfono inválido (mínimo 8 dígitos). Intenta de nuevo: ");
        }
    }

    static string SoloNumeros(string? s) => new string((s ?? "").Where(char.IsDigit).ToArray());

    static void Pausa(string msg = "Presiona ENTER para continuar...")
    {
        Console.WriteLine(msg);
        Console.ReadLine();
    }
}


