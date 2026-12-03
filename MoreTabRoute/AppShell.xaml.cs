namespace MoreTabRoute;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("detail", typeof(DetailPage));
		Routing.RegisterRoute("sub", typeof(SubPage));
		Routing.RegisterRoute("third", typeof(ThirdPage));

		// Seven tabs: on an iPhone, tabs 5 to 7 sit under "More"
		var tabBar = new TabBar();
		for (var i = 1; i <= 7; i++)
		{
			var number = i;
			var tab = new Tab { Title = $"Tab {number}", Route = $"tab{number}" };
			tab.Items.Add(new ShellContent
			{
				Route = $"tab{number}page",
				ContentTemplate = new DataTemplate(() => new TabPage(number)),
			});
			tabBar.Items.Add(tab);
		}

		Items.Add(tabBar);
	}
}
