using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

/// <summary>
/// Detector estático de colisiones de nombres de propiedades en tipos de una ensamblado.
/// </summary>
public static class ModelConflictDetector
{
    /// <summary>
    /// Escanea los tipos públicos del ensamblado indicado y escribe mensajes cuando detecta
    /// propiedades con nombres duplicados (ignorando mayúsculas/minúsculas).
    /// </summary>
    /// <param name="assemblyToScan">El ensamblado que será escaneado en busca de conflictos de propiedades.</param>
    public static void DetectPropertyConflicts(Assembly assemblyToScan)
    {
        var types = assemblyToScan.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract);

        int totalConflicts = 0;

        foreach (var type in types)
        {
            var duplicateGroups = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1);

            foreach (var group in duplicateGroups)
            {
                totalConflicts++;
                var propNames = string.Join(" y ", group.Select(p => p.Name));

                string message = $"⚠️ [COLISION] Clase: {type.FullName} --> Propiedades: {propNames}";

                // Muestra el mensaje directamente en el depurador de Visual Studio
                Debug.WriteLine(message);
                Console.WriteLine(message);
            }
        }

        if (totalConflicts == 0)
        {
            Debug.WriteLine("✅ No se encontraron colisiones de nombres.");
        }
        else
        {
            Debug.WriteLine($"❌ Se encontraron {totalConflicts} colisiones en total.");
        }
    }
}