namespace MoreTabRoute;

public static class Log
{
	public static string Text { get; private set; } = "";

	public static void Add(string line)
	{
		Console.WriteLine($"[repro] {line}");
		Text += line + "\n";
	}
}

public abstract class LoggedPage : ContentPage
{
	private readonly Label _log = new() { FontSize = 12 };

	protected View LogView => _log;

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Log.Add($"Appearing: {Title}");
		_log.Text = Log.Text;
	}

	protected Button Step(string text, Func<Task> action)
	{
		var button = new Button { Text = text };
		button.Clicked += async (_, _) =>
		{
			Log.Add($"--- {text}");
			try
			{
				await action();
			}
			catch (Exception ex)
			{
				Log.Add($"{ex.GetType().Name}: {ex.Message}");
				_log.Text = Log.Text;
			}
		};
		return button;
	}
}

public class TabPage : LoggedPage
{
	public TabPage(int number)
	{
		Title = $"Tab {number}";
		Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 20,
				Spacing = 10,
				Children =
				{
					new Label { Text = $"Root page of tab {number}", FontSize = 20 },
					Step("1. One route into Tab 2 (visible)", () => Shell.Current.GoToAsync("//tab2/detail/sub")),
					Step("2. One route into Tab 6 (under More)", () => Shell.Current.GoToAsync("//tab6/detail/sub")),
					Step("3. Tab 6, then detail/sub as one route", async () =>
					{
						await Shell.Current.GoToAsync("//tab6");
						await Shell.Current.GoToAsync("detail/sub");
					}),
					Step("4. Tab 6, then one page at a time", async () =>
					{
						await Shell.Current.GoToAsync("//tab6");
						await Shell.Current.GoToAsync("detail");
						await Shell.Current.GoToAsync("sub");
					}),
					Step("5. Tab 6, then detail/sub/third as one route", async () =>
					{
						await Shell.Current.GoToAsync("//tab6");
						await Shell.Current.GoToAsync("detail/sub/third");
					}),
					Step("6. One route into Tab 6, three pages", () => Shell.Current.GoToAsync("//tab6/detail/sub/third")),
					LogView,
				},
			},
		};
	}
}

public class DetailPage : LoggedPage
{
	public DetailPage()
	{
		Title = "Detail";
		Content = new VerticalStackLayout
		{
			Padding = 20,
			Children = { new Label { Text = "Detail page (under Sub)", FontSize = 20 }, LogView },
		};
	}
}

public class SubPage : LoggedPage
{
	public SubPage()
	{
		Title = "Sub";
		Content = new VerticalStackLayout
		{
			Padding = 20,
			Children = { new Label { Text = "Sub page", FontSize = 20 }, LogView },
		};
	}
}

public class ThirdPage : LoggedPage
{
	public ThirdPage()
	{
		Title = "Third";
		Content = new VerticalStackLayout
		{
			Padding = 20,
			Children = { new Label { Text = "Third page (top of the stack)", FontSize = 20 }, LogView },
		};
	}
}
