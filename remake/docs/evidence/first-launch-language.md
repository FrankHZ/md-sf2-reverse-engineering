# First-launch language

[Issue #2798](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2798) ·
[Localization design](../application/localization-design.md#locale-preference-and-lifecycle)

The ordinary startup path passes Godot's `OS.GetLocale()` to the preferences store.
In [Godot 4.7.2's Windows implementation](https://github.com/godotengine/godot/blob/4.7.2-stable/platform/windows/os_windows.cpp#L2110-L2134),
that locale comes from `GetUserDefaultUILanguage`. The settings host applies the resolved
preference to `GameText` before opening, title, or Witch construction. Windows UI language
and the locale passed to the store are separate observation boundaries.
