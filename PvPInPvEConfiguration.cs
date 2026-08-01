using Rocket.API;

namespace Zombs_R_Cute_PvPInPvE
{
    public class PvPInPvEConfiguration : IRocketPluginConfiguration
    {
        public int ExitPvpDelayInSeconds; 
        
        public void LoadDefaults()
        {
            ExitPvpDelayInSeconds = 10;
        }
    }
}