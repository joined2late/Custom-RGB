# Custom-RGB

A lightweight Windows control panel for PC lighting, cooling, LCDs and performance monitoring.

**v0.1 Windows preview.** All lighting and devices are simulated. No hardware drivers, installer or network access are required. Open-source licensing is pending.

## Run the preview

On Windows 11 x64 with the built-in .NET Framework compiler and WPF, open PowerShell in the repository and run:

```powershell
./build.ps1 -Test
./build/Custom-RGB.exe
```

The optional test switch uses a separate profile in the build folder and writes preview screenshots there. Close the app before rebuilding.

Choose **Explore the reference PC** for the 15-part build, or start with an empty desktop or laptop. **Switch** changes the device type while retaining the list. Use **Add component** or **Edit** to manage parts. Tab navigates controls and arrow keys move through the list. Choose a filled dot to preview lighting, then try **Identify**, a swatch, a six-digit HEX value or the brightness slider.

Settings save to `%LOCALAPPDATA%\Custom-RGB\preview.json` with the previous save in `preview.json.bak`. To revisit setup, close the app and move the profile file to a safe location.

[Release roadmap](ROADMAP.md) · [Reference PC](HARDWARE.md) · [Contributing](CONTRIBUTING.md)

## Planned physical identification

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
