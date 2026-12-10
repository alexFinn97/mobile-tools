# Tutorial: adding a tool — the Shopping list

This tutorial builds the **Shopping list** tool from `docs/TODO.md`, from an empty branch to a working tool on your
phone. On the way it explains how Pocket Tools fits together, so by the end you can add any tool yourself.

It assumes you know C#. MAUI and MVVM ideas are explained the first time they come up.

> Work on the `feature/shopping-list` branch. Every code block is the complete, final code: copy it as it is.
> The code was built and unit-tested before this tutorial was written. A few behaviours can only be checked on a
> real phone; they're marked **📱 Check on the phone**.

## Contents

0. [What we're building](#0-what-were-building)
1. [How a tool plugs into the app](#1-how-a-tool-plugs-into-the-app)
2. [The model (PocketTools.Core)](#2-the-model-pockettoolscore)
3. [Unit tests](#3-unit-tests)
4. [The tool descriptor](#4-the-tool-descriptor)
5. [The icon](#5-the-icon)
6. [A setting key for saving](#6-a-setting-key-for-saving)
7. [Dialogs from a view model](#7-dialogs-from-a-view-model)
8. [The view models](#8-the-view-models)
9. [The page](#9-the-page)
10. [Registering everything](#10-registering-everything)
11. [Docs](#11-docs)
12. [Build, run and check](#12-build-run-and-check)
13. [Where to go next](#13-where-to-go-next)

---

## 0. What we're building

One card per shop. Each card lists the items to buy there; you tick them off as you go. Below the cards is a
**+ Add new store** card. Everything is saved, so the list is still there next time.

| Feature | Behaviour |
|---|---|
| First open | Empty: only the **+ Add new store** card |
| Add a store | Tap **+ Add new store**, type a name in the pop-up |
| Add items | Tap **+ Add new item** in a card. A text box appears; press Enter to add an item. The box stays open for the next one; **Done** closes it |
| Tick / untick | Tap anywhere on the row. Ticked items turn grey with a green tick and move to the **bottom** of the card. Unticked items go back to the **end of the unticked items** |
| Edit / delete an item | Long-press the row: **Edit** or **Delete**. Or swipe the row left and tap **Delete** |
| Store options | The **⋮** on a card: **Rename**, **Move up**, **Move down**, **Clear ticked items**, **Delete** (asks first). Options that don't apply are hidden |
| Names | Spaces around a name are trimmed; blank names are ignored; duplicates are allowed |
| Card height | Each card is as tall as its contents |

### Files you'll create or change

```text
src/PocketTools.Core/Shopping/ShoppingList.cs          new  the model and its rules
src/PocketTools.Core/Shopping/ShoppingListJson.cs      new  saving to / loading from JSON
src/PocketTools.Core.Tests/ShoppingListTests.cs        new  unit tests
src/PocketTools/Features/Shopping/ShoppingListTool.cs  new  name, icon and id for the home screen
src/PocketTools/Features/Shopping/ShoppingListViewModel.cs  new
src/PocketTools/Features/Shopping/StoreViewModel.cs    new
src/PocketTools/Features/Shopping/ItemViewModel.cs     new
src/PocketTools/Features/Shopping/ShoppingListPage.xaml     new  the screen
src/PocketTools/Features/Shopping/ShoppingListPage.xaml.cs  new
src/PocketTools/Resources/Images/tool_shopping.svg     new  home screen icon
src/PocketTools/Services/IDialogService.cs             new  pop-ups for view models
src/PocketTools/Services/ISettingsService.cs           edit one setting key
src/PocketTools/Resources/Styles/AppStyles.xaml        edit two styles
src/PocketTools/PocketTools.csproj                     edit one package
src/PocketTools/MauiProgram.cs                         edit registration
README.md, docs/TODO.md                                edit
```

---

## 1. How a tool plugs into the app

Read this section with the files open; it's a tour, there's nothing to type yet.

### Two projects

- **`src/PocketTools.Core`** is plain .NET (`net10.0`) with no MAUI or Android code. Rules and calculations live
  here (`MicrowaveCalculator`, `UnitConverter`), so `src/PocketTools.Core.Tests` can test them quickly on your PC
  without building an Android app.
- **`src/PocketTools`** is the MAUI app: pages, view models, services and Android bits. It references Core.

### MVVM in one paragraph

Every screen is split three ways. The **view** is the page: XAML that describes what's on screen. The **view model**
is a C# class holding what the page shows (properties) and what it can do (commands); it knows nothing about
buttons or layouts. The **model** is the underlying data and rules (here, in Core). The view talks to the view model
only through **bindings**: `Text="{Binding Name}"` means "show the view model's `Name`, and update when it changes".
The view model announces changes by raising `PropertyChanged` (the `INotifyPropertyChanged` interface), which
CommunityToolkit.Mvvm writes for you.

### The tool system

Open these four files in [`src/PocketTools/Tools`](../../src/PocketTools/Tools):

- **[`ITool.cs`](../../src/PocketTools/Tools/ITool.cs)** — what the home screen needs to know about a tool: `Id`,
  `Name`, `Description`, `Icon`, `Keywords`. The `Id` is also the navigation route and the key that favourites and
  recents are saved under, so it must never change once you've installed the tool.
- **[`ToolServiceCollectionExtensions.cs`](../../src/PocketTools/Tools/ToolServiceCollectionExtensions.cs)** —
  `AddTool<TTool, TPage, TViewModel>()` does three things:
  1. registers the descriptor as an `ITool` singleton (one shared instance),
  2. registers the page and view model as *transient* (a new instance every time the page opens),
  3. calls `Routing.RegisterRoute(tool.Id, typeof(TPage))`, so `Shell.Current.GoToAsync("shopping-list")` opens it.
- **[`ToolRegistry.cs`](../../src/PocketTools/Tools/ToolRegistry.cs)** — receives every registered `ITool` and
  provides the list and search the home screen uses. A tool appears on the home screen just by being registered.
- **[`ToolPage.cs`](../../src/PocketTools/Tools/ToolPage.cs)** — base class for tool pages. It sets the title, adds
  the ☆ favourite button and records the tool in Recents when it opens. Your page inherits all that for free.

### Dependency injection (DI)

[`MauiProgram.cs`](../../src/PocketTools/MauiProgram.cs) registers services in `builder.Services`. When Shell opens
a page, DI creates it and fills in its constructor parameters: `MicrowavePage(MicrowaveViewModel viewModel,
ToolPageServices services)` gets a fresh `MicrowaveViewModel`, which itself gets the `ISettingsService` singleton.
You don't `new` up pages, their view models or services; you ask for them in a constructor. (Small child objects
like the per-store view models in step 8 are still created with `new`.)

### The worked example

Skim [`Features/Microwave`](../../src/PocketTools/Features/Microwave): `MicrowaveTool.cs` (descriptor),
`MicrowaveViewModel.cs`, `MicrowavePage.xaml` and its code-behind. The shopping list follows the same shape, plus a
model in Core because it has real rules (ordering, saving).

---

## 2. The model (PocketTools.Core)

The model is the shopping list itself and its rules, as plain C#. Putting the rules here (not in the view model)
means:

- they can be unit tested without a phone,
- the view model only has to *mirror* changes on screen, not decide them.

### The design

- `ShoppingList` holds `ShoppingStore`s; each store holds `ShoppingItem`s.
- Collections are exposed as `IReadOnlyList`, and setters are `private`/`internal`, so code outside Core can only
  change the list through methods. That's what guarantees "unticked items always come before ticked items": the
  only way to tick something is `SetTicked`, which also moves it.
- Methods that move things return an **`IndexChange(From, To)`**. The view model keeps its own list of row view
  models in the same order, and uses `From`/`To` to make the same move on screen
  (`ObservableCollection.Move(from, to)`). The alternative, rebuilding every row after each change, would close
  the "new item" box and could jump the scroll position.
- Names go through `Names.Clean`, which trims and turns blank into `null`. `if (Names.Clean(name) is not { } clean)`
  is pattern matching: "if the result isn't a non-null value (call it `clean`), stop".

Create `src/PocketTools.Core/Shopping/ShoppingList.cs`:

```csharp
namespace PocketTools.Core.Shopping;

/// <summary>
/// The whole shopping list: stores in the order they're shown, each with its own items.
/// Plain C# with no MAUI types, so the rules can be unit tested.
/// </summary>
public sealed class ShoppingList
{
    private readonly List<ShoppingStore> _stores = [];

    public IReadOnlyList<ShoppingStore> Stores => _stores;

    /// <summary>Adds a store at the end. Returns null (and adds nothing) if the name is blank.</summary>
    public ShoppingStore? AddStore(string? name)
    {
        if (Names.Clean(name) is not { } clean)
        {
            return null;
        }

        var store = new ShoppingStore(clean);
        _stores.Add(store);
        return store;
    }

    public bool RemoveStore(ShoppingStore store) => _stores.Remove(store);

    /// <summary>
    /// Moves a store <paramref name="offset"/> places (-1 = up, +1 = down).
    /// Returns where it moved from and to, or null if it's already at that end.
    /// </summary>
    public IndexChange? MoveStore(ShoppingStore store, int offset)
    {
        var from = _stores.IndexOf(store);
        var to = from + offset;
        if (from < 0 || offset == 0 || to < 0 || to >= _stores.Count)
        {
            return null;
        }

        _stores.RemoveAt(from);
        _stores.Insert(to, store);
        return new IndexChange(from, to);
    }
}

/// <summary>One store's card: a name and its items, unticked items first.</summary>
public sealed class ShoppingStore
{
    private readonly List<ShoppingItem> _items = [];

    internal ShoppingStore(string name) => Name = name;

    public string Name { get; private set; }

    /// <summary>Always ordered with every unticked item before every ticked one.</summary>
    public IReadOnlyList<ShoppingItem> Items => _items;

    public bool HasTickedItems => _items.Any(i => i.IsTicked);

    /// <summary>The item's position in <see cref="Items"/>, or -1 if it isn't in this store.</summary>
    public int IndexOf(ShoppingItem item) => _items.IndexOf(item);

    /// <summary>Where the unticked items end and the ticked ones start.</summary>
    private int UntickedCount => _items.Count(i => !i.IsTicked);

    /// <summary>Renames the store. Returns false (and changes nothing) if the name is blank.</summary>
    public bool Rename(string? name)
    {
        if (Names.Clean(name) is not { } clean)
        {
            return false;
        }

        Name = clean;
        return true;
    }

    /// <summary>
    /// Adds an unticked item after the other unticked items (so above any ticked ones).
    /// Returns null (and adds nothing) if the name is blank.
    /// </summary>
    public ShoppingItem? AddItem(string? name)
    {
        if (Names.Clean(name) is not { } clean)
        {
            return null;
        }

        var item = new ShoppingItem(clean);
        _items.Insert(UntickedCount, item);
        return item;
    }

    public bool RemoveItem(ShoppingItem item) => _items.Remove(item);

    /// <summary>
    /// Ticks or unticks an item and moves it: a ticked item goes to the very bottom, an unticked one goes to the end
    /// of the unticked items. Returns where it moved from and to, or null if nothing changed.
    /// </summary>
    public IndexChange? SetTicked(ShoppingItem item, bool isTicked)
    {
        var from = _items.IndexOf(item);
        if (from < 0 || item.IsTicked == isTicked)
        {
            return null;
        }

        _items.RemoveAt(from);
        item.IsTicked = isTicked;
        var to = isTicked ? _items.Count : UntickedCount;
        _items.Insert(to, item);
        return new IndexChange(from, to);
    }

    /// <summary>Deletes every ticked item. Returns how many were deleted.</summary>
    public int ClearTicked() => _items.RemoveAll(i => i.IsTicked);
}

public sealed class ShoppingItem
{
    internal ShoppingItem(string name) => Name = name;

    public string Name { get; private set; }

    /// <summary>Change it through <see cref="ShoppingStore.SetTicked"/>, which also moves the item.</summary>
    public bool IsTicked { get; internal set; }

    /// <summary>Renames the item. Returns false (and changes nothing) if the name is blank.</summary>
    public bool Rename(string? name)
    {
        if (Names.Clean(name) is not { } clean)
        {
            return false;
        }

        Name = clean;
        return true;
    }
}

/// <summary>A move within a list, so the UI can make the same move in its own copy.</summary>
public readonly record struct IndexChange(int From, int To);

internal static class Names
{
    /// <summary>The name without surrounding spaces, or null if there's nothing left.</summary>
    public static string? Clean(string? name) => string.IsNullOrWhiteSpace(name) ? null : name.Trim();
}
```

The ordering rule, worked through with *Potatoes, Chips, Carrots*:

| Action | Result | Why |
|---|---|---|
| Tick Potatoes | Chips, Carrots, ~~Potatoes~~ | ticked → very bottom (`to = _items.Count` after removing it) |
| Tick Chips | Carrots, ~~Potatoes~~, ~~Chips~~ | the latest ticked item goes last |
| Untick Chips | Carrots, Chips, ~~Potatoes~~ | unticked → end of unticked items (`to = UntickedCount`) |
| Add Milk | Carrots, Chips, Milk, ~~Potatoes~~ | new items also go to the end of the unticked items |

### Saving as JSON

The list is saved as one JSON string (step 6 stores it). [System.Text.Json](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/overview)
is built into .NET, so there's no package to add. Two design points:

- **Separate "saved shape" records** (`ShoppingListData`, `StoreData`, `ItemData`). The serializer needs public
  setters or constructors; the model deliberately doesn't have them. Keeping the saved shape separate also means
  you can reorganise the model later without breaking saved lists. The property names (`Stores`, `Name`, `Items`,
  `IsTicked`) *are* the saved format: renaming them would lose saved data.
- **Source generation** (`ShoppingJsonContext`). Release Android builds are *trimmed* (unused code is stripped to
  shrink the APK), and in trimmed apps System.Text.Json's reflection mode is switched off: plain
  `JsonSerializer.Serialize(data)` would work in Debug and throw in your release build. The `[JsonSerializable]`
  attribute makes the compiler generate the JSON code at build time instead.

Loading never throws: nothing saved, or unreadable text, gives an empty list. It also rebuilds the list through
`AddStore`/`AddItem`/`SetTicked`, so loaded data obeys the same rules as data typed in.

Create `src/PocketTools.Core/Shopping/ShoppingListJson.cs`:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PocketTools.Core.Shopping;

/// <summary>Converts a <see cref="ShoppingList"/> to and from JSON text for saving.</summary>
public static class ShoppingListJson
{
    public static string Serialize(ShoppingList list)
    {
        var data = new ShoppingListData(list.Stores
            .Select(store => new StoreData(store.Name, store.Items
                .Select(item => new ItemData(item.Name, item.IsTicked))
                .ToList()))
            .ToList());
        return JsonSerializer.Serialize(data, ShoppingJsonContext.Default.ShoppingListData);
    }

    /// <summary>Reads saved JSON. Returns an empty list if there's nothing saved or the text can't be read.</summary>
    public static ShoppingList Deserialize(string? json)
    {
        var list = new ShoppingList();
        if (string.IsNullOrWhiteSpace(json))
        {
            return list;
        }

        ShoppingListData? data;
        try
        {
            data = JsonSerializer.Deserialize(json, ShoppingJsonContext.Default.ShoppingListData);
        }
        catch (JsonException)
        {
            return list;
        }

        // Rebuild through the normal methods, so loaded data follows the same rules (no blank names, ticked last).
        foreach (var storeData in data?.Stores ?? [])
        {
            if (storeData is null || list.AddStore(storeData.Name) is not { } store)
            {
                continue;
            }

            foreach (var itemData in storeData.Items ?? [])
            {
                if (itemData is not null && store.AddItem(itemData.Name) is { } item && itemData.IsTicked)
                {
                    store.SetTicked(item, true);
                }
            }
        }

        return list;
    }
}

// The saved shape. Kept separate from the model so the model can keep its setters private.
internal sealed record ShoppingListData(List<StoreData>? Stores);

internal sealed record StoreData(string? Name, List<ItemData>? Items);

internal sealed record ItemData(string? Name, bool IsTicked);

/// <summary>
/// Generates the JSON code at build time. Release Android builds are trimmed, and trimmed apps turn off
/// System.Text.Json's reflection-based mode, so a plain JsonSerializer.Serialize(data) would throw there.
/// </summary>
[JsonSerializable(typeof(ShoppingListData))]
internal sealed partial class ShoppingJsonContext : JsonSerializerContext;
```

---

## 3. Unit tests

The tests use [xUnit](https://xunit.net/), like the existing ones. `[Fact]` is a single test; `[Theory]` with
`[InlineData(...)]` runs the same test once per data row. Each test follows *arrange, act, assert*: set up, do one
thing, check the result. Things like `["Chips", "Carrots"]` are C# collection expressions.

Create `src/PocketTools.Core.Tests/ShoppingListTests.cs`:

```csharp
using PocketTools.Core.Shopping;

namespace PocketTools.Core.Tests;

public class ShoppingListTests
{
    private static string[] Names(ShoppingStore store) => store.Items.Select(i => i.Name).ToArray();

    private static ShoppingStore StoreWith(params string[] items)
    {
        var store = new ShoppingList().AddStore("Lidl")!;
        foreach (var item in items)
        {
            store.AddItem(item);
        }

        return store;
    }

    [Fact]
    public void AddStore_TrimsTheName()
    {
        var list = new ShoppingList();

        var store = list.AddStore("  Lidl ");

        Assert.Equal("Lidl", store?.Name);
        Assert.Single(list.Stores);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankNames_AreIgnored(string? name)
    {
        var list = new ShoppingList();
        var store = list.AddStore("Lidl")!;
        var item = store.AddItem("Chips")!;

        Assert.Null(list.AddStore(name));
        Assert.Null(store.AddItem(name));
        Assert.False(store.Rename(name));
        Assert.False(item.Rename(name));

        Assert.Single(list.Stores);
        Assert.Equal("Lidl", store.Name);
        Assert.Equal(["Chips"], Names(store));
    }

    [Fact]
    public void DuplicateNames_AreAllowed()
    {
        var store = StoreWith("Chips", "Chips");

        Assert.Equal(["Chips", "Chips"], Names(store));
    }

    [Fact]
    public void SetTicked_MovesTheItemToTheBottom()
    {
        var store = StoreWith("Potatoes", "Chips", "Carrots");

        var change = store.SetTicked(store.Items[0], true);

        Assert.Equal(new IndexChange(0, 2), change);
        Assert.Equal(["Chips", "Carrots", "Potatoes"], Names(store));
        Assert.True(store.Items[2].IsTicked);
    }

    [Fact]
    public void SetTicked_PutsTheLatestTickedItemLast()
    {
        var store = StoreWith("Potatoes", "Chips", "Carrots");

        store.SetTicked(store.Items[0], true); // Potatoes
        store.SetTicked(store.Items[0], true); // Chips

        Assert.Equal(["Carrots", "Potatoes", "Chips"], Names(store));
    }

    [Fact]
    public void Unticking_MovesTheItemToTheEndOfTheUntickedItems()
    {
        var store = StoreWith("Potatoes", "Chips", "Carrots");
        store.SetTicked(store.Items[0], true); // Chips, Carrots, [Potatoes]
        store.SetTicked(store.Items[0], true); // Carrots, [Potatoes], [Chips]

        var change = store.SetTicked(store.Items[2], false); // untick Chips

        Assert.Equal(new IndexChange(2, 1), change);
        Assert.Equal(["Carrots", "Chips", "Potatoes"], Names(store));
        Assert.False(store.Items[1].IsTicked);
    }

    [Fact]
    public void SetTicked_ReturnsNullWhenNothingChanges()
    {
        var store = StoreWith("Chips");

        Assert.Null(store.SetTicked(store.Items[0], false));
    }

    [Fact]
    public void AddItem_GoesAboveTickedItems()
    {
        var store = StoreWith("Potatoes", "Chips");
        store.SetTicked(store.Items[0], true); // Chips, [Potatoes]

        store.AddItem("Carrots");

        Assert.Equal(["Chips", "Carrots", "Potatoes"], Names(store));
    }

    [Fact]
    public void ClearTicked_RemovesOnlyTickedItems()
    {
        var store = StoreWith("Potatoes", "Chips", "Carrots");
        store.SetTicked(store.Items[0], true);
        store.SetTicked(store.Items[0], true);
        Assert.True(store.HasTickedItems);

        var removed = store.ClearTicked();

        Assert.Equal(2, removed);
        Assert.Equal(["Carrots"], Names(store));
        Assert.False(store.HasTickedItems);
    }

    [Fact]
    public void RenameAndRemove_Work()
    {
        var list = new ShoppingList();
        var store = list.AddStore("Lidl")!;
        var item = store.AddItem("Potatos")!;

        Assert.True(item.Rename(" Potatoes "));
        Assert.True(store.Rename("Aldi"));
        Assert.Equal("Potatoes", item.Name);
        Assert.Equal("Aldi", store.Name);

        Assert.True(store.RemoveItem(item));
        Assert.Empty(store.Items);
        Assert.True(list.RemoveStore(store));
        Assert.Empty(list.Stores);
    }

    [Fact]
    public void MoveStore_MovesOnePlaceAndStopsAtTheEnds()
    {
        var list = new ShoppingList();
        var lidl = list.AddStore("Lidl")!;
        var aldi = list.AddStore("Aldi")!;

        Assert.Null(list.MoveStore(lidl, -1)); // already first
        Assert.Null(list.MoveStore(aldi, +1)); // already last

        Assert.Equal(new IndexChange(1, 0), list.MoveStore(aldi, -1));
        Assert.Equal(["Aldi", "Lidl"], list.Stores.Select(s => s.Name));
    }

    [Fact]
    public void Json_RoundTripsStoresItemsAndTicks()
    {
        var list = new ShoppingList();
        var lidl = list.AddStore("Lidl")!;
        lidl.AddItem("Potatoes");
        lidl.AddItem("Chips");
        lidl.SetTicked(lidl.Items[0], true);
        list.AddStore("Aldi")!.AddItem("Carrots");

        var loaded = ShoppingListJson.Deserialize(ShoppingListJson.Serialize(list));

        Assert.Equal(["Lidl", "Aldi"], loaded.Stores.Select(s => s.Name));
        Assert.Equal(["Chips", "Potatoes"], Names(loaded.Stores[0]));
        Assert.Equal([false, true], loaded.Stores[0].Items.Select(i => i.IsTicked));
        Assert.Equal(["Carrots"], Names(loaded.Stores[1]));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{}")]
    [InlineData("{\"Stores\":[null,{\"Name\":\" \"}]}")]
    public void Json_UnreadableOrEmptyData_GivesAnEmptyList(string? json)
    {
        Assert.Empty(ShoppingListJson.Deserialize(json).Stores);
    }
}
```

Run just the Core tests (fast, no Android build):

```powershell
dotnet test src/PocketTools.Core.Tests/PocketTools.Core.Tests.csproj
```

All tests should pass, the existing ones included. If you change a rule later, change its test first and watch it
fail; that's how you know the test checks what you think it does.

---

## 4. The tool descriptor

Now the app side. The feature folder is `Features/Shopping`, not `Features/ShoppingList`: the folder name becomes
the namespace, and a namespace `PocketTools.Features.ShoppingList` would clash with the `ShoppingList` class from
Core (inside that namespace, `ShoppingList` would mean the namespace, not the class).

Create `src/PocketTools/Features/Shopping/ShoppingListTool.cs`:

```csharp
using PocketTools.Tools;

namespace PocketTools.Features.Shopping;

public sealed class ShoppingListTool : ITool
{
    public const string ToolId = "shopping-list";

    public string Id => ToolId;

    public string Name => "Shopping list";

    public string Description => "A list for each shop to tick off as you go";

    public string Icon => "tool_shopping.png";

    public IReadOnlyList<string> Keywords { get; } = ["groceries", "shop", "store", "supermarket", "checklist", "food"];
}
```

- `ToolId` is a `const` so the page can pass it to `ToolPage` (step 9). `shopping-list` is permanent.
- `Keywords` are extra words the home search matches, on top of the name and description.

---

## 5. The icon

`PocketTools.csproj` includes everything in `Resources/Images` as `MauiImage`. At build time MAUI turns each SVG
into PNGs for every screen density, so you reference it as **`.png`**. File names must be lowercase letters,
digits and underscores (Android resource rules). Use the app's colours from
[`Colors.xaml`](../../src/PocketTools/Resources/Styles/Colors.xaml): green `#2F6B3E`, dark green `#1F4A2A`,
mustard `#E0A526`.

Create `src/PocketTools/Resources/Images/tool_shopping.svg` (a basket with a tick; open it in a browser to see it,
and change it whenever you like):

```xml
<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 48 48">
  <path d="M15 18 22 7M33 18 26 7" fill="none" stroke="#1F4A2A" stroke-width="3" stroke-linecap="round"/>
  <rect x="4" y="16" width="40" height="7" rx="3.5" fill="#2F6B3E"/>
  <path d="M8 23h32l-3.5 17a3 3 0 0 1-3 2.5H14.5a3 3 0 0 1-3-2.5z" fill="#2F6B3E"/>
  <path d="M16 32.5l5 5 11-11" fill="none" stroke="#E0A526" stroke-width="3.5" stroke-linecap="round" stroke-linejoin="round"/>
</svg>
```

---

## 6. A setting key for saving

[`ISettingsService`](../../src/PocketTools/Services/ISettingsService.cs) is a small key–value store, backed by MAUI
`Preferences` (Android's SharedPreferences) in
[`PreferencesSettingsService.cs`](../../src/PocketTools/Services/PreferencesSettingsService.cs). The whole list is
saved as one JSON string under one key with `GetString`/`SetString`.

That's a good fit for a personal list of a few dozen items: one read when the page opens, one small write per
change. It would stop being a good fit for thousands of items or data you query (that's when you'd move to a
database such as SQLite).

All keys live in `SettingKeys` so they're never mistyped or reused. In
`src/PocketTools/Services/ISettingsService.cs`, add the `ShoppingList` line:

```csharp
    public const string ConverterCategory = "converter.category";
    public const string ShoppingList = "shopping.list";
```

Like a tool `Id`, a key is permanent once released: renaming it would orphan everyone's saved list.

---

## 7. Dialogs from a view model

Adding a store, renaming, and the ⋮ menu all need pop-ups. MAUI's pop-ups are methods on a page:
`DisplayPromptAsync` (ask for text), `DisplayActionSheetAsync` (pick from a list) and `DisplayAlertAsync`
(yes/no). In .NET 10 these are the names to use: the older `DisplayAlert`/`DisplayActionSheet` are obsolete.

A view model shouldn't hold a page. So we put the pop-ups behind an interface, `IDialogService`, and give MAUI's
version to DI. The view model asks for "a prompt" and doesn't care how it's shown; a unit test could pass in a
fake that returns canned answers.

`Shell.Current.CurrentPage` is whichever page is showing. `DisplayActionSheetAsync` returns the text of the button
tapped, or the cancel text (or `null`) when cancelled; `ChooseAsync` turns both into `null`. `Keyboard.Text` starts
names with a capital letter.

Create `src/PocketTools/Services/IDialogService.cs`:

```csharp
namespace PocketTools.Services;

/// <summary>
/// Pop-up dialogs, for view models. A view model doesn't know which page is showing, so it asks this service
/// instead of calling a page's Display...Async methods itself.
/// </summary>
public interface IDialogService
{
    /// <summary>Asks for some text. Returns null if cancelled.</summary>
    Task<string?> PromptAsync(string title, string message, string accept, string initialValue = "");

    /// <summary>Shows a list of choices. Returns the chosen one, or null if cancelled.</summary>
    Task<string?> ChooseAsync(string title, IEnumerable<string> choices);

    /// <summary>Asks a yes/no question. Returns true if <paramref name="accept"/> was tapped.</summary>
    Task<bool> ConfirmAsync(string title, string message, string accept);
}

/// <summary><see cref="IDialogService"/> that shows the dialogs on Shell's current page.</summary>
public sealed class ShellDialogService : IDialogService
{
    private const string Cancel = "Cancel";

    private static Page CurrentPage => Shell.Current.CurrentPage;

    public Task<string?> PromptAsync(string title, string message, string accept, string initialValue = "")
        => CurrentPage.DisplayPromptAsync(title, message, accept, Cancel, keyboard: Keyboard.Text, initialValue: initialValue);

    public async Task<string?> ChooseAsync(string title, IEnumerable<string> choices)
    {
        var choice = await CurrentPage.DisplayActionSheetAsync(title, Cancel, null, [.. choices]);
        return choice == Cancel ? null : choice;
    }

    public Task<bool> ConfirmAsync(string title, string message, string accept)
        => CurrentPage.DisplayAlertAsync(title, message, accept, Cancel);
}
```

---

## 8. The view models

There are three, matching the three levels on screen:

```text
ShoppingListViewModel          the page; owns the ShoppingList, loads and saves
 └─ StoreViewModel (per card)   card name, items, "new item" box, ⋮ menu
     └─ ItemViewModel (per row) name, ticked, tap / long-press / swipe actions
```

### CommunityToolkit.Mvvm in brief

The toolkit writes the repetitive MVVM code for you with *source generators* (code generated at build time; that's
why the classes are `partial`):

- **`ObservableObject`** — base class providing `PropertyChanged` and `OnPropertyChanged(nameof(X))`.
- **`[ObservableProperty] public partial bool IsAddingItem { get; set; }`** — generates the property body: store
  the value, raise `PropertyChanged` if it changed. (Partial properties are the newer form of this; the existing
  view models use the same.)
- **`[RelayCommand] private void AddItem()`** — generates a public `AddItemCommand` property (an `ICommand`) that
  XAML can bind a button to. For a method returning `Task`, it generates an async command. The command is named
  after the method, plus `Command`.

### Collections

`ObservableCollection<T>` is a list that tells bound views when items are added, removed or moved, so the screen
updates itself. Each view model keeps one in the same order as the model's list and mirrors every change:

```csharp
if (Store.SetTicked(item.Item, !item.IsTicked) is { } change)   // 1. change the model
{
    item.Refresh();                                              // 2. the row re-reads Name/IsTicked
    Items.Move(change.From, change.To);                          // 3. the screen makes the same move
    _owner.Save();                                               // 4. save
}
```

That's the pattern for every action: **model first, then mirror, then save.** Saving after every change means
nothing is lost if Android closes the app in the background.

### Reading from the model

`ItemViewModel.Name` is `=> Item.Name`: it reads straight from the model, so there's only one copy of the data.
The catch is that the model can't raise `PropertyChanged`, so after changing it the view model calls
`OnPropertyChanged(nameof(Name))` itself (`ItemViewModel.Refresh`, `StoreViewModel.RenameAsync`).

### Who does what

Item actions are *triggered* on the row but *handled* by the store (`ToggleItem`, `DeleteItem`, `ShowItemMenu`),
because the store owns the collection the row sits in. Likewise moving or deleting a store is handled by the page
view model. Each child gets a reference to its parent through its constructor.

Create `src/PocketTools/Features/Shopping/ShoppingListViewModel.cs`:

```csharp
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Core.Shopping;
using PocketTools.Services;

namespace PocketTools.Features.Shopping;

/// <summary>The whole page: the store cards and the "+ Add new store" card.</summary>
public partial class ShoppingListViewModel : ObservableObject
{
    private readonly ISettingsService _settings;
    private readonly ShoppingList _list;

    public ShoppingListViewModel(ISettingsService settings, IDialogService dialogs)
    {
        _settings = settings;
        Dialogs = dialogs;
        _list = ShoppingListJson.Deserialize(settings.GetString(SettingKeys.ShoppingList, string.Empty));
        Stores = new(_list.Stores.Select(store => new StoreViewModel(store, this)));
    }

    /// <summary>One view model per store, always in the same order as <see cref="ShoppingList.Stores"/>.</summary>
    public ObservableCollection<StoreViewModel> Stores { get; }

    internal IDialogService Dialogs { get; }

    /// <summary>Saves the whole list. Called after every change, so nothing is lost if the app is closed.</summary>
    internal void Save() => _settings.SetString(SettingKeys.ShoppingList, ShoppingListJson.Serialize(_list));

    [RelayCommand]
    private async Task AddStore()
    {
        var name = await Dialogs.PromptAsync("New store", "Which shop is this list for?", "Add");
        if (_list.AddStore(name) is { } store)
        {
            Stores.Add(new StoreViewModel(store, this));
            Save();
        }
    }

    internal bool CanMoveStore(StoreViewModel store, int offset)
    {
        var to = Stores.IndexOf(store) + offset;
        return to >= 0 && to < Stores.Count;
    }

    internal void MoveStore(StoreViewModel store, int offset)
    {
        if (_list.MoveStore(store.Store, offset) is { } change)
        {
            Stores.Move(change.From, change.To);
            Save();
        }
    }

    internal void RemoveStore(StoreViewModel store)
    {
        if (_list.RemoveStore(store.Store))
        {
            Stores.Remove(store);
            Save();
        }
    }
}
```

Its constructor loads the saved list; DI supplies `ISettingsService` and `IDialogService`. `Dialogs` is `internal`
so the store view models can use it without it becoming something XAML could bind to.

Create `src/PocketTools/Features/Shopping/StoreViewModel.cs`:

```csharp
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Core.Shopping;

namespace PocketTools.Features.Shopping;

/// <summary>One store's card.</summary>
public partial class StoreViewModel : ObservableObject
{
    // Menu choices. The text is shown in the menu and also used to tell which one was picked.
    private const string RenameChoice = "Rename";
    private const string MoveUpChoice = "Move up";
    private const string MoveDownChoice = "Move down";
    private const string ClearTickedChoice = "Clear ticked items";
    private const string EditChoice = "Edit";
    private const string DeleteChoice = "Delete";

    private readonly ShoppingListViewModel _owner;

    public StoreViewModel(ShoppingStore store, ShoppingListViewModel owner)
    {
        Store = store;
        _owner = owner;
        Items = new(store.Items.Select(item => new ItemViewModel(item, this)));
    }

    public ShoppingStore Store { get; }

    public string Name => Store.Name;

    /// <summary>One view model per item, always in the same order as <see cref="ShoppingStore.Items"/>.</summary>
    public ObservableCollection<ItemViewModel> Items { get; }

    /// <summary>Whether the "new item" box is showing.</summary>
    [ObservableProperty]
    public partial bool IsAddingItem { get; set; }

    [ObservableProperty]
    public partial string NewItemText { get; set; } = string.Empty;

    [RelayCommand]
    private void StartAddingItem() => IsAddingItem = true;

    /// <summary>Adds what's in the box and empties it, leaving the box open for the next item.</summary>
    [RelayCommand]
    private void AddItem()
    {
        if (Store.AddItem(NewItemText) is { } item)
        {
            Items.Insert(Store.IndexOf(item), new ItemViewModel(item, this));
            _owner.Save();
        }

        NewItemText = string.Empty;
    }

    /// <summary>Closes the box, first adding anything typed but not yet added.</summary>
    [RelayCommand]
    private void StopAddingItem()
    {
        AddItem();
        IsAddingItem = false;
    }

    [RelayCommand]
    private async Task ShowMenu()
    {
        List<string> choices = [RenameChoice];
        if (_owner.CanMoveStore(this, -1))
        {
            choices.Add(MoveUpChoice);
        }

        if (_owner.CanMoveStore(this, +1))
        {
            choices.Add(MoveDownChoice);
        }

        if (Store.HasTickedItems)
        {
            choices.Add(ClearTickedChoice);
        }

        choices.Add(DeleteChoice);

        switch (await _owner.Dialogs.ChooseAsync(Name, choices))
        {
            case RenameChoice:
                await RenameAsync();
                break;
            case MoveUpChoice:
                _owner.MoveStore(this, -1);
                break;
            case MoveDownChoice:
                _owner.MoveStore(this, +1);
                break;
            case ClearTickedChoice:
                ClearTicked();
                break;
            case DeleteChoice:
                await DeleteAsync();
                break;
        }
    }

    private async Task RenameAsync()
    {
        var name = await _owner.Dialogs.PromptAsync("Rename store", "New name", "Rename", Name);
        if (Store.Rename(name))
        {
            OnPropertyChanged(nameof(Name));
            _owner.Save();
        }
    }

    private void ClearTicked()
    {
        Store.ClearTicked();
        foreach (var item in Items.Where(i => i.IsTicked).ToList())
        {
            Items.Remove(item);
        }

        _owner.Save();
    }

    private async Task DeleteAsync()
    {
        if (await _owner.Dialogs.ConfirmAsync($"Delete {Name}?", "The store and all its items will be deleted.", "Delete"))
        {
            _owner.RemoveStore(this);
        }
    }

    // Item actions. The item view models call these, because the store owns the list they're in.

    internal void ToggleItem(ItemViewModel item)
    {
        if (Store.SetTicked(item.Item, !item.IsTicked) is { } change)
        {
            item.Refresh();
            Items.Move(change.From, change.To);
            _owner.Save();
        }
    }

    internal void DeleteItem(ItemViewModel item)
    {
        if (Store.RemoveItem(item.Item))
        {
            Items.Remove(item);
            _owner.Save();
        }
    }

    internal async Task ShowItemMenu(ItemViewModel item)
    {
        switch (await _owner.Dialogs.ChooseAsync(item.Name, [EditChoice, DeleteChoice]))
        {
            case EditChoice:
                await EditItemAsync(item);
                break;
            case DeleteChoice:
                DeleteItem(item);
                break;
        }
    }

    private async Task EditItemAsync(ItemViewModel item)
    {
        var name = await _owner.Dialogs.PromptAsync("Edit item", "Item name", "Save", item.Name);
        if (item.Item.Rename(name))
        {
            item.Refresh();
            _owner.Save();
        }
    }
}
```

Notes:

- The menu choices are constants, used both to build the menu and in `switch` to see which one came back.
- `CanMoveStore` hides **Move up** on the first card and **Move down** on the last; **Clear ticked items** only
  appears when something is ticked.
- `StopAddingItem` (the **Done** button) adds whatever's still in the box before closing it, so nothing typed is
  lost.

Create `src/PocketTools/Features/Shopping/ItemViewModel.cs`:

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketTools.Core.Shopping;

namespace PocketTools.Features.Shopping;

/// <summary>One item row. Its actions are passed to the store, which owns the list the row is in.</summary>
public partial class ItemViewModel(ShoppingItem item, StoreViewModel store) : ObservableObject
{
    public ShoppingItem Item { get; } = item;

    public string Name => Item.Name;

    public bool IsTicked => Item.IsTicked;

    /// <summary>Tells the page to read <see cref="Name"/> and <see cref="IsTicked"/> again after the model changed.</summary>
    internal void Refresh()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(IsTicked));
    }

    [RelayCommand]
    private void Toggle() => store.ToggleItem(this);

    [RelayCommand]
    private void Delete() => store.DeleteItem(this);

    [RelayCommand]
    private Task ShowMenu() => store.ShowItemMenu(this);
}
```

This uses a *primary constructor* (`(ShoppingItem item, StoreViewModel store)` after the class name): the
parameters are available throughout the class, so `store.ToggleItem(this)` needs no field.

---

## 9. The page

### Two styles

Card titles in the mock-up are bigger than `SectionHeader`, and **+ Add new item** is plain text, not green. Named
styles live in [`AppStyles.xaml`](../../src/PocketTools/Resources/Styles/AppStyles.xaml). `BasedOn` copies another
style and changes a few setters; `AppThemeBinding` picks a value for light or dark theme; `StaticResource` looks up
a colour from `Colors.xaml`.

In `src/PocketTools/Resources/Styles/AppStyles.xaml`, add `CardTitle` just above the `Caption` style:

```xml
    <Style x:Key="CardTitle" TargetType="Label" BasedOn="{StaticResource SectionHeader}">
        <Setter Property="FontSize" Value="20" />
    </Style>
```

and `CardAction` just above the `IconButton` style:

```xml
    <!-- A plain-text action inside a card, e.g. "+ Add new item" -->
    <Style x:Key="CardAction" TargetType="Button" BasedOn="{StaticResource TextButton}">
        <Setter Property="TextColor" Value="{AppThemeBinding Light={StaticResource Black}, Dark={StaticResource White}}" />
        <Setter Property="FontFamily" Value="OpenSansRegular" />
        <Setter Property="FontSize" Value="16" />
        <Setter Property="Padding" Value="0,6" />
    </Style>
```

### The XAML, piece by piece

Read these notes, then create the file below.

- **Root `tools:ToolPage`** instead of `ContentPage`, so the page gets the ☆ button and Recents. `xmlns:tools`,
  `xmlns:local` and `xmlns:toolkit` are like `using` statements for XAML.
- **`x:DataType`** turns on *compiled bindings*: the compiler checks every `{Binding ...}` against that type. A typo
  gives build warning **MAUIG2045** ("Property ... not found"), and at runtime that binding silently shows
  nothing, so treat that warning as an error. Each `DataTemplate` declares its own `x:DataType`, because inside it
  the binding context is one store or one item.
- **`SafeAreaEdges` and the `ScrollView`** are copied from the other tool pages: the page makes room for the
  keyboard and the scroll view for Android's navigation bar.
- **`BindableLayout.ItemsSource`** repeats its `ItemTemplate` once per item in a collection, inside an ordinary
  layout. It's used rather than `CollectionView` because the lists are short, nested (items inside stores), and
  inside a `ScrollView`; a `CollectionView` scrolls by itself and doesn't belong inside another scroll view.
- **`SwipeView`** with `RightItems`: swiping left reveals the items on the right, here a red **Delete**. The row
  `Grid` has the card's background colour so the Delete button is hidden until you swipe.
- **`toolkit:TouchBehavior`** (from CommunityToolkit.Maui) gives the row both a tap (`Command` → toggle) and a long
  press (`LongPressCommand` → Edit/Delete menu). MAUI 10 has no long-press gesture of its own. Its bindings use the
  row's binding context, the `ItemViewModel`.
- **The `CheckBox`** is `InputTransparent="True"` with a `OneWay` binding: it only *shows* the state, and taps go
  through to the row. One way in to "toggle" (the command) avoids a two-way binding fighting the model, which also
  moves the item.
- **`DataTrigger`s** change a property while a condition holds: when `IsTicked` is true the label turns grey
  (`Gray400`) and the checkbox green (`PrimaryDark` in dark theme), matching the mock-up.
- **The "new item" box**: the `Entry` and **Done** button show while `IsAddingItem` is true; **+ Add new item** shows
  while it's false, using the toolkit's `InvertedBoolConverter` (declared in `ToolPage.Resources`). A converter
  transforms a bound value on its way to the view. `ReturnCommand` runs `AddItemCommand` when you press Enter.
- **`Completed` and `PropertyChanged` events** go to the code-behind (next file), because focus and the keyboard
  are view concerns, not data.
- **The + Add new store card** is a `Border` with a `TapGestureRecognizer`, because a `Button` can't left-align its
  text like the mock-up.

Create `src/PocketTools/Features/Shopping/ShoppingListPage.xaml`:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<tools:ToolPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                xmlns:toolkit="http://schemas.microsoft.com/dotnet/2022/maui/toolkit"
                xmlns:tools="clr-namespace:PocketTools.Tools"
                xmlns:local="clr-namespace:PocketTools.Features.Shopping"
                x:Class="PocketTools.Features.Shopping.ShoppingListPage"
                x:DataType="local:ShoppingListViewModel"
                SafeAreaEdges="None, None, None, SoftInput">

    <tools:ToolPage.Resources>
        <toolkit:InvertedBoolConverter x:Key="InvertedBoolConverter" />
    </tools:ToolPage.Resources>

    <ScrollView SafeAreaEdges="None, None, None, Container">
        <VerticalStackLayout Padding="16" Spacing="16">

            <!-- One card per store -->
            <VerticalStackLayout Spacing="16" BindableLayout.ItemsSource="{Binding Stores}">
                <BindableLayout.ItemTemplate>
                    <DataTemplate x:DataType="local:StoreViewModel">
                        <Border Style="{StaticResource Card}">
                            <VerticalStackLayout>

                                <!-- Store name and menu -->
                                <Grid ColumnDefinitions="*,Auto">
                                    <Label Text="{Binding Name}"
                                           Style="{StaticResource CardTitle}"
                                           VerticalOptions="Center" />
                                    <Button Grid.Column="1"
                                            Text="⋮"
                                            Style="{StaticResource IconButton}"
                                            FontSize="22"
                                            SemanticProperties.Description="Store options"
                                            Command="{Binding ShowMenuCommand}" />
                                </Grid>

                                <!-- Items -->
                                <VerticalStackLayout BindableLayout.ItemsSource="{Binding Items}">
                                    <BindableLayout.ItemTemplate>
                                        <DataTemplate x:DataType="local:ItemViewModel">
                                            <SwipeView>
                                                <!-- Swiping left reveals the right-hand items -->
                                                <SwipeView.RightItems>
                                                    <SwipeItems>
                                                        <SwipeItem Text="Delete"
                                                                   BackgroundColor="{AppThemeBinding Light={StaticResource ErrorLight}, Dark={StaticResource ErrorDark}}"
                                                                   Command="{Binding DeleteCommand}" />
                                                    </SwipeItems>
                                                </SwipeView.RightItems>

                                                <!-- Same colour as the card, so the Delete button is hidden until swiped -->
                                                <Grid ColumnDefinitions="Auto,*"
                                                      BackgroundColor="{AppThemeBinding Light={StaticResource SurfaceLight}, Dark={StaticResource SurfaceDark}}">
                                                    <Grid.Behaviors>
                                                        <toolkit:TouchBehavior Command="{Binding ToggleCommand}"
                                                                               LongPressCommand="{Binding ShowMenuCommand}" />
                                                    </Grid.Behaviors>

                                                    <!-- InputTransparent: taps go to the row, which toggles the item -->
                                                    <CheckBox IsChecked="{Binding IsTicked, Mode=OneWay}"
                                                              InputTransparent="True"
                                                              VerticalOptions="Center">
                                                        <CheckBox.Triggers>
                                                            <DataTrigger TargetType="CheckBox" Binding="{Binding IsTicked}" Value="True">
                                                                <Setter Property="Color" Value="{AppThemeBinding Light={StaticResource Primary}, Dark={StaticResource PrimaryDark}}" />
                                                            </DataTrigger>
                                                        </CheckBox.Triggers>
                                                    </CheckBox>

                                                    <Label Grid.Column="1"
                                                           Text="{Binding Name}"
                                                           FontSize="16"
                                                           VerticalOptions="Center">
                                                        <Label.Triggers>
                                                            <DataTrigger TargetType="Label" Binding="{Binding IsTicked}" Value="True">
                                                                <Setter Property="TextColor" Value="{StaticResource Gray400}" />
                                                            </DataTrigger>
                                                        </Label.Triggers>
                                                    </Label>
                                                </Grid>
                                            </SwipeView>
                                        </DataTemplate>
                                    </BindableLayout.ItemTemplate>
                                </VerticalStackLayout>

                                <!-- New item box: Enter adds the item and keeps the box open for the next one -->
                                <Grid ColumnDefinitions="*,Auto">
                                    <Entry Text="{Binding NewItemText}"
                                           Placeholder="Item name"
                                           Keyboard="Text"
                                           IsVisible="{Binding IsAddingItem}"
                                           ReturnCommand="{Binding AddItemCommand}"
                                           Completed="OnNewItemCompleted"
                                           PropertyChanged="OnNewItemPropertyChanged" />
                                    <Button Grid.Column="1"
                                            Text="Done"
                                            Style="{StaticResource TextButton}"
                                            IsVisible="{Binding IsAddingItem}"
                                            Command="{Binding StopAddingItemCommand}" />
                                </Grid>

                                <Button Text="+ Add new item"
                                        Style="{StaticResource CardAction}"
                                        HorizontalOptions="Start"
                                        IsVisible="{Binding IsAddingItem, Converter={StaticResource InvertedBoolConverter}}"
                                        Command="{Binding StartAddingItemCommand}" />
                            </VerticalStackLayout>
                        </Border>
                    </DataTemplate>
                </BindableLayout.ItemTemplate>
            </VerticalStackLayout>

            <!-- Add new store -->
            <Border Style="{StaticResource Card}" Padding="16,28">
                <Border.GestureRecognizers>
                    <TapGestureRecognizer Command="{Binding AddStoreCommand}" />
                </Border.GestureRecognizers>
                <Label Text="+ Add new store" FontFamily="OpenSansSemibold" FontSize="20" />
            </Border>

        </VerticalStackLayout>
    </ScrollView>
</tools:ToolPage>
```

### The code-behind

The constructor follows the pattern every tool page uses: take the view model and `ToolPageServices` from DI, pass
the tool id to `ToolPage`, and set `BindingContext` (the object bindings read from) to the view model.

The two handlers deal with focus:

- When an `Entry` becomes visible, focus it so the cursor is ready. `Dispatcher.Dispatch` runs that a moment later,
  once the box is actually on screen.
- After Enter, focus it again and ask for the keyboard (`ShowSoftInputAsync`, a MAUI extension method), so you can
  type the next item straight away.

Create `src/PocketTools/Features/Shopping/ShoppingListPage.xaml.cs`:

```csharp
using System.ComponentModel;
using PocketTools.Tools;

namespace PocketTools.Features.Shopping;

public partial class ShoppingListPage : ToolPage
{
    public ShoppingListPage(ShoppingListViewModel viewModel, ToolPageServices services)
        : base(ShoppingListTool.ToolId, services)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Focus and the keyboard belong to the view, not the view model, so they're handled here.

    /// <summary>When a "new item" box appears, put the cursor in it so you can type straight away.</summary>
    private void OnNewItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VisualElement.IsVisible) && sender is Entry { IsVisible: true } entry)
        {
            // Wait until the box is actually on screen.
            entry.Dispatcher.Dispatch(() => entry.Focus());
        }
    }

    /// <summary>After Enter, keep the box focused with the keyboard up, ready for the next item.</summary>
    private async void OnNewItemCompleted(object? sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            entry.Focus();
            await entry.ShowSoftInputAsync(CancellationToken.None);
        }
    }
}
```

> **📱 Check on the phone:** after pressing Enter, the box should keep the cursor and the keyboard should stay up.
> If the keyboard flickers or closes, try `ReturnType="Next"` on the `Entry`, or remove the `Completed` handler to
> see what Android does on its own.

---

## 10. Registering everything

### The CommunityToolkit.Maui package

In `src/PocketTools/PocketTools.csproj`, add the first line to the `PackageReference` group:

```xml
		<PackageReference Include="CommunityToolkit.Maui" Version="16.0.0" />
		<PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.2" />
```

Version 16.0.0 is the latest that targets .NET 10 (version 17 needs .NET 11). Dependabot will offer updates; check
a new major version still targets `net10.0` before accepting it.

### MauiProgram.cs

In `src/PocketTools/MauiProgram.cs`:

1. Add two `using`s at the top (keep them in alphabetical order):

   ```csharp
   using CommunityToolkit.Maui;
   ```

   ```csharp
   using PocketTools.Features.Shopping;
   ```

2. Turn the toolkit on, straight after `.UseMauiApp<App>()`. Without it the build fails with error `MCT001`:

   ```csharp
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
   ```

3. Register the dialog service with the other app services. `AddSingleton<IDialogService, ShellDialogService>`
   means "whoever asks for an `IDialogService` gets the one shared `ShellDialogService`":

   ```csharp
        services.AddSingleton<ThemeService>();
        services.AddSingleton<IDialogService, ShellDialogService>();
   ```

4. Register the tool, under the other tools:

   ```csharp
        services.AddTool<UnitConverterTool, UnitConverterPage, UnitConverterViewModel>();
        services.AddTool<ShoppingListTool, ShoppingListPage, ShoppingListViewModel>();
   ```

That's the whole of the wiring: the tool now appears on the home screen and in search.

---

## 11. Docs

In `README.md`, add a row to the **Tools** table:

```markdown
| **Shopping list** | A card per shop with items to tick off. Ticked items grey out and move to the bottom. Swipe or long-press an item to delete or edit it; each card's ⋮ menu renames, reorders, clears ticked items or deletes the shop. Kept between visits. |
```

In `docs/TODO.md`, tick off (or delete) the **Shopping list tool** item.

---

## 12. Build, run and check

```powershell
dotnet test src/PocketTools.slnx
```

```powershell
dotnet build src/PocketTools/PocketTools.csproj -t:Run -f net10.0-android
```

(The second command needs the phone connected; see the README's
[Running on the phone](../../README.md#running-on-the-phone). If a release build is installed, read the note there
about uninstalling it first, which deletes its data.)

### Checklist

- [ ] The home screen shows **Shopping list** with the basket icon; searching "groceries" finds it.
- [ ] First open: only **+ Add new store**.
- [ ] Add *Lidl* and *Aldi*. Cancel, and a blank name, add nothing.
- [ ] In Lidl, tap **+ Add new item**: the box appears with the cursor in it. Type *Potatoes*, Enter, *Chips*,
      Enter, *Carrots*, Enter. **📱** Does the keyboard stay up between items?
- [ ] **Done** closes the box (and adds anything still typed).
- [ ] Tap *Potatoes*: grey text, green tick, moves to the bottom. Tap *Chips*: it goes below Potatoes.
      Untick *Chips*: it goes back above the ticked items. Tapping on the checkbox itself does the same.
- [ ] Add an item while some are ticked: it appears above the ticked ones.
- [ ] **📱** Swipe an item left → **Delete** removes it. Scrolling the page up and down still works.
- [ ] **📱** Long-press an item → **Edit** renames it (blank is ignored), **Delete** removes it.
- [ ] ⋮ on Lidl: no **Move up** (it's first); **Move down** swaps the cards. **Clear ticked items** only appears when
      something is ticked, and removes just those. **Rename** works. **Delete** asks first; Cancel keeps it.
- [ ] Close the app fully (swipe it away from Recents), reopen: everything is as you left it.
- [ ] Settings → theme Light, then Dark: both look right (ticked grey, ticked checkbox green).
- [ ] The ☆ in the top bar favourites the tool, and it shows in **Recent** on the home screen.

### If something goes wrong

| Symptom | Likely cause |
|---|---|
| Build **warning** `MAUIG2045`: Binding: Property "X" not found | A `{Binding X}` name doesn't match the `x:DataType` class, e.g. a typo or a command name without `Command` (`StopAddingItem` instead of `StopAddingItemCommand`) |
| Build error `MCT001`: `.UseMauiCommunityToolkit()` must be chained to `.UseMauiApp<T>()` | Step 10.2 missing |
| `'ShoppingList' is a namespace but is used like a type` | The feature folder/namespace is `ShoppingList`; it must be `Shopping` (step 4) |
| Tool missing from the home screen | No `AddTool` line, or the app on the phone is an old build |
| Icon blank | SVG name/extension mismatch: file `tool_shopping.svg`, `Icon => "tool_shopping.png"` |
| Tap or long-press does nothing | Check `TouchBehavior`'s bindings and that `UseMauiCommunityToolkit()` is called |
| List empty after reopening | `Save()` not called after a change, or the setting key changed |

---

## 13. Where to go next

You've now touched every part of a tool. Ideas to practise on, roughly easiest first:

- **Match the mock-up's spacing more closely.** Android's checkbox has a 44-point touch area (set in
  `Styles.xaml`), so rows are taller than in the mock-up. Try a smaller `MinimumHeightRequest` on the row's
  `CheckBox`, or a negative left `Margin` to line the box up with the store name. Check it's still easy to tap.
- **An "undo" snackbar after swipe-delete**, with CommunityToolkit.Maui's `Snackbar`.
- **Untick all** in the ⋮ menu, to reuse a regular shop's list: add `UntickAll()` to `ShoppingStore` with a test
  first, then a menu choice.
- **Drag to reorder items or stores**, with MAUI's `DragGestureRecognizer`/`DropGestureRecognizer`.
- **Unit test the view models** by passing a fake `IDialogService` and a fake `ISettingsService`. (The app project
  targets Android only, so this needs the view models moved to a project that also targets `net10.0`, or a test
  project that targets Android.)

When you add your next tool, the README's [Adding a new tool](../../README.md#adding-a-new-tool) checklist is the
short version of this tutorial.
