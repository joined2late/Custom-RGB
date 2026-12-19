# Current state

Latest outline — [Session 1: Built the v0.4 dashboard, tabs and live RGB controls](sessions/1.md)

**v0.4 local Windows preview.** Run `./build.ps1 -Test` then `./build/Custom-RGB.exe`. C# WPF with WMI inventory and OpenRGB SDK at localhost:6742 for live controls. See the [roadmap](../ROADMAP.md) and [hardware matrix](../HARDWARE.md).

- Keep the app lightweight, local-first and minimal. Use a 2D list and system/light/dark themes. Windows only. Defer 3D and other platforms.
- Licence pending. Windows .NET Framework compiler and WPF work without a separate SDK.
- I/O cover colour and restore passed SDK readback. Group, undo, brightness and blackout passed simulator tests. No further physical tests authorised. Next confirm the visible result with the owner and address feedback. Keep lighting and cooling separate.

New session prompt — **Resume. Read AGENTS.md and the latest outline, reconcile Git status and continue from the last agreed task.**
