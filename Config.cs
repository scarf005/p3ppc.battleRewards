using System.ComponentModel;
using p3ppc.battleRewards.Template.Configuration;

namespace p3ppc.battleRewards.Configuration;

public class Config : Configurable<Config>
{
    [DisplayName("Exp Multiplier")]
    [Description("Multiplies the exp of won battles for the protagonist's Personas and party members. 1 keeps the original exp.")]
    [DefaultValue(3.0)]
    public double ExpMultiplier { get; set; } = 3.0;

    [DisplayName("Money Multiplier")]
    [Description("Multiplies the money of won battles. 1 keeps the original money.")]
    [DefaultValue(3.0)]
    public double MoneyMultiplier { get; set; } = 3.0;
}

/// <summary>
/// Allows you to override certain aspects of the configuration creation process (e.g. create multiple configurations).
/// Override elements in <see cref="ConfiguratorMixinBase"/> for finer control.
/// </summary>
public class ConfiguratorMixin : ConfiguratorMixinBase
{
}
