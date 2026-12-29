namespace Timberborn.ModManagerScene
{
    public interface IModEnvironment { string ModPath { get; } string OriginPath { get; } }

    public interface IModStarter { void StartMod(IModEnvironment modEnvironment); }
}
