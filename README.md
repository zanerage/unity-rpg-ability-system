# RPG Ability System for Unity

A data-driven ability, stat and status-effect framework for action RPGs and MMORPGs, with a playable top-down arena that exercises every part of it.

![Arena demo](Docs/demo.gif)

Abilities, buffs, damage types and enemies are all ScriptableObject assets. Adding a new spell is a matter of creating assets and wiring them together in the Inspector; no code changes are needed.

## What is in the box

| Area | What it does |
| --- | --- |
| **Stats** | Flat, additive-percent and multiplicative-percent modifiers with source tracking, cached values and clamping per stat. |
| **Damage** | Armor and resistance mitigation, critical hits, variance and a minimum-damage floor. One pure function, fully unit tested. |
| **Status effects** | Timed buffs and debuffs with stacking or refresh rules, periodic ticks, granted tags, stat modifiers and apply / tick / expire triggers. |
| **Abilities** | Cooldowns, mana cost, cast time, interrupts, cooldown reduction and tag-based blocking (stun, silence). |
| **Delivery** | Self, single target, circle, cone, delayed ground telegraph and projectile with optional explosion. |
| **Effects** | Damage, heal, apply status, knockback and mana restore, composed per ability. |
| **Enemy AI** | Rule-based brains driven by archetype assets: melee, kiting ranged, healer and a telegraphed boss. |
| **UI** | UI Toolkit HUD: ability bar with cooldowns, cast bar, status chips, combat log, world health bars and floating combat text. |
| **Tooling** | Live Combat Debugger window and a one-click demo content builder. |
| **Tests** | 36 edit-mode tests for the rules and 4 play-mode tests that run the real arena scene. |

## Try it

1. Open the project with **Unity 6000.3** (URP).
2. Open `Assets/RpgCombat/Demo/Scenes/Arena.unity` and press Play.

| Input | Action |
| --- | --- |
| `WASD` | Move |
| Mouse | Aim |
| `LMB` (hold) | Cleave, a melee cone |
| `1` | Fireball, an exploding projectile that applies a stacking burn |
| `2` | Frost Nova, an area freeze and slow around you |
| `3` | Thunderstrike, a cast-time ground strike that stuns |
| `4` | Battle Cry, a self buff to power, crit and speed |
| `5` | Second Wind, an instant heal plus regeneration |

Enemies arrive in waves that loop with more health: grunts, poison archers, shamans that heal allies and weaken you, and a brute with a telegraphed ground slam and an enrage below half health.

![Arena screenshot](Docs/arena.png)

While playing, open **Tools > RPG Combat > Combat Debugger** to watch any entity's live stats, status effects and cooldowns, and to kill, heal or reset cooldowns.

## Architecture

```mermaid
flowchart LR
    Input[Player input / Enemy brain] --> Caster[AbilityCaster]
    Caster -->|cost, cooldown, cast time| Delivery[AbilityDelivery]
    Delivery -->|targets| Effects[EffectAction list]
    Effects --> Entity[CombatEntity]
    Entity --> Stats[StatSheet]
    Entity --> Status[StatusEffectController]
    Status -->|modifiers| Stats
    Status -->|tick actions| Effects
    Entity --> Events[CombatEvents]
    Events --> HUD[HUD and combat log]
    Events --> VFX[VFX and camera]
```

The runtime assembly has no dependency on the demo. Gameplay rules live in plain C# classes (`Stat`, `StatSheet`, `Vital`, `StatusEffectController`, `DamageCalculator`) so they run in edit-mode tests without a scene. MonoBehaviours are thin: `CombatEntity` owns the state and `AbilityCaster` owns the cast state machine. Presentation never polls gameplay internals; it listens to `CombatEvents`.

### Damage formula

```
raw      = base + sourceStat * coefficient
rolled   = raw * (1 ± variance)
crit     = rolled * critMultiplier          when a crit roll succeeds
armor    = armor / (armor + armorConstant)  for armor-mitigated types
resist   = clamp(resistance, -1, maxResist) for resistance-mitigated types
final    = max(minimumDamage, crit * (1 - mitigation))
```

All tuning values live on the `CombatSettings` asset. Randomness goes through `IRandomSource`, so tests use a fixed sequence.

## Add an ability without code

1. Create one or more effects: **Create > RPG Combat > Effects** (Damage, Heal, Apply Status, Knockback).
2. Create or reuse a delivery: **Create > RPG Combat > Delivery** (Self, Single Target, Area, Projectile).
3. Create the ability: **Create > RPG Combat > Abilities > Ability**. Set cooldown, cost, cast time and range, then assign the delivery and effects.
4. Add the ability to an `AbilityCaster`'s starting abilities.

## Add a new effect type

A new effect is one small class. It becomes available to every ability and status effect.

```csharp
[CreateAssetMenu(menuName = "RPG Combat/Effects/Execute")]
public sealed class ExecuteAction : EffectAction
{
    [SerializeField] private float healthThreshold = 0.2f;

    public override void Execute(in EffectContext context)
    {
        if (context.Target.Health.Normalized <= healthThreshold)
        {
            context.Target.Kill(context.Source);
        }
    }
}
```

## Project layout

```
Assets/RpgCombat
├── Runtime      Framework: stats, damage, status effects, abilities, delivery
├── Demo         Arena scene, player, enemy AI, wave director, HUD, data assets
├── Editor       Combat Debugger window and demo content builder
└── Tests        Edit-mode rule tests and play-mode arena tests
```

## Tests

Open **Window > General > Test Runner**, or run from the command line:

```
Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults.xml
```

## Requirements

- Unity 6000.3 or newer
- Universal Render Pipeline, Input System and UI Toolkit (all resolved by the package manifest)

## License

MIT. See [LICENSE](LICENSE).

Built by Mario Antolovic · [mario-gamedev.com](https://mario-gamedev.com)
