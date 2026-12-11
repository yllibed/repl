namespace Repl;

/// <summary>
/// Provides default profile extension methods for common hosting scenarios.
/// </summary>
/// <remarks>
/// A profile assigns only the settings that define it, so it keeps the other settings configured before it. Two
/// profiles name an interaction mode, <see cref="UseDefaultInteractive"/> and <see cref="UseCliProfile"/>;
/// the last one applied decides it.
/// </remarks>
public static class ReplAppProfileExtensions
{
	/// <summary>
	/// Opens the interactive loop when the app is launched without a command
	/// (<see cref="InteractivePolicy.Auto"/>). This profile also takes process signal ownership
	/// for standalone runs — see <see cref="ProcessSignalHandlingMode.Automatic"/> for exactly what that
	/// means, including why an interactive session's own Ctrl+C behavior is unchanged. Set
	/// <see cref="ReplRunOptions.ProcessSignalHandling"/> to <see cref="ProcessSignalHandlingMode.None"/>
	/// to keep that ownership with the caller for one run.
	/// </summary>
	/// <param name="app">Target app.</param>
	/// <returns>The same app instance.</returns>
	public static ReplApp UseDefaultInteractive(this ReplApp app)
	{
		ArgumentNullException.ThrowIfNull(app);

		app.Options(options => options.Interactive.InteractivePolicy = InteractivePolicy.Auto);
		app.SetDefaultProcessSignalHandling(ProcessSignalHandlingMode.Automatic);

		return app;
	}

	/// <summary>
	/// Suits a one-shot command line: launched without a command, or with only a context, the app prints help
	/// instead of opening the interactive loop (<see cref="InteractivePolicy.Prevent"/>); <c>--interactive</c>
	/// still opens it. Hosted sessions run without a command too, so do not apply this profile to an app that
	/// hosts sessions; <see cref="UseEmbeddedConsoleProfile"/> applied after it does not undo it. This profile
	/// takes process signal ownership for standalone runs — see
	/// <see cref="ProcessSignalHandlingMode.Automatic"/> for exactly what that means. Set
	/// <see cref="ReplRunOptions.ProcessSignalHandling"/> to <see cref="ProcessSignalHandlingMode.None"/> to
	/// keep that ownership with the caller for one run.
	/// </summary>
	/// <param name="app">Target app.</param>
	/// <returns>The same app instance.</returns>
	public static ReplApp UseCliProfile(this ReplApp app)
	{
		ArgumentNullException.ThrowIfNull(app);

		app.Options(options => options.Interactive.InteractivePolicy = InteractivePolicy.Prevent);
		app.SetDefaultProcessSignalHandling(ProcessSignalHandlingMode.Automatic);

		return app;
	}

	/// <summary>
	/// Suits an app embedded in another host: disables the <c>exit</c> ambient command and leaves process signal
	/// ownership with the caller. It names no interaction mode, so the app's own policy applies.
	/// </summary>
	/// <param name="app">Target app.</param>
	/// <returns>The same app instance.</returns>
	public static ReplApp UseEmbeddedConsoleProfile(this ReplApp app)
	{
		ArgumentNullException.ThrowIfNull(app);

		app.Options(options => options.AmbientCommands.ExitCommandEnabled = false);
		app.SetDefaultProcessSignalHandling(ProcessSignalHandlingMode.None);

		return app;
	}
}
