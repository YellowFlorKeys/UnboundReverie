using System.IO;
using Terraria;
using Terraria.ModLoader;
using UnboundReverie.Common.Players;

namespace UnboundReverie.Common.Commands
{
    /// <summary>
    /// Ofrece un comando de Mod en chat para simular el consumo continuo de Ensueño con el Máximo y regeneración actuales del jugador.
    /// Usa un número para el coste por uso y el tiempo de uso (useTime) del arma, 
    /// y exporta un CSV con el gasto por Tick durante el proceso, hasta que el Ensueño se agote o pasen 2 minutos (lo que ocurra primero).
    /// Imprime en chat el gasto de Ensueño por segundo y el tiempo aproximado hasta agotarse, además de la ruta del CSV generado.
    /// </summary>
    public class ReverieBurstLogger : ModCommand
    {
        public override string Command => "reverie_burst_test";
        public override CommandType Type => CommandType.Chat;
        public override string Usage => "/reverie_burst_test <cost> <useTime>";
        public override string Description => "Simula consumo continuo de Ensueño y exporta CSV";

        public override void Action(CommandCaller caller, string input, string[] args)
        {
            if (args.Length < 2)
            {
                Main.NewText("Uso: /reverie_burst_test <cost> <useTime>");
                return;
            }

            long cost = long.Parse(args[0]);
            int useTime = int.Parse(args[1]);

            Player player = caller.Player;
            var p = player.GetModPlayer<ReveriePlayer>();

            long Max = p.MaxReverie2;
            long regenTick = p.ReverieRegen;

            double ensueñoActual = Max;

            double usesPerSecond = 60.0 / useTime;
            double costPerSecond = cost * usesPerSecond;
            double denominadorTick = 1.0 / 60.0;
            double regenPerSecond = regenTick * 60;
            double netCost = costPerSecond - regenPerSecond;

            int tick = 0;

            string path = Path.Combine(Main.SavePath, "ReverieBurstTest.csv");

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("Time_s, Ensueño");

                while (ensueñoActual > 0 && tick < 60 * 120) // máximo 2 min
                {
                    double time = tick * denominadorTick;

                    // Regen por tick
                    ensueñoActual += regenTick;

                    // ¿Se usa el arma este tick?
                    if (tick % useTime == 0)
                        ensueñoActual -= cost;

                    if (ensueñoActual > Max) ensueñoActual = Max;
                    if (ensueñoActual < 0) ensueñoActual = 0;

                    sw.WriteLine($"{time:F4},{ensueñoActual:F0}");

                    tick++;
                }
            }

            double tillEmpty = tick * denominadorTick;
            Main.NewText($"Gasto de Ensueño por segundo: {costPerSecond}");
            Main.NewText($"Regeneración de Ensueño por segundo: {regenPerSecond}");
            Main.NewText($"Gasto neto de Ensueño por segundo: {netCost}");
            if (netCost <= 0)
            { Main.NewText("La regeneración prevalece sobre este coste por segundo"); }
            Main.NewText($"Test terminado. Duración ≈ {tillEmpty:F2} s");
            Main.NewText($"CSV guardado en: {path}");
        }
    }
}