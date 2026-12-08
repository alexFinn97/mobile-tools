# TODO

Open items for Pocket Tools. Tick them off (`- [x]`) or delete them when done.

## UI

- [ ] **Home page under the navigation bar.** The tool list (`CollectionView` in `Features/Home/HomePage.xaml`) still
  stops at the top of the 3-button navigation bar instead of scrolling under it like the other pages.
  `SafeAreaEdges` doesn't apply to `CollectionView`, so it needs its own fix (e.g. bottom padding from the window
  insets with `ClipToPadding` off on the Android `RecyclerView`). Only visible once there are enough tools to scroll.
- [ ] **Scroll to the bottom with the keyboard open.** When the keyboard is showing (e.g. typing a cooking time),
  the user should still be able to scroll down to the end of the page, such as the result card. The scroll views'
  bottom edge uses `SafeAreaEdges` `Container`, which lets content flow under the keyboard; `All` (bars and keyboard)
  may be what's needed, as long as content still shows through the navigation bar.
- [ ] **Check the navigation bar in light theme.** Only dark theme has been checked on the phone: the bar should be
  white with dark buttons and page content should show through it.
- [ ] **Status bar colour in dark theme.** The strip behind the clock and battery is `Primary` (#2F6B3E) while the
  top bar below it is `Tertiary` (#1F4A2A), so they don't match in dark theme.

## Release

- [ ] **Signed release APK.** Not set up yet; see "Signed release APK (later)" in the README.

## Ideas

- [ ] More tools.
