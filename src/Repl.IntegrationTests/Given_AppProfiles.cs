using Repl.Spectre;

namespace Repl.IntegrationTests;

[TestClass]
public sealed class Given_AppProfiles
{
	[TestMethod]
	[Description("UseCliProfile() is for one-shot command lines: launched without arguments, the app prints its help instead of opening the interactive loop.")]
	public void When_TheCliProfileRunsWithoutArguments_Then_TheInteractiveLoopDoesNotOpen()
	{
		var pinged = false;
		var sut = ReplApp.Create().UseCliProfile();
		sut.Map("ping", () => { pinged = true; });

		var output = ConsoleCaptureHelper.CaptureWithInput("ping\nexit\n", () => sut.Run(["--no-logo"]));

		output.ExitCode.Should().Be(0, output.Text);
		output.Text.Should().Contain("ping", "the help lists the commands");
		pinged.Should().BeFalse("no interactive loop read the typed command");
	}

	[TestMethod]
	[Description("--interactive still opens the loop under UseCliProfile(): the profile sets the default, and the explicit flag wins.")]
	public void When_TheCliProfileRunsWithTheInteractiveFlag_Then_TheLoopOpens()
	{
		var pinged = false;
		var sut = ReplApp.Create().UseCliProfile();
		sut.Map("ping", () => { pinged = true; });

		var output = ConsoleCaptureHelper.CaptureWithInput("ping\nexit\n", () => sut.Run(["--interactive", "--no-logo"]));

		output.ExitCode.Should().Be(0, output.Text);
		pinged.Should().BeTrue(output.Text);
	}

	[TestMethod]
	[Description("Under UseCliProfile(), naming a context prints that context's help instead of opening the loop in it.")]
	public void When_TheCliProfileRunsAContextName_Then_TheInteractiveLoopDoesNotOpen()
	{
		var pinged = false;
		var sut = ReplApp.Create().UseCliProfile();
		sut.Context("contact", (IReplMap contact) => contact.Map("ping", () => { pinged = true; }));

		var output = ConsoleCaptureHelper.CaptureWithInput("ping\nexit\n", () => sut.Run(["contact", "--no-logo"]));

		output.ExitCode.Should().Be(0, output.Text);
		output.Text.Should().Contain("ping", "the context's help lists its commands");
		pinged.Should().BeFalse("no interactive loop read the typed command");
	}

	[TestMethod]
	[Description("A hosted session runs the app without a command, so under UseCliProfile() it prints the help and ends instead of opening a loop; UseEmbeddedConsoleProfile() applied after it does not change that.")]
	public async Task When_AHostedSessionRunsUnderTheCliProfile_Then_ItPrintsHelpAndEnds()
	{
		var pinged = false;
		var sut = ReplApp.Create().UseCliProfile().UseEmbeddedConsoleProfile();
		sut.Map("ping", () => { pinged = true; });
		var output = new StringWriter();
		await using var host = new StreamedReplHost(output, new StaticWindowSizeProvider());
		host.EnqueueInput($"ping{Environment.NewLine}");
		host.Complete();

		var exitCode = await host.RunSessionAsync(sut, new ReplRunOptions()).ConfigureAwait(false);

		exitCode.Should().Be(0, output.ToString());
		output.ToString().Should().Contain("ping", "the help lists the commands");
		pinged.Should().BeFalse("no interactive loop read the typed command");
	}

	[TestMethod]
	[Description("Setting InteractivePolicy.Auto after UseCliProfile() restores the loop, as the docs advise for an app that hosts sessions.")]
	public void When_AutoIsSetAfterTheCliProfile_Then_TheLoopOpens()
	{
		var pinged = false;
		var sut = ReplApp.Create().UseCliProfile();
		sut.Options(options => options.Interactive.InteractivePolicy = InteractivePolicy.Auto);
		sut.Map("ping", () => { pinged = true; });

		var output = ConsoleCaptureHelper.CaptureWithInput("ping\nexit\n", () => sut.Run(["--no-logo"]));

		output.ExitCode.Should().Be(0, output.Text);
		pinged.Should().BeTrue(output.Text);
	}

	[TestMethod]
	[Description("The last profile that names an interaction mode decides it.")]
	[DataRow(true, InteractivePolicy.Prevent)]
	[DataRow(false, InteractivePolicy.Auto)]
	public void When_ProfilesAreChained_Then_TheLastInteractionModeWins(bool cliProfileLast, InteractivePolicy expected)
	{
		var sut = cliProfileLast
			? ReplApp.Create().UseDefaultInteractive().UseCliProfile()
			: ReplApp.Create().UseCliProfile().UseDefaultInteractive();

		ReadOptions(sut).Interactive.InteractivePolicy.Should().Be(expected);
	}

	[TestMethod]
	[Description("A profile assigns only what defines it, so it does not undo settings made before it: here, Spectre's default output format and the app's own banner and prompt choices.")]
	public void When_AProfileFollowsOtherSettings_Then_ItKeepsThem()
	{
		var sut = ReplApp.Create().UseSpectreConsole();
		sut.Options(options =>
		{
			options.Output.BannerEnabled = false;
			options.Interactive.Prompt = "$";
		});

		sut.UseDefaultInteractive().UseCliProfile();

		var options = ReadOptions(sut);
		options.Output.DefaultFormat.Should().Be("spectre");
		options.Output.BannerEnabled.Should().BeFalse();
		options.Interactive.Prompt.Should().Be("$");
	}

	[TestMethod]
	[Description("UseEmbeddedConsoleProfile() names no interaction mode, so an application's own policy survives it.")]
	public void When_TheEmbeddedProfileFollowsAPolicy_Then_ThePolicyIsKept()
	{
		var sut = ReplApp.Create();
		sut.Options(options => options.Interactive.InteractivePolicy = InteractivePolicy.Prevent);

		sut.UseEmbeddedConsoleProfile();

		var options = ReadOptions(sut);
		options.Interactive.InteractivePolicy.Should().Be(InteractivePolicy.Prevent);
		options.AmbientCommands.ExitCommandEnabled.Should().BeFalse();
	}

	private static ReplOptions ReadOptions(ReplApp app)
	{
		ReplOptions? read = null;
		app.Options(options => read = options);
		return read!;
	}
}
