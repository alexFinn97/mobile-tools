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

## Solution layout

```
global.json                         .NET SDK pin (10.0.404, rolls forward to later 10.0 feature bands)
src/PocketTools.slnx
src/PocketTools/                    MAUI app (net10.0-android)
  Tools/                            ITool, ToolRegistry, ToolPage base class, AddTool<> registration
  Services/                         Settings (MAUI Preferences), favourites, recents, theme
  Features/<Feature>/               One folder per screen: Page (XAML) + ViewModel (+ Tool descriptor)
  Resources/                        Styles, colours, fonts, icons
src/PocketTools.Core/               Pure calculation logic (net10.0, no MAUI) – microwave maths, unit catalogue
src/PocketTools.Core.Tests/         xUnit tests for Core
.github/workflows/build.yml         CI: build app + run tests on push/PR to master, upload unsigned APK
.github/dependabot.yml              Monthly grouped dependency updates
```

## Adding a new tool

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

**One-time phone setup:** Settings → About phone → Software information → tap **Build number** 7 times to enable
Developer options. Then Settings → Developer options → turn on **USB debugging** and/or **Wireless debugging**.

**USB:** plug the phone in, accept the "Allow USB debugging?" prompt, pick the phone in Visual Studio's run target
drop-down (Android Local Devices) and press F5.

**Wi-Fi** (phone and PC on the same network):
1. Developer options → Wireless debugging → **Pair device with pairing code**.
2. On the PC (adb lives in `<android-sdk>\platform-tools`):
   ```powershell
   adb pair <ip>:<pairing-port> <pairing-code>
   ```
   ```powershell
   adb connect <ip>:<port-shown-on-wireless-debugging-screen>
   ```
3. The phone then appears in Visual Studio's run target list; press F5.

A Debug deploy installs the app on the phone and it stays there after you unplug, but debug builds are slower
and larger than a release build.

## Signed release APK (later)

Not set up yet. When wanted:
1. Create a keystore (keep it and its passwords **out of the repo** – `*.keystore`/`*.jks` are git-ignored):
   ```powershell
   keytool -genkeypair -v -keystore pockettools.keystore -alias pockettools -keyalg RSA -keysize 2048 -validity 10000
   ```
2. Uncomment the signing `PropertyGroup` in `src/PocketTools/PocketTools.csproj`, supplying the passwords through
   environment variables, then:
   ```powershell
   dotnet publish src/PocketTools/PocketTools.csproj -c Release -f net10.0-android -p:AndroidPackageFormats=apk
   ```
3. Copy the `-Signed.apk` to the phone and install it (allow "Install unknown apps" for your file manager).
   Bump `ApplicationVersion` in the csproj for each release so it installs as an update.

## Continuous integration

`.github/workflows/build.yml` runs on every push and pull request to `master`: installs the MAUI Android workload,
builds the solution in Release, runs the tests and uploads an unsigned APK as a build artifact.
