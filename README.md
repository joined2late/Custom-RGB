# Custom-RGB

A lightweight Windows control panel for PC lighting, cooling, LCDs and performance monitoring.

**Planning stage.** There is no installer or working hardware driver yet. The first milestone is an offline Windows preview using simulated devices. Open-source licensing is pending.

[Release roadmap](ROADMAP.md) · [Reference PC](HARDWARE.md) · [Contributing](CONTRIBUTING.md)

## Which light am I changing?

Imagine two unnamed lighting channels. Select **Identify** on the first one. The connected lights pulse blue twice, then return to their previous colour. If the case lights up, name that channel **Case**. If several parts light up together, save them as a group. If nothing happens, leave the channel unmapped.

Once mapped, select **Case**, enter a HEX colour or drag the brightness slider. The preview shows exactly which devices will change before you apply it. Fans without LEDs appear under Cooling.

## Planned workspace

| View | What you can do |
| --- | --- |
| Overview | See the active profile, temperatures and devices that need attention. |
| Lighting | Identify zones, adjust colours and build effects for the PC, keyboard and mouse. |
| Cooling | Check RPM, identify supported fan channels and edit temperature curves. |
| Displays | Preview sensor layouts and images for compatible hardware LCDs. |
| Overlay | Choose which performance metrics appear over a game. |
| Library | Save, import and share profiles, palettes and layouts. |

The interface will use a simple 2D parts list, light and dark themes, and advanced controls that stay collapsed until needed. Core features should work offline without an account. Closing the window should stop preview rendering.

## First test system

Development starts with a be quiet! Dark Base Pro 901 and Silent Loop 3, a Gigabyte Z890 AORUS ELITE WIFI7, G.Skill RGB memory and an AORUS RTX 5080 MASTER ICE. The [hardware matrix](HARDWARE.md) separates product features from verified software support.

Windows is the only planned platform. 3D modelling is deferred. Linux and macOS have no scheduled releases.

## Get involved

Share a [hardware report or feature request](https://github.com/joined2late/Custom-RGB/issues) using the [report guide](CONTRIBUTING.md). Please omit serial numbers and personal information.

## Licence

The goal is a fully open-source application. The owner has yet to choose a licence. See the [licensing milestone](ROADMAP.md#licensing) before reusing code or submitting patches.
