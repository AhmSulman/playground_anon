using Microsoft.Extensions.DependencyInjection;
using playground_anon.Data;

namespace playground_anon;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		InitializeDatabase();
	}

	private void InitializeDatabase()
	{
		using (var db = new AppDbContext())
		{
			db.Database.EnsureCreated();
		}
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}