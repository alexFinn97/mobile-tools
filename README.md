# Pocket Tools

A personal Android app (built for a Samsung Galaxy S26 Ultra) that collects small everyday tools in one place.
Built with **.NET 10 (LTS)** and **.NET MAUI**, targeting Android 8.0 (API 26) and later.

## Tools

| Tool | What it does |
|---|---|
| **Microwave timer** | Converts package cooking times between microwave wattages (e.g. 3:00 at 800 W → 2:40 at 900 W). Supports multi-stage instructions, quick-pick package wattages and remembers your microwave's wattage. Results are exact to the second. |
| **Unit converter** | From/To converter with swap for length, weight, volume, temperature, cooking volume (cups, spoons, fl oz, pints) and oven temperature (°C, fan °C, °F, gas mark). UK and US units are listed separately. Remembers the last category and units. |

The home screen shows **Favourites** (tap ☆ in a tool's top bar), **Recent** tools and **All tools**, with search.
Settings (⚙ on the home screen) has the theme (system/light/dark) and your microwave wattage.

## Adding a new tool

For a full walk-through that explains each step, see the tutorial
[Adding a tool: the Shopping list](docs/tutorials/shopping-list.md). The short version:

1. **Logic** – put any calculations in `src/PocketTools.Core/<Area>/` as plain C# and add tests in `src/PocketTools.Core.Tests/`.
2. **Descriptor** – create `src/PocketTools/Features/<Tool>/<Tool>Tool.cs` implementing `ITool`
   (`Id` is permanent: it's the route and the favourites/recents key).
3. **Icon** – add a 48×48 SVG to `src/PocketTools/Resources/Images/` (lowercase, letters/digits/underscores),
   and reference it from `Icon` as `.png`.
4. **View model** – `<Tool>ViewModel.cs` deriving from `ObservableObject` (CommunityToolkit.Mvvm). Inject
   `ISettingsService` to remember values; add keys to `SettingKeys`.
5. **Page** – `<Tool>Page.xaml` with root `tools:ToolPage`, and a code-behind constructor
   `(<Tool>ViewModel vm, ToolPageServices services) : base(<Tool>Tool.ToolId, services)`. The base class handles the
   favourite star and recents.
6. **Register** – one line in `MauiProgram.cs`:
   `services.AddTool<MyTool, MyToolPage, MyToolViewModel>();` – the tool then appears on the home screen and in search.

## Development setup (Windows)

- Visual Studio 2026 with the **.NET Multi-platform App UI development** workload (no Android emulator needed),
  plus the CLI workload so the packs match the installed .NET SDK (run elevated):
  ```powershell
  dotnet workload install maui-android
  ```
- Android SDK and JDK 17. If they're in a non-default location, Visual Studio and `dotnet build` find them through
  the registry values `AndroidSdkDirectory` / `JavaSdkDirectory` under `HKCU\SOFTWARE\Novell\Mono for Android`
  (the same values VS's **Tools → Options → Xamarin → Android Settings** page edits). Set them once, substituting
  your own paths:
  ```powershell
  reg add "HKCU\SOFTWARE\Novell\Mono for Android" /v AndroidSdkDirectory /t REG_SZ /d "<android-sdk>" /f
  ```
  ```powershell
  reg add "HKCU\SOFTWARE\Novell\Mono for Android" /v JavaSdkDirectory /t REG_SZ /d "<jdk>" /f
  ```
  Check them with `reg query "HKCU\SOFTWARE\Novell\Mono for Android"`. Without them, `dotnet test src/PocketTools.slnx`
  fails with `XA5300: The Android SDK directory could not be found` (the Core tests still run and pass).
  Builds read the values each time, so open terminals pick them up straight away; restart Visual Studio if it's open.
  To (re)install the SDK packages the app needs (this doesn't set the registry values):
  ```powershell
  dotnet build src/PocketTools/PocketTools.csproj -t:InstallAndroidDependencies -f net10.0-android -p:AndroidSdkDirectory=<android-sdk> -p:JavaSdkDirectory=<jdk> -p:AcceptAndroidSDKLicenses=True
  ```

Command line:

```powershell
dotnet test src/PocketTools.slnx
```

```powershell
dotnet build src/PocketTools/PocketTools.csproj -f net10.0-android
```

## Running on the phone

### 1. Set up the phone (once)

1. **Turn off Auto Blocker** (Samsung): Settings → Security and privacy → **Auto Blocker** → off (confirm with your
   PIN or fingerprint). While it's on, USB debugging is blocked and APKs can't be installed from a file manager.
   If your One UI version shows separate options, turning off just *Block commands via USB cable* may be enough;
   turn off *Maximum restrictions* first if it's on, as it locks the others.
   Auto Blocker protects against malicious USB connections (e.g. public charging points) and unofficial app installs,
   so consider turning it back on when you're not developing. Doing so turns USB debugging off, so you'll need to
   switch it on again next time.
2. **Enable Developer options:** Settings → About phone → Software information → tap **Build number** 7 times.
3. **Enable debugging:** Settings → Developer options → turn on **USB debugging** (and/or **Wireless debugging**).

### 2. Connect the phone

`adb` is in `<android-sdk>\platform-tools`. Add that folder to `PATH`, or call it by its full path.

**USB:**
1. Plug the phone in and unlock it.
2. On the phone, tick **Always allow from this computer** and tap **Allow** on the *Allow USB debugging?* prompt.
3. Check the PC sees it:
   ```powershell
   adb devices
   ```
   The phone should be listed as `device`. If it says `unauthorized`, the prompt wasn't accepted: unplug and
   replug, or use Developer options → *Revoke USB debugging authorisations* and try again. If nothing is listed,
   try another cable or choose *Transferring files* in the phone's USB notification.

**Wi-Fi** (phone and PC on the same network):
1. Developer options → Wireless debugging → **Pair device with pairing code**.
2. On the PC, using the IP, port and code shown on the phone:
   ```powershell
   adb pair <ip>:<pairing-port> <pairing-code>
   ```
   ```powershell
   adb connect <ip>:<port-shown-on-wireless-debugging-screen>
   ```
3. `adb devices` should now list the phone.

### 3. Install and run the app

**Command line** – builds, installs and launches the app on the connected phone (the first run takes a minute or two):
```powershell
dotnet build src/PocketTools/PocketTools.csproj -t:Run -f net10.0-android
```

**Visual Studio** – pick the phone in the run target drop-down (*Android Local Devices*) and press F5. This also
attaches the debugger.

The app stays installed after you unplug. Debug builds are slower and larger than a release build; for everyday use,
install a signed release instead (see [Release builds](#release-builds-signed-apk-over-usb)).

### 4. Disconnecting

It's safe to unplug at any time; the app keeps working without the PC (`-t:Run` doesn't attach a debugger).

- **Don't use *Clear storage* / *Clear data* on a debug build.** Debug builds keep the app's .NET assemblies in
  the app's data folder (for fast redeploys), so clearing it makes the app crash on launch. Reconnect and run the
  install command again to fix it.
- **Background processes on the PC:** the `adb` server keeps running after any `adb` command (Windows may say a
  device service is still connected when you unplug), and the C# compiler server stays loaded for a few minutes
  after a build. Both are harmless and restart when needed. To stop them:
  ```powershell
  adb kill-server
  ```
  ```powershell
  dotnet build-server shutdown
  ```
- The phone remembers the PC once you've ticked *Always allow*. If it shows as `unauthorized` again, accept the
  prompt on the phone again.

## Release builds (signed APK over USB)

A release build is optimised and doesn't depend on the PC (no fast-deployment files, so *Clear storage* is safe).
It's signed with your own key, and installed from the PC over USB with `adb`, using the phone setup and connection
from [Running on the phone](#running-on-the-phone).

### 1. Create the keystore (once)

The keystore holds your signing key. **Every release must be signed with it**: if it's lost, the app can't be
updated any more and has to be uninstalled (wiping its data) before a new key's build will install.

1. Create it outside the repo, in `%USERPROFILE%\keys\` (`keytool` is in `<jdk>\bin`):
   ```powershell
   New-Item -ItemType Directory -Force "$env:USERPROFILE\keys"
   ```
   ```powershell
   & "<jdk>\bin\keytool.exe" -genkeypair -v -keystore "$env:USERPROFILE\keys\pockettools.keystore" -alias pockettools -keyalg RSA -keysize 2048 -validity 10000
   ```
   It asks for a password and your name/organisation details (any values will do). The same password protects the
   keystore and the key.
2. **Back up** the keystore file and its password, e.g. in your password manager. Never commit them
   (`*.keystore`/`*.jks` are git-ignored).

### 2. Versions

The version comes from a git tag on `master` in the form `vMAJOR.MINOR.PATCH`, e.g. `v1.2.3`:
- Android shows it as `1.2.3`.
- The build number Android compares for updates is `MAJOR×10000 + MINOR×100 + PATCH` (`v1.2.3` → `10203`), so keep
  MINOR and PATCH below 100. Android only installs a release over an existing one if the build number is higher.

### 3. Publish

Commit everything on `master`, tag the commit and push the tag:
```powershell
git tag v1.0.0
```
```powershell
git push origin v1.0.0
```
Then publish:
```powershell
.\scripts\publish-release.ps1
```
It asks for the keystore password (used for this build only, never stored), builds from clean (a couple of minutes),
checks the APK really is signed and prints its path, `artifacts\release\<tag>\com.alex.pockettools-Signed.apk`.

**Entering the password:** type it, or right-click to paste. Ctrl+V doesn't paste into Windows PowerShell's hidden
prompt (it enters a control character, shown as a single `*`), and the script stops if it sees one. The script checks
the password against the keystore with `keytool` before building; if it says keytool wasn't found, pass
`-JavaSdkDirectory <jdk>` to turn that check on. If the build can't find the Android SDK or JDK, pass
`-AndroidSdkDirectory <android-sdk> -JavaSdkDirectory <jdk>`.

The script refuses to publish if:
- the current branch isn't `master`;
- there are uncommitted changes;
- the current commit has no `vX.Y.Z` tag, or MINOR/PATCH is 100 or more;
- the keystore isn't at `%USERPROFILE%\keys\pockettools.keystore` (pass `-KeystorePath` if you keep it elsewhere).

### 4. Install

Connect the phone as in [Connect the phone](#2-connect-the-phone).

**First install:** a debug build installed from Visual Studio or `-t:Run` is signed with a different key, so the
release can't install over it. Uninstall it first (this deletes its favourites, recents and settings):
```powershell
adb uninstall com.alex.pockettools
```
```powershell
adb install "artifacts\release\v1.0.0\com.alex.pockettools-Signed.apk"
```

**Updates:** commit, tag a higher version, publish, then install over the old one. The app's data is kept:
```powershell
adb install -r "artifacts\release\v1.0.1\com.alex.pockettools-Signed.apk"
```

**Going back to a debug build** (F5 or `-t:Run`) on the same phone works the same way in reverse: uninstall the
release first, losing its data.

### Troubleshooting

- `INSTALL_FAILED_UPDATE_INCOMPATIBLE`: the installed app was signed with a different key (usually a debug build).
  Uninstall it first, as above.
- `INSTALL_FAILED_VERSION_DOWNGRADE`: the installed version has a higher build number. Tag a higher version.
- `INSTALL_PARSE_FAILED_NO_CERTIFICATES`: the APK isn't signed. Use the APK the script printed; it refuses to finish
  if the APK it built isn't signed.
- `XA4310: $(AndroidSigningKeyStore) file ... could not be found` or `Keystore passwords not set` from the build:
  the release signing settings (`-p:SignRelease=true`) are meant to be used through the script, which checks the
  keystore and supplies the password.

## Continuous integration

`.github/workflows/build.yml` runs on every push and pull request to `master`: installs the MAUI Android workload,
builds the solution in Release, runs the tests and uploads the Release APKs as a build artifact. These only check that
the build works: one is unsigned and the other (`-Signed.apk`) is signed with a temporary debug key made on the
runner, so it can't update a release install.
