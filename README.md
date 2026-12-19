# Custom-RGB

A lightweight Windows control panel for PC lighting, cooling, LCDs and performance monitoring.

**v0.4 Windows preview.** Live colour editing uses a local OpenRGB SDK server. Inventory and import work offline. Licensing is pending.

## Run the preview

On Windows 11 x64 with the built-in .NET Framework compiler and WPF, open PowerShell in the repository and run:

```powershell
./build.ps1 -Test
./build/Custom-RGB.exe
```

The optional test switch uses a separate profile in the build folder and writes preview screenshots there. Close the app before rebuilding.

Choose **Explore the reference PC** for the 15-part build, or start with an empty desktop or laptop. **Home** shows current outputs and quick actions. **Devices** manages parts and links to mapped outputs. **Switch** retains the list when changing computer type.

## v0.4 · Live colour

Start the local OpenRGB SDK server on port 6742 and pause competing effects. Choose **Refresh** on Home and **Adjust** next to an output. In **Lighting**, check one or more available zones. Selecting alone sends no colour changes.

Swatches, valid HEX, RGB, HSV and brightness edits update all LEDs in checked zones immediately. The star saves a favourite. Use black to switch off selected zones. **Undo** restores the previous edit, including mixed per-LED colours. **Blackout all** targets every available Direct zone, even unchecked ones. **Restore all** uses a snapshot held in memory, so restore before exiting.

The editor reads the SDK state when opened from a refreshed inventory. It remembers base colour and brightness when they match the current output. It does not reapply saved settings on startup or change controller modes or LED counts. Refresh after external edits. A confirmed write reflects SDK readback, not optical verification.

Settings save to `%LOCALAPPDATA%\Custom-RGB\preview.json` with the previous save in `preview.json.bak`. To revisit setup, close the app and move the profile file to a safe location.

[Release roadmap](ROADMAP.md) · [Reference PC](HARDWARE.md) · [Contributing](CONTRIBUTING.md)

## Import tab · Scan or import

Open **Scan or import** and choose **Scan Windows** for read-only WMI inventory. Alternatively paste PCPartPicker plain text or Markdown and choose **Review pasted list**. Use one component per line. Repeated rows and memory kit quantities are preserved. Exact matches are unchecked up to their existing quantity. Review generic devices and differently named duplicates before adding. Correct names and simulated lighting flags with **Edit**. Detection cannot infer physical wiring.

## v0.3 · Identify a physical output

1. Open **Identify** and choose the controller and zone. The adapter uses [OpenRGB SDK protocol 1](https://github.com/ornicar/OpenRGB/blob/master/Documentation/OpenRGBSDK.md) with no mode or LED-count changes.
2. Only a unique Direct zone with 1–4096 LEDs can be tested. Select steady blue or two pulses and click **Test physical LEDs**. The app reads the original colours, requests blue for three seconds and attempts restoration on timeout or **Stop**. Readback checks OpenRGB state. Visually confirm the actual lights.
3. If disconnected, reconnect and choose **Retry restoration** before closing. The snapshot is in memory only. A crash or power loss can require manual restoration in OpenRGB.
4. Enter an optional group name, tick all responding components and save. **Nothing lit up** clears the mapping. Recheck mappings after rewiring. Older builds do not preserve v0.3 mappings when saving.

## Example workflow

Imagine two unnamed lighting channels. Select **Identify** on the first one. The connected lights pulse blue twice, then return to their previous colour. If the case lights up, name that channel **Case**. If several parts light up together, save them as a group. If nothing happens, leave the channel unmapped.

Mapping records which parts share an output. Select a mapped component in Devices to open its linked outputs in Lighting.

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
