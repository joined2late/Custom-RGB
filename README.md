# Custom-RGB

A Windows lighting controller with a live colour editor and five animated effects. Cooling, LCDs and performance monitoring are on the [roadmap](ROADMAP.md).

**v0.5 Windows preview.** Browse effects, manage parts and import lists offline. Physical lighting requires a local OpenRGB SDK server. Licensing is pending.

## Start here

| I want to… | Where to go |
| --- | --- |
| Change a light | On **Home**, choose its **Change colour** card, then a swatch. |
| Try an animation | Pick an effect on **Home**, check the lights under **Play on**, then choose **Play on PC**. |
| Find an unknown light | **Identify lights** tests one output at a time. Name it and link it to parts. |
| Add a part | **My devices** → **Add component**, or **Scan & import** for a list. |
| See unavailable outputs | **Solid colour** shows the reason under each disabled light. |

Start the OpenRGB SDK server on port 6742, pause competing lighting effects and choose **Refresh**. Parts in your inventory can only be controlled when the controller exposes a writable output.

## Run the preview

On Windows 11 x64 with the built-in .NET Framework compiler and WPF, open PowerShell in the repository and run:

```powershell
./build.ps1 -Test
./build/Custom-RGB.exe
```

The optional test switch uses a separate profile in the build folder and writes preview screenshots there. Close the app before rebuilding.

Choose **Explore the reference PC** for the 15-part build, or start with an empty desktop or laptop. **Switch** in **My devices** retains the list when changing computer type. The current build always uses `build/Custom-RGB.exe`. Older versioned executables are unnecessary.

## Effects

Rainbow, Breathing, Gradient, Chase and Ripple share a preview strip. Adjust speed, brightness, direction and colours where available. The preview represents 32 sample LEDs. Physical playback uses each selected output's configured length. A single LED can change colour or brightness but cannot show spatial movement.

Playback targets 15 updates per second. **Stop & restore**, leaving Effects or closing the app requests the original colours. If the connection drops, reconnect OpenRGB and use **Retry restore**. A forced exit loses the in-memory snapshot. Automated playback tests use simulated outputs. Physical animation confirmation is pending.

## Solid colour

Check one or more outputs. Selecting alone sends no colour changes. For a single multi-LED output, use **Edit** to target one LED. Expand **Show RGB and HSV sliders** for fine tuning.

Swatches, valid HEX, RGB, HSV and brightness edits update the selected LEDs immediately. The star saves a favourite. Use black to switch off selected LEDs. **Undo** restores the previous edit, including mixed per-LED colours. **Blackout all** targets every available Direct zone, even unchecked ones. **Restore all** uses a snapshot held in memory, so restore before exiting.

The editor reads the SDK state when opened from a refreshed inventory. It remembers base colour and brightness when they match the current output. It does not reapply saved settings on startup or change controller modes or LED counts. Refresh after external edits. A confirmed write reflects SDK readback, not optical verification.

Settings save to `%LOCALAPPDATA%\Custom-RGB\preview.json` with the previous save in `preview.json.bak`. To revisit setup, close the app and move the profile file to a safe location.

[Release roadmap](ROADMAP.md) · [Reference PC](HARDWARE.md) · [Contributing](CONTRIBUTING.md)

## Import tab · Scan or import

Open **Scan or import** and choose **Scan Windows** for read-only WMI inventory. Alternatively paste PCPartPicker plain text or Markdown and choose **Review pasted list**. Use one component per line. Repeated rows and memory kit quantities are preserved. Exact matches are unchecked up to their existing quantity. Review generic devices and differently named duplicates before adding. Correct names and simulated lighting flags with **Edit**. Detection cannot infer physical wiring.

## v0.3 · Identify a physical output

1. Open **Identify lights** and choose the controller and zone. The adapter uses [OpenRGB SDK protocol 1](https://github.com/ornicar/OpenRGB/blob/master/Documentation/OpenRGBSDK.md) with no mode or LED-count changes.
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
