# Battle Rewards

Reloaded-II mod for Persona 3 Portable (Steam): won battles give more exp and money (three times as much by default).

## Config

| Option           | Default | Effect                                                                       |
| ---------------- | ------- | ---------------------------------------------------------------------------- |
| Exp Multiplier   | 3       | Multiplies the exp of the protagonist's Personas and party members. 1 = off. |
| Money Multiplier | 3       | Multiplies the money. 1 = off.                                               |

The game still caps a single exp gain at 65535 and money at 9,999,999.

## How it works

The mod hooks the creation of the battle result screen, which only happens after a win, and multiplies the battle's
base exp and money before the screen computes each member's gain from them. Exp Share's extra exp for inactive members
is computed from the same base exp, so it is multiplied too.

## Build

```sh
RELOADEDIIMODS=<Reloaded-II>/Mods dotnet build -c Release -p:EnableWindowsTargeting=true
```

Then enable `p3ppc.battleRewards` for P3P in Reloaded-II.

## License

[AGPL-3.0-only](LICENSE)
