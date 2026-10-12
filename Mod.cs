using Reloaded.Hooks.Definitions;
using IReloadedHooks = Reloaded.Hooks.ReloadedII.Interfaces.IReloadedHooks;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using p3ppc.battleRewards.Template;
using p3ppc.battleRewards.Configuration;

namespace p3ppc.battleRewards;

/// <summary>
/// Multiplies the exp and money of a won battle before the battle result screen is built from them.
/// </summary>
public unsafe class Mod : ModBase // <= Do not Remove.
{
    private readonly IReloadedHooks? _hooks;
    private readonly ILogger _logger;
    private Config _configuration;
    private readonly IModConfig _modConfig;

    private IHook<CreateBattleResultDelegate>? _createBattleResultHook;

    public Mod(ModContext context)
    {
        _hooks = context.Hooks;
        _logger = context.Logger;
        _configuration = context.Configuration;
        _modConfig = context.ModConfig;

        if (!context.ModLoader.GetController<IStartupScanner>().TryGetTarget(out var scanner))
        {
            Log("Unable to get the Reloaded SigScan controller");
            return;
        }
        var baseAddress = System.Diagnostics.Process.GetCurrentProcess().MainModule!.BaseAddress;
        // Creates the battle result task after a won battle (battle\result\btlresult.c).
        scanner.AddMainModuleScan(
            "48 89 5C 24 08 48 89 74 24 10 57 48 83 EC 40 48 89 CB 48 89 D7 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B 15 ?? ?? ?? ?? 48 8D 0D ?? ?? ?? ?? 83 C2 07 E8",
            result =>
            {
                if (result.Found)
                    _createBattleResultHook = _hooks!.CreateHook<CreateBattleResultDelegate>(CreateBattleResult, baseAddress + result.Offset).Activate();
                else Log("Unable to find CreateBattleResult, rewards will not be multiplied");
            });
    }

    // The result task copies result: +0x4 is the battle's base exp, which every protagonist Persona and party member's
    // gain is computed from, and +0xc the money added to the wallet.
    private nint CreateBattleResult(nint task, byte* result)
    {
        Multiply((int*)(result + 0x4), _configuration.ExpMultiplier);
        Multiply((int*)(result + 0xc), _configuration.MoneyMultiplier);
        return _createBattleResultHook!.OriginalFunction(task, result);
    }

    private static void Multiply(int* value, double multiplier) =>
        *value = (int)Math.Clamp(Math.Round(*value * Math.Max(multiplier, 0)), 0, int.MaxValue);

    private void Log(string message) => _logger.WriteLine($"[{_modConfig.ModId}] {message}");

    private delegate nint CreateBattleResultDelegate(nint task, byte* result);

    #region Standard Overrides
    public override void ConfigurationUpdated(Config configuration)
    {
        _configuration = configuration;
        Log("Config Updated: Applying");
    }
    #endregion

    #region For Exports, Serialization etc.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public Mod() { }
#pragma warning restore CS8618
    #endregion
}
