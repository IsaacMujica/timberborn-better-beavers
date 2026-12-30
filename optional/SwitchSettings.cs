using BeaverKit;
using Bindito.Core;
using ModSettings.Core;
using Timberborn.Modding;
using Timberborn.SettingsSystem;

namespace DapperBeavers.Settings
{
    public sealed class SettingsConfigurator : Configurator
    {
        protected override void Configure() => Bind<SwitchSettings>().AsSingleton();
    }

    /// <summary>Seven switches. Package Beaver leaves out the looks, moments and actions whose id starts with the text of a switch that is off.</summary>
    public sealed class SwitchSettings : ModSettingsOwner
    {
        public SwitchSettings(ISettings settings, ModSettingsOwnerRegistry registry, ModRepository repository)
            : base(settings, registry, repository)
        {
        }

        protected override string ModId => "LocalAI.DapperBeavers";

        public override ModSettingsContext ChangeableOn => ModSettingsContext.All;

        // The names of these are the saved keys, so they stay.
        public ModSetting<bool> JobHats { get; } = Switch(nameof(JobHats));

        public ModSetting<bool> NoJobHats { get; } = Switch(nameof(NoJobHats));

        public ModSetting<bool> Fur { get; } = Switch(nameof(Fur));

        public ModSetting<bool> EverydayMoves { get; } = Switch(nameof(EverydayMoves));

        public ModSetting<bool> TownEvents { get; } = Switch(nameof(TownEvents));

        public ModSetting<bool> AtSeats { get; } = Switch(nameof(AtSeats));

        public ModSetting<bool> KitsAndBots { get; } = Switch(nameof(KitsAndBots));

        protected override void OnAfterLoad()
        {
            foreach (var one in new[] { JobHats, NoJobHats, Fur, EverydayMoves, TownEvents, AtSeats, KitsAndBots }) one.ValueChanged += (_, _) => Apply();
            Apply();
        }

        private static ModSetting<bool> Switch(string key) => new ModSetting<bool>(true, ModSettingDescriptor.CreateLocalized("DapperBeavers.Setting." + key));

        private void Apply()
        {
            Looks.SetShown("DapperBeavers.Job.", JobHats.Value);
            Looks.SetShown("DapperBeavers.Free.", NoJobHats.Value);
            Looks.SetShown("DapperBeavers.Fur.", Fur.Value);
            Looks.SetShown("DapperBeavers.Coat.", Fur.Value);
            Looks.SetShown("DapperBeavers.Size.", Fur.Value);
            Poses.SetShown("DapperBeavers.Everyday.", EverydayMoves.Value);
            Poses.SetShown("DapperBeavers.Town.", TownEvents.Value);
            Poses.SetShown("DapperBeavers.Seats.", AtSeats.Value);
            Poses.SetShown("DapperBeavers.Kits.", KitsAndBots.Value);
        }
    }
}
