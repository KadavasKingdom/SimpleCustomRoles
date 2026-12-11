using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using SimpleCustomRoles.Roles;

namespace SimpleCustomRoles.SpawnChance;

/// <summary>
/// The main entry point for SimpleCustomRoles SpawnChance.
/// </summary>
internal sealed class Main : Plugin
{
	private static readonly List<CustomEventsHandler> Handlers =
	[
		new SpawnChanceHandler(),
	];

	/// <inheritdoc/>
	public override string Author => "SlejmUr";

	/// <inheritdoc/>
	public override string Name => "SimpleCustomRoles.SpawnChance";

	/// <inheritdoc/>
	public override Version Version => Versioning.Version;

	/// <inheritdoc/>
	public override string Description => "Extension for SimpleCustomRoles adding SpawnChance.";

	/// <inheritdoc/>
	public override Version RequiredApiVersion { get; } = new(LabApiProperties.CompiledVersion);

	/// <inheritdoc/>
	public override void Enable()
	{
		CustomRoles.WriteCustomRole<ChanceSimpleRole>(new());

		foreach (var item in Handlers)
		{
			CustomHandlersManager.RegisterEventsHandler(item);
		}
	}

	/// <inheritdoc/>
	public override void Disable()
	{
		foreach (var item in Handlers)
		{
			CustomHandlersManager.UnregisterEventsHandler(item);
		}
	}
}
