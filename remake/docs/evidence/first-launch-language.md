# First-launch language

[Issue #2798](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2798) ·
[Localization design](../application/localization-design.md#locale-preference-and-lifecycle)

The ordinary startup path passes Godot's `OS.GetLocale()` to the preferences store.
In [Godot 4.7.2's Windows implementation](https://github.com/godotengine/godot/blob/4.7.2-stable/platform/windows/os_windows.cpp#L2110-L2134),
that locale comes from `GetUserDefaultUILanguage`. The settings host applies the resolved
preference to `GameText` before opening, title, or Witch construction. Windows UI language
and the locale passed to the store are separate observation boundaries.

## Settings and file protection

**Confirmed** against the compiled Release adapter. Use a disposable external preferences root
and invoke `SettingsStore.Load` with controlled locale values. The directory layout is
`<root>/<namespace>/sf2-preferences/input.json`. Each row starts with its own namespace.

| Initial file | Input at Godot locale boundary | Applied setting |
| --- | --- | --- |
| Absent | `zh_CN`, `zh-Hant-TW` | `zh-CN` |
| Absent | `ja_JP`, empty string, null | `en` |
| Format 1 with music volume 42 and reduced flash, language omitted | `zh_TW` | `zh-CN`, both other values retained |
| Format 1 with explicit `en` and music volume 33 | `zh_CN` | `en`, volume retained |
| Format 1 with explicit `zh-CN` | `ja_JP` | `zh-CN` |

Loading leaves missing files absent and existing bytes intact. Read the omitted-language
fixture through `InputSettings.Load(path)` to exercise the read-only override parser, and
create a default draft from the Chinese settings. Both yield English. Repeat ordinary loads
under `zh_CN` with a malformed JSON file, an unsupported language, and an explicit JSON null.
Each falls back to English, rejects ordinary Apply, and backs up the exact original bytes
when explicitly reset and applied. An exclusive file handle exercises the unreadable path.
It reports a read error, uses English, and refuses even a reset write.

## Windows opening, Witch, and Settings

**Confirmed** on one Windows user account. Win32 reported UI language `0x0804` and the
selected Godot reported `zh_CN` through `OS.get_locale()`. The matrix above controls
the value supplied to the store. It does not change the account's UI language.

1. Follow the [locked SDK workflow](../development-and-verification.md#locked-net-workflow)
   for Release and Debug builds of the actual adapter. Import the project once. Resolve
   the [tracked four-role selection](../content/metadata/selection.json) in place.
2. Launch ordinary opening in Windows Godot with loopback observation enabled, Dummy
   audio, a 1920 × 1080 client and an empty disposable profile. Leave `--input-settings`
   absent. The [debug port](../verification/debug-port.md#wire-contract-version-2)
   reads `hello`, `observe host`, and `observe state`. Check the first open dialogue
   window's effective locale, then use `opening skip` to reach the title. Confirm
   into the Witch and check the greeting's locale. Use `witch skip` to reach the menu.
3. Enter Settings through its existing row. Compare effective and applied locale.
   Select Display, change Language, Back to the root page, and Apply. Check the Witch
   menu and reopened Settings, then quit from the Witch menu. Read only the disposable
   preference file. Repeat with the same profile in a fresh process to check readback
   and reverse the change, then launch once more to verify the reverse readback.

| Launch | Opening and Witch dialogue, applied Settings | Apply and reopened Settings |
| --- | --- | --- |
| Empty profile, PID 33696 | `zh-CN` | `en` |
| Cold start with saved English, PID 37708 | `en` | `zh-CN` |
| Cold start with saved Chinese, PID 23532 | `zh-CN` | No change |

The source checkpoint `0100d5a0c0c6db368b00b9a7886f69d1ade213da` was clean at build.
Its Release adapter MVID was `fc8fc00f-80e5-4f16-8e91-290ac9e17d5f`. Debug MVID
`dcbe0136-3366-4e38-9308-884d7d4d0a88` matched all three native hello responses.
Locked compilation passed with zero warnings or errors. All three hello processes
exited 0 after ordinary Quit, their launchers returned 0, and their Jobs drained to
zero active processes. Live observations showed no adapter error. Godot logged its
two-instance ObjectDB warning at shutdown.

The first two settings observers stopped on PowerShell wrappers passed to reflection.
The corrected observer passed against the same Release module. One native attempt sampled
the inactive dialogue locale before an open text window. Another completed Apply and Quit
but held only the launcher handle for exit evidence. Subsequent observations waited for
the open window and held the hello process handle through exit. Import generated
untracked UID sidecars that initially prevented planner classification. The sidecars
were moved into ignored scratch before planning the clean committed tree.

**Unknown** on native Traditional Chinese and other OS accounts. Those categories were
covered on the compiled preferences path with controlled locale input.
