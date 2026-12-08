# Battle Rewards

Reloaded-II mod for Persona 3 Portable (Steam). Won battles give more exp and money: three times as much by default.

![Battle result screen with 15004 EXP](assets/result.webp)

## Install

1. Install [Reloaded-II](https://github.com/Reloaded-Project/Reloaded-II/releases/latest) and add `P3P.exe` to it.
2. Drag the mod archive into Reloaded-II.
3. Enable **Battle Rewards** for P3P and start the game from Reloaded-II.

The mod needs the Reloaded Hooks (`reloaded.sharedlib.hooks`) and Memory SigScan (`Reloaded.Memory.SigScan.ReloadedII`)
library mods.

## Config

| Option           | Default | Effect                                                                       |
| ---------------- | ------- | ---------------------------------------------------------------------------- |
| Exp Multiplier   | 3       | Multiplies the exp of the protagonist's Personas and party members. 1 = off. |
| Money Multiplier | 3       | Multiplies the money. 1 = off.                                               |

The game still limits one exp gain to 65535 and your money to 9,999,999.

## How it works

The mod hooks the function that builds the battle result screen. The game calls it only after a win. The mod multiplies
the battle's base exp and money before the screen calculates the gain of each member. Exp Share gives inactive members
exp from the same base exp, so the multiplier applies to them too.

## Build

```sh
RELOADEDIIMODS=<Reloaded-II>/Mods dotnet build -c Release -p:EnableWindowsTargeting=true
```

Then enable `p3ppc.battleRewards` for P3P in Reloaded-II.

## License

[AGPL-3.0-only](LICENSE)
