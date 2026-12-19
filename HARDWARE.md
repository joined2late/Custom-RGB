# Reference PC and compatibility

[Overview](README.md) · [Roadmap](ROADMAP.md) · [Simulation data](examples/reference-pc.json)

The example follows the supplied PCPartPicker list. It represents a proposed test configuration, not a live scan. Quantities are explicit, and connections start empty. Cooler size, fan connector variants, header assignments and hub wiring need confirmation.

**v0.3 read-only observations.** Local OpenRGB reported Z890 I/O Cover (13 LEDs), Chipset Accent and LED_C (one each) in Direct mode. ARGB_V2_1 through ARGB_V2_3 had zero configured LEDs. The RTX 5080 exposed five Static zones. These are a single snapshot. The app does not resize headers or switch modes. Physical write and restoration tests remain outstanding.

| Component | First investigation | How to verify |
| --- | --- | --- |
| Gigabyte Z890 AORUS ELITE WIFI7 | Controller identity, lighting headers, RPM and temperature sensors | Record board revision and map outputs one at a time. |
| [be quiet! Dark Base Pro 901](https://www.bequiet.com/en-us/products/dark-base-pro-901-black) | Case ARGB and controller sync | Confirm the sync cable and mode. Check whether multiple lights respond together. |
| [be quiet! Silent Loop 3](https://www.bequiet.com/en-eu/products/silent-loop-3-360mm) | Cooler block ARGB, radiator fan and pump readings | Check installed variant and separate the lighting path from cooling. Exclude the pump from fan identification. |
| 4 × [be quiet! Silent Wings 4 140 mm](https://www.bequiet.com/en-us/products/silent-wings-4-140mm-pwm) | Cooling only. The listed fans have no lighting. | Check labels and wiring. A hub may expose only one RPM signal. |
| 2 × G.Skill Trident Z5 Neo RGB 32 GB DDR5-6000 CL30 | Memory lighting | Verify each module independently before enabling individual controls. |
| [Gigabyte AORUS MASTER ICE RTX 5080 16 GB](https://www.gigabyte.com/Graphics-Card/GV-N5080AORUSM-ICE-16GD) | RGB Halo, LCD Edge View and GPU sensors | Qualify lighting, display and telemetry separately. |
| Intel Core Ultra 9 285K | CPU telemetry | Compare load and sensor readings under idle and load. |
| Samsung 9100 PRO with heatsink 2 TB | Storage inventory and temperature | Check availability of read-only health data. |
| ASUS ROG STRIX 1200P Gaming 1200 W | Inventory | Manual entry unless an interface is confirmed. |
| 2 × Dell Alienware AW2725DM, 1440p at 180 Hz | Overlay placement | Move the overlay between displays and restore placement after reconnect. |

## v0.4 live test

With owner approval, the Z890 I/O Cover received #8B5CF6 on 13 LEDs. OpenRGB reported that colour twice. After restoration all 11 zone arrays matched the original snapshot. Only the I/O Cover was targeted. Other Direct zones, physical light visibility and multi-zone writes remain unverified on hardware.

## Identification contract

1. Show the controller, output and any known linked parts before starting. Prevent overlapping tests.
2. Offer **Identify** only on verified outputs with a restorable state. Save the current effect and brightness. Pulse blue twice over three seconds or offer steady blue.
3. Restore on completion, Stop or navigation. If communication fails, flag the state as unknown and attempt restoration on reconnect before another test.
4. Ask which part responded. Save one name, a shared group or no mapping. Never infer independent controls from the number of parts in the list.
5. Store mappings locally against stable controller and output identifiers. Reconfirm if the wiring changes.

A future **Identify fan** action belongs under Cooling. It requires an independently verified case-fan channel, reliable RPM feedback and automatic fallback. It must never stop a fan or adjust a pump. If those requirements fail, offer manual naming only.
