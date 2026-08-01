using System.Collections.Generic;
using System.Timers;
using Rocket.API;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using UnityEngine;

namespace Zombs_R_Cute_PvPInPvE
{
    public class CommandPvP : IRocketCommand
    {
        public void Execute(IRocketPlayer caller, string[] command)
        {
            var player = caller as UnturnedPlayer;
            if (command.Length == 0)
            {
                UnturnedChat.Say(caller, "The following players are PvP:", Color.magenta);
                lock (PvPInPvE.PvpPlayers)
                {
                    if (PvPInPvE.PvpPlayers.Count == 0)
                    {
                        UnturnedChat.Say(caller, "* None *", Color.magenta);
                        return;
                    }

                    foreach (var key in PvPInPvE.PvpPlayers.Keys)
                    {
                        UnturnedChat.Say(caller, PvPInPvE.PvpPlayers[key], Color.magenta);
                    }
                }

                return;
            }

            lock (PvPInPvE.PvpPlayers)
            {
                if (command[0].ToLower() == "on")
                {
                    if (PvPInPvE.PvpPlayers.ContainsKey(player.CSteamID))
                    {
                        UnturnedChat.Say(caller, "Did you forget? You've already commited to be fodder.", Color.magenta);
                        return;
                    }

                    UnturnedChat.Say(caller, "May your chosen deity help you", Color.magenta);
                    PvPInPvE.PvpPlayers.Add(player.CSteamID, player.CharacterName);
                }
                else if (command[0].ToLower() == "off")
                {
                    if (!PvPInPvE.PvpPlayers.ContainsKey(player.CSteamID))
                    {
                        UnturnedChat.Say(caller, "You were too scared to PvP.", Color.magenta);
                        return;
                    }

                    var timeout = PvPInPvE.Instance.Configuration.Instance.ExitPvpDelayInSeconds;
                    if (timeout == 0)
                    {
                        UnturnedChat.Say(caller, $"Run away coward!", Color.magenta);
                        return;
                    }
                    UnturnedChat.Say(caller, $"In {timeout} seconds you will have officially deserted.", Color.magenta);
                    Timer timer = new Timer();
                    timer.Elapsed += (sender, args) =>
                    {
                        lock (PvPInPvE.PvpPlayers)
                        {
                            PvPInPvE.PvpPlayers.Remove(player.CSteamID);
                        }

                        (sender as Timer).Dispose();
                    };
                    timer.Interval = timeout * 1000;
                    timer.Start();
                }
            }
        }

        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "pvp";
        public string Help => "Turns on/off PvP mode for player.\nNo arguments shows list of pvp players";
        public string Syntax => "/pvp [on/off]";
        public List<string> Aliases => new List<string>();
        public List<string> Permissions => new List<string> { "ZRC.pvp.pvp" };
    }
}