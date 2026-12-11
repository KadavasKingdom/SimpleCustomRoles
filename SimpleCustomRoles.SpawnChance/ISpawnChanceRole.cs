namespace SimpleCustomRoles.SpawnChance;

/// <summary>
/// An interface for making the roles spawnable on round start with the given chance.
/// </summary>
public interface ISpawnChanceRole
{
	/// <summary>
	/// Gets or sets the spawn chance.
	/// </summary>
	public ushort SpawnChance { get; set; }
}
