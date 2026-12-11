using LabApi.Events;
using SimpleCustomRoles.Arguments;
using SimpleCustomRoles.Roles;

namespace SimpleCustomRoles;

#pragma warning disable CA2211 // Non-constant fields should not be visible
#pragma warning disable SA1401 // Fields should be private

/// <summary>
/// Handles all events related to custom roles.
/// </summary>
public static class CustomRolesEvents
{
	/// <summary>
	/// Gets called when a custom role is registered.
	/// </summary>
	public static LabEvent<CustomRoleEventArgs> Registered = new();

	/// <summary>
	/// Gets called when a custom role is unregistered.
	/// </summary>
	public static LabEvent<CustomRoleEventArgs> Unregistered = new();

	/// <summary>
	/// Gets called when a custom role is added to yaml store.
	/// </summary>
	public static LabEvent<CustomRoleEventArgs> YamlAdded = new();

	/// <summary>
	/// Gets called when a custom role is set to player.
	/// </summary>
	public static LabEvent<CustomRolePlayerEventArgs> SetRole = new();

	/// <summary>
	/// Gets called when a custom role is unregistered.
	/// </summary>
	public static LabEvent<CustomRolePlayerEventArgs> UnSetRole = new();

	/// <inheritdoc cref="Registered"/>
	internal static void OnRegistered(CustomRoleBase customRole)
		=> Registered.Invoke(new(customRole));

	/// <inheritdoc cref="Unregistered"/>
	internal static void OnUnregistered(CustomRoleBase customRole)
		=> Unregistered.Invoke(new(customRole));

	/// <inheritdoc cref="YamlAdded"/>
	internal static void OnYamlAdded(CustomRoleBase customRole)
		=> YamlAdded.Invoke(new(customRole));

	/// <inheritdoc cref="SetRole"/>
	internal static void OnSetRole(CustomRoleBase customRole, Player player)
		=> SetRole.Invoke(new(player, customRole));

	/// <inheritdoc cref="UnSetRole"/>
	internal static void OnUnSetRole(CustomRoleBase customRole, Player player)
		=> UnSetRole.Invoke(new(player, customRole));
}
