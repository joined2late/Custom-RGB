# Current state

Latest outline — [Session 1: Built Custom-RGB discovery and lighting identification through v0.3](sessions/1.md)

**v0.3 local Windows preview.** Run `./build.ps1 -Test` then `./build/Custom-RGB.exe`. C# WPF with WMI inventory and optional OpenRGB SDK at localhost:6742. See the [roadmap](../ROADMAP.md) and [hardware matrix](../HARDWARE.md).

- Keep the app lightweight, local-first and minimal. Use a 2D list and system/light/dark themes. Windows only. Defer 3D and other platforms.
- Licence pending. Windows .NET Framework compiler and WPF work without a separate SDK.
- Two-process tests, import, read-only WMI and live SDK enumeration passed. Next confirm a physical Direct zone pulse, Stop and restoration with the owner. No physical write was performed. Keep competing effects paused and verify other zones visually.
- Keep fan speed and RGB identification separate. No verified physical controls.

New session prompt — **Resume. Read AGENTS.md and the latest outline, reconcile Git status and continue from the last agreed task.**
