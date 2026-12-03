# Shell: a route with several pages into a tab under "More" (iOS)

Repro for a .NET MAUI Shell problem on iOS, MAUI 11.0.10.

A `TabBar` has seven tabs, so on an iPhone tabs 5 to 7 are under "More".
`GoToAsync("//tab6/detail/sub")` shows the root page of Tab 6 with no title, and Back goes to the "More" list.
The same route into a visible tab (`//tab2/detail/sub`) works.

## Run

Run `MoreTabRoute` on an iPhone simulator and tap a button on Tab 1. Each page writes its `OnAppearing` to the console and to a label.

| # | Button | Result on iOS |
|---|---|---|
| 1 | One route into Tab 2 (visible) | Works |
| 2 | One route into Tab 6 (under More) | Fails |
| 3 | Tab 6, then `detail/sub` as one route | Pages show; `OnAppearing` is missing for the tab root on Back |
| 4 | Tab 6, then one page at a time | Works |
| 5 | Tab 6, then `detail/sub/third` as one route | Pages show; `OnAppearing` is missing for `DetailPage` and the tab root on Back |
| 6 | One route into Tab 6, three pages | Fails |

The code is in `MoreTabRoute/AppShell.xaml.cs` and `MoreTabRoute/Pages.cs`. The rest is the `dotnet new maui` template.
