# MOM

Public-host **5.0.0.1** updates the shared UI controls and glass rendering to AethertekUI 0.3.1. Updates for the remaining existing consumers are in progress.

Window appearance offers Auto, Picker, LCARS, Glassmorphism, Spatial and Cyberpunk.
Picker and each new material retain independent Background, Controls and Text
colours; LCARS offers Background and three bar colours. Colours and palettes can
reset independently. Glass animation starts on, with speed from 0.1-10x (default
1x), three wave colours and separate wave resets. Existing access actions, fonts,
the public purple seed, language ownership and private/unknown JSON are retained.
LCARS sounds start muted. Local checks remain separate from game/GPU acceptance.

Compact mode is enabled once on upgrade. Main Compact and Transparency shortcuts start hidden; Window appearance can restore either shortcut independently and change density or opacity. Later loads retain those choices and unrelated settings.

MOM is a free public plugin by DhogGPT. Additional functionality is available through privately granted access.

Open `/mom` for information, community links, and access status. The public plugin remains installed when an access package is added or updated.

The packaged icon supplies Main branding and its expanded/collapsed title image.
Its full image space remains reserved while the host loads the texture. The
titlebar retains Window appearance and Refresh access actions; refreshing loads
an installed authenticated module through the existing access checks. The public
host does not configure the module's PvP route, job, run count or combat policy.
Image changes still require game/GPU acceptance.

The introduction has regular and compact layouts, an optional language picker and `C` checkbox, a transparency switch, and Window appearance settings. Settings retain colour, compact and language access when main controls are hidden. Opacity defaults to 100%, with automatic fade to 50% after ten seconds without window focus; normal/faded opacity and delay save through the existing shared configuration. Available languages include Vietnamese, Brazilian Portuguese, Indonesian, Polish, Turkish and Hindi. Preferences update the complete theme and preserve private fields in the shared configuration. Auto preserves the automatic theme; Picker stores independent Background, Controls and Text RGB choices and retains them when returning to Auto. Managed Segoe, symbol and selected CJK fonts wait for verified glyph coverage before drawing; Hindi uses native Windows font fallback. An unavailable Hindi menu caption becomes a disabled **Hindi (unavailable)** choice without blocking other languages. A saved Hindi selection with failed coverage shows an ASCII status and **Use English** through existing preference saving; the saved language changes only on that action. The public Release build passes; native/game acceptance of font recovery remains pending. Community support and privately granted access remain separate; **Refresh access** checks and loads an existing module through the host's original loader.

## Dalamud Release requirement

The public host checks the running Dalamud `BetaTrack` once when the plugin
instance is created. Only `release` (ignoring case and surrounding whitespace)
allows normal access loading. Staging, dev, `apiNN` previews, unknown/blank tracks
and detection errors keep the public shell enabled and immediately show only:

> You are not on Dalamud Release

Commands and Open Main/Config reopen that error window. Refresh returns false
without loading private code; access validation raises that explicit error before
processing package bytes. Directory/Validate/Refresh IPC providers remain
registered. The startup log records the captured track and diagnostic details;
callbacks reuse the decision without checking again or logging every frame.
Reloading the host makes one new check. Changing the running Dalamud branch
requires restarting the game.

Release eligibility does not replace signature, manifest, ABI or exact dependency
checks. Delivering this guard requires a public-host update; private build and
package processes are unaffected.
Developer hosts that link this source retain their existing behavior through the
existing `LOCAL_DEV_BUILD` compile flag.

Run `dotnet run --project tests/ReleaseGuard/ReleaseGuard.csproj -c Release`
for source-linked lifecycle tests with synthetic Dalamud/UI/package services.
They cover host behavior, not protected packaging or live Dalamud/APM acceptance.
Pass `-p:ReleaseGuardLocalDev=true` to check the shared developer-host path.

## Community

- [Discord](https://discord.gg/ac6gjDvR8R): visit The Dumpster Fire channel for help and discussion.
- [Ko-fi](https://ko-fi.com/mcvaxius): support the project. Support does not automatically grant access.

## Install an access update

Keep the updated public mom host installed and enabled. In `/apm`, include `mom` in the plugin list and confirm publisher trust. Copy the direct private ZIP link and click APM's global **Check clipboard for updates** button. The package contains `mom.Access.dll` and `mom.json`; APM places both in the host's `tasks` directory. Open `/mom` after the update completes.

The public host provides the access directory, validation and refresh IPC endpoints required by APM. The private plugin's **Check Updates** button uses APM's Automatic Updates option. The host requires a private access version at least as new as its own and opens the introduction with update instructions when an older build is installed.

## Build

Private modules and public shells use the current Dalamud host's ClientStructs and Dalamud assemblies. Older compiled references bind to those host instances across compatible updates; no fixed ClientStructs or Dalamud patch number, replacement ClientStructs copy, or product-version bump is needed solely for that change. Builds use the current supported bundle selected by `DalamudLibPath` / `DALAMUD_HOME`; existing public CI provisions the latest bundle. Local private launchers reuse that selected local bundle and do not download a replacement. Keep Dalamud current. Actual removed APIs or native layout changes can require C# changes and a rebuild. Package verification exercises the actual public host and checks host identity, load context and trusted paths while retaining signed payloads and exact plugin/UI contracts. Existing installed shells require one update to receive this resolver change; build/test does not install it.

This repository contains the complete public host source, loader, public trust anchor and manifest validation. It builds without private source or files from `!cryptography`. With SDK 10.0.201, Dalamud API 15 references and the sibling reviewed AethertekUI 0.3.1 checkout available, run `dotnet build mom.csproj -c Release -p:Platform=x64`. The package is `bin/x64/Release/mom/latest.zip` and includes `AethertekUI.dll` and `AethertekUI.Dalamud.dll` through an explicit public-file allow-list. The existing `Z:\momp.bat` also copies it to this repository's `latest.zip`. CI pins the published AethertekUI baseline `21e76f87fefe7989519f010eb817e0037de6555f` for the shared appearance materials. Publish shared library APIs before consumer changes. Authentication uses the repository-specific read-only SSH deploy key, which has no expiration; checkout does not persist credentials.

Public release version: `5.0.0.1`. The CLR assembly identity remains `1.0.0.0` for private-module compatibility. Private module loading shares only the exact AethertekUI assembly referenced by this host; it does not search for arbitrary adjacent dependencies.

Offline validation covers direct Debug/Release builds and public package/resource inspection. Actual host font rendering and regular/compact interaction acceptance remain pending.

## License

MOM is proprietary software. See [LICENSE](LICENSE) and the third-party notices supplied with the relevant package.

## Support logs

Use **Copy / ZIP Dalamud log** in the introduction window’s community card to create a local ZIP and open its folder. At 100 MiB or above, the first click warns that logging may have stopped and recent activity may be missing; click **Export capped log anyway** only if you still want that snapshot. Share the ZIP manually and remove exports when no longer needed. **Open Export Folder** reopens the completed export’s folder.

When XA Slave is loaded, **Open XA Slave log tools** opens its **Utility > XA Mods** panel, which contains Dalamud Log Cleaner. The existing **Copy / ZIP Dalamud log** action remains separate. Opening the panel does not run cleanup or change XA Slave settings.
