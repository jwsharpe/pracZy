using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;


namespace MatchZy
{

    public partial class MatchZy
    {
        public const string sleepCfgPath = "MatchZy/sleep.cfg";

        public void StartSleepMode()
        {
            if (matchStarted) return;
            isSleep = true;
            isPractice = false;
            isDryRun = false;
            isWarmup = false;
            readyAvailable = false;
            matchStarted = false;
            isSideSelectionPhase = false;
            isMatchLive = false;

            var absolutePath = Path.Join(Server.GameDirectory + "/csgo/cfg", sleepCfgPath);

            if (File.Exists(Path.Join(Server.GameDirectory + "/csgo/cfg", sleepCfgPath)))
            {
                Log($"Starting Sleep Mode! Executing Sleep CFG from {sleepCfgPath}");
                Server.ExecuteCommand($"exec {sleepCfgPath}");
            }
            else
            {
                Log($"Starting Sleep Mode! Sleep CFG not found in {absolutePath}, using default CFG!");
                ExecUnpracCommands();
                Server.ExecuteCommand("""exec gamemode_competitive.cfg;""");
            }
            ExecOverrideCfg(sleepCfgPath);
            Log($"[StartSleepMode] MatchZy deactivated!");
        }

        // pracZy: css_sleep (!sleep, /sleep) removed — it switched out of practice mode.
        // StartSleepMode() stays for matchzy_autostart_mode 0.
    }
}
