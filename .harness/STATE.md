# Current state

Latest outline — [Session 1: Planned Custom-RGB and built the v0.1 Windows preview](sessions/1.md)

**v0.1 Windows setup preview built locally.** Run `./build.ps1 -Test` then `./build/Custom-RGB.exe`. C# WPF simulation only. No hardware driver or installer. See the [roadmap](../ROADMAP.md) and [hardware matrix](../HARDWARE.md).

- Keep the app lightweight, local-first and minimal. Use a 2D list and system/light/dark themes. Windows only. Defer 3D and other platforms.
- Licence pending. Windows .NET Framework compiler and WPF work without a separate SDK.
- Two-process acceptance test passed. Next verify interactive keyboard navigation, modal editing, pulse timing and display scaling. When approved, v0.2 covers read-only discovery and text import with duplicate handling.
- Keep fan speed and RGB identification separate. No verified physical controls.

New session prompt — **Resume. Read AGENTS.md and the latest outline, reconcile Git status and continue from the last agreed task.**
