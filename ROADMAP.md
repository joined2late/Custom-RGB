# Release roadmap

[Overview](README.md) · [Hardware matrix](HARDWARE.md) · [Report a device](CONTRIBUTING.md)

v0.1 passed restart testing. v0.2 passed inventory and import checks. v0.3 includes identification and mapping. v0.4 adds a dashboard, feature tabs and live OpenRGB colour control. A single-zone hardware test passed SDK readback and restoration. Group control and blackout passed simulated tests. Physical multi-zone and visual checks remain open.

## First usable lighting workflow

**v0.5 preview** includes a sidebar, Home shortcuts, per-LED editing and five animated effects. Simulated tests cover multi-output playback, stopping on navigation, restoration and isolated edits. Hardware playback and resource measurements are outstanding.

| Version | Deliverable | Acceptance test |
| --- | --- | --- |
| 0.1 — Setup preview | Windows 11 x64 desktop shell, system/light/dark themes, keyboard navigation, desktop or laptop setup, manual parts and a simulated [reference build](examples/reference-pc.json). | Add a mouse, edit a component, restart and recover the same list. Demo mode never opens a hardware connection. |
| 0.2 — Discovery | Read-only Windows inventory, PCPartPicker text import with review, duplicate handling, manual corrections and controller grouping. | Import four identical fans and two monitors without collapsing them. Unknown parts remain editable. Show physical wiring as unknown until confirmed. |
| 0.3 — Identify | First verified lighting adapter, targeting the Z890 board and case sync connection. Offer a short blue pulse, steady colour alternative, Stop, Retry and naming. | Confirm one real output, restore its prior state after timeout or cancellation and keep unrelated outputs unchanged. Test shared and missing outputs. |
| 0.4 — Colour | HEX, RGB, HSV, brightness, favourites, copy/paste, groups, per-zone off, blackout and undo. | Set one zone to #8B5CF6, change another independently and restore both after blackout. |
| 0.5 — Effects | Breathing, gradients, rainbow, chase and ripple with speed, direction, palettes and a live 2D preview. Add per-LED editing where supported. | Synchronise two zones. Pause rendering when hidden and stop streaming when a static hardware setting suffices. |
| 0.6 — Profiles | Local profiles, import/export, hotkeys, tray controls, optional startup, schedules and application triggers. | Round-trip a profile on a PC missing one device. Preserve its settings without assigning them to another device. |
| 0.7 — More devices | Investigate Trident Z5 Neo RGB and AORUS GPU lighting. Add keyboard and mouse adapters, key maps and custom LED strips. | Demonstrate one verified keyboard and mouse, including unplug/reconnect. Publish tested model and revision limits for each driver. |

## Monitoring, cooling and displays

| Version | Deliverable | Acceptance test |
| --- | --- | --- |
| 0.8 — Sensors | Read-only CPU/GPU load, temperatures, memory, clocks, power and fan RPM where available. Add graphs, units, polling controls and CSV export. | Compare readings against a trusted tool. Mark stale and unavailable readings explicitly after sleep or disconnect. |
| 0.9 — Overlay | Optional Afterburner-style on-screen display with FPS, frame time graph, temperatures, utilisation and memory. Include metric ordering, scale, colour, corner, hotkey and per-game visibility. | Compare frame times against a capture, measure overhead and test both monitors. Start with windowed and borderless games. Hide unsupported metrics. |
| 0.10 — Fan mapping | Map RPM sensors to controllable channels. Add an opt-in temporary speed increase for verified case fans, with automatic restoration. | Observe RPM response and confirm which fans changed. Disable testing on pumps, unknown channels and controllers without reliable fallback. |
| 0.11 — Fan curves | Quiet, balanced and custom curves, smoothing, hysteresis, configured limits and firmware handoff. | Test stale sensors, app termination, sleep, controller loss and competing software. Require independently verified fallback before enabling writes. |
| 0.12 — LCDs | Preview images, text, clocks and sensor widgets. Target the AORUS MASTER ICE LCD first. Add animated content only within verified device limits. | Render offline, check size and refresh limits, then verify a physical display update and recovery. Keep unverified devices preview-only. |

The overlay design is independent of MSI Afterburner. Prefer Windows frame events and a separate overlay window. Do not inject into games or bypass game restrictions. Evaluate optional integrations separately.

## Community and stable release

| Version | Deliverable | Acceptance test |
| --- | --- | --- |
| 0.13 — Studio | Timeline, keyframes, layers, masks, easing, reusable patterns, audio and screen effects with explicit capture controls. | Export a looping effect, reopen it and reproduce the timing. Stopping the effect releases capture resources. |
| 0.14 — Community | Opt-in library for profiles, palettes, effects, curves and LCD layouts. Include authorship, asset licences, compatibility filters, previews and reporting. | Reject malformed files and executable content. Imported fan curves require local review and limits before activation. |
| 0.15 — Beta | Windows installer and portable build where practical, migration, recovery, accessible controls and performance tuning. | Test clean install, upgrade, rollback, uninstall, scaling, keyboard-only use and a laptop with no RGB. Publish measurements. |
| 1.0 — Stable | Documented compatibility matrix, user guide, troubleshooting, release checksums, source build instructions and tested recovery paths. | Complete setup through physical identification, saved lighting, monitoring and restart on verified hardware. List every known limitation. |

## After 1.0

- **1.1** — Expand tested laptop, peripheral, hub and LCD coverage using community reports. Add battery-aware profiles.
- **1.2** — Add a local API, command line, documented adapter interfaces and isolated extension permissions. Review licensing before loading external code.
- **1.3** — Explore WLED, Home Assistant and spatial effects using a 2D desk layout. Evaluate PCPartPicker URL import if a supported access method is available.

3D models remain deferred. Linux requires a new owner decision. macOS is outside scope.

## Engineering and performance

Start with a small native Windows prototype. Compare its startup and idle cost before committing to a UI toolkit. Keep device adapters separate from UI code. Use one owner per controller and serve the dashboard, overlay and LCD from a shared sensor sample. Load optional features only when used.

Initial targets for the combined app processes on the reference PC, subject to measurement:

| Scenario | Target |
| --- | --- |
| Cold launch to interactive window | Under 2 seconds |
| Static lighting, window closed | Under 30 MB private working set and 0.1% total CPU |
| Animated lighting, window closed | Under 60 MB private working set and 1% total CPU |
| Basic 2D window open | Under 150 MB private working set |
| Base install | Under 50 MB |

Record Windows build, hardware, active adapters, number of LEDs and update rate. Measure five launches and five minutes per steady state after warm-up. Report median and peak usage, then repeat with monitoring, overlay and LCD individually enabled. Compare game frame times with the overlay off and on.

For every release, test simulated disconnects and invalid settings, document real devices tested, and update the matrix. Never present a simulator pass as hardware verification.

## Licensing

Choose a licence before accepting code contributions. Check dependency and redistribution terms before integrating drivers. Track separate licences for community assets.

- [GPL-3.0](https://choosealicense.com/licenses/gpl-3.0/) keeps distributed covered derivatives under the GPL with corresponding source available to recipients. Private edits can stay private.
- [MIT](https://choosealicense.com/licenses/mit/) allows closed-source derivatives with the required notices.
- [Apache-2.0](https://choosealicense.com/licenses/apache-2.0/) also permits closed derivatives and includes an explicit patent grant and additional notice requirements.

All three allow commercial use. The proposed choice is GPL-3.0-or-later, pending owner approval.
