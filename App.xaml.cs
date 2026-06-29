using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio14Jazmin;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new PerfilPage());
	}
}