using SimpleCustomRoles.SpawnChance;

namespace SimpleCustomRoles.Roles;

/// <summary>
/// Represent a simple custom role with <see cref="ISpawnChanceRole"/>.
/// </summary>
public class ChanceSimpleRole : SimpleRole, ISpawnChanceRole
{
	/// <inheritdoc/>
	public ushort SpawnChance { get; set; }
}
