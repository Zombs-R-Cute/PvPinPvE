using System.Collections.Generic;
using Rocket.Core.Logging;
using Rocket.Core.Plugins;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;

namespace Zombs_R_Cute_PvPInPvE
{
    public class PvPInPvE : RocketPlugin<PvPInPvEConfiguration>
    {
        public static PvPInPvE Instance; 
        public static Dictionary<CSteamID, string> PvpPlayers;

        protected override void Load()
        {
            Instance = this;
            PvpPlayers = new Dictionary<CSteamID, string>();

            DamageTool.onPlayerAllowedToDamagePlayer += (Player instigator, Player victim, ref bool allowed) =>
            {
                lock (PvpPlayers)
                {
                    if (PvpPlayers.Count > 0 &&
                        PvpPlayers.ContainsKey(UnturnedPlayer.FromPlayer(instigator).CSteamID) &&
                        PvpPlayers.ContainsKey(UnturnedPlayer.FromPlayer(victim).CSteamID))
                    {
                        allowed = true;
                        return;
                    }
                }

                allowed = false;
            };

            Logger.Log("PvPinPvE Initialized");
        }
    }
}