using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Bindito.Core;
using Timberborn.ModManagerScene;
using UnityEngine;

namespace DapperBeavers
{
    public sealed class ModStarter : IModStarter
    {
        internal static string Folder { get; private set; }

        public void StartMod(IModEnvironment modEnvironment) => Folder = modEnvironment.ModPath;
    }

    [Context("MainMenu")]
    [Context("Game")]
    public sealed class SwitchesConfigurator : Configurator
    {
        protected override void Configure()
        {
            if (SettingsPage.Make() is { } page) Install(page);
        }
    }

    /// <summary>
    /// The three switches need Mod Settings, which not everyone has; without it all looks are on. The page is a file of its own with the ending .bin,
    /// because the game reads every .dll of a mod and stops at one with something missing.
    /// </summary>
    internal static class SettingsPage
    {
        private static bool _tried;
        private static Type _page;

        internal static IConfigurator Make()
        {
            try
            {
                if (!_tried) _page = Load();
                return _page == null ? null : (IConfigurator)Activator.CreateInstance(_page);
            }
            catch (Exception error)
            {
                Debug.LogWarning("[BetterBeavers] no settings page, all looks stay on: " + error);
                return null;
            }
        }

        private static Type Load()
        {
            _tried = true;
            // Without Package Beaver there is nothing to switch, and the page, which calls it, would stop the town from loading.
            if (Loaded("ModSettings.Core") == null || Loaded("BeaverKit") == null) return null;
            AppDomain.CurrentDomain.AssemblyResolve += (_, wanted) => Loaded(new AssemblyName(wanted.Name).Name);
            return Assembly.Load(File.ReadAllBytes(Path.Combine(ModStarter.Folder, "DapperBeavers.ModSettings.bin"))).GetType("DapperBeavers.Settings.SettingsConfigurator", true);
        }

        private static Assembly Loaded(string name) => AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(assembly => assembly.GetName().Name == name);
    }
}
