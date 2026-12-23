//using ABI_RC.Core.Util.AssetFiltering;
using ABI_RC.Core.Util.ContentFiltering;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using VRCLightVolumes;

namespace red.sim.LightVolumesUdon
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            Type[] typesToAdd = new Type[]
            {
                typeof(LightVolumeInstance),
                typeof(LightVolumeManager),
                typeof(PointLightVolumeInstance),
                typeof(LightVolumeAudioLink),
                typeof(LightVolumeTVGI)
            };

            //FieldInfo volumetricFogField = typeof(WorldFilter).GetField("Whiteli", BindingFlags.NonPublic | BindingFlags.Static);

            //if (volumetricFogField != null)
            //{
            //    HashSet<Type> volumetricFogSet = (HashSet<Type>)volumetricFogField.GetValue(null);


            //    FieldInfo whitelistField = typeof(WorldFilter).GetField("Whitelist", BindingFlags.Public | BindingFlags.Static);

            //if (whitelistField != null)
            //{
            //    // using reflection when i don't need to :3
            //    var whitelistDict = (Dictionary<string, HashSet<Type>>)whitelistField.GetValue(null);

            //    if (whitelistDict.TryGetValue("VolumetricFogAndMist", out HashSet<Type> volumetricFogSet))
            //if (WorldFilter.Whitelist.TryGetValue("VolumetricFogAndMist", out var volumetricFogSet))

            if (Enum.TryParse<AllowedIn>("Worlds", out var allowedIn))
            {
                foreach (var t in typesToAdd)
                {
                    //volumetricFogSet.Add(type);
                    ContentProfiles.Allow(t, allowedIn);
                }
                //Rainbow Logs make the console a happier place <3
                MelonLogger.Msg(System.ConsoleColor.Yellow, "░█▀▀░█░█░█▀▄░█░░░█░█░░░█▀█░█▀█░█");
                    MelonLogger.Msg(System.ConsoleColor.Cyan, "░█░░░▀▄▀░█▀▄░█░░░▀▄▀░░░█░█░█░█░▀");
                    MelonLogger.Msg(System.ConsoleColor.Magenta, "░▀▀▀░░▀░░▀░▀░▀▀▀░░▀░░░░▀▀▀░▀░▀░▀");

                    //MelonLogger.Msg(System.ConsoleColor.Red,     "██╗     ██╗██████╗  ██╗  ██╗████████╗██╗");
                    //MelonLogger.Msg(System.ConsoleColor.Yellow,  "██║     ██║██╔═══╝  ██║  ██║   ██╔══╝██║");
                    //MelonLogger.Msg(System.ConsoleColor.Green,   "██║     ██║██║  ███╗███████║   ██║   ██║");
                    //MelonLogger.Msg(System.ConsoleColor.Cyan,    "██║     ██║██║   ██║██╔══██║   ██║   ╚═╝");
                    //MelonLogger.Msg(System.ConsoleColor.Blue,    "███████╗██║████████║██║  ██║   ██║   ██╗ ");
                    //MelonLogger.Msg(System.ConsoleColor.Magenta, "╚══════╝╚═╝╚═══════╝╚═╝  ╚═╝   ╚═╝   ╚═╝");
                    //MelonLogger.Msg(System.ConsoleColor.DarkMagenta, "LET THERE BE LIGHT!");
             }
             else
             {
                    MelonLogger.Error("CVRLV is broken...");
             }
        }
    }
}