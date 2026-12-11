using LabApi.Events.CustomHandlers;
using MEC;
using SimpleCustomRoles.Interfaces;
using SimpleCustomRoles.Roles;

namespace SimpleCustomRoles.SpawnChance;

/// <summary>
/// Represent a spawn chance event handler.
/// </summary>
internal sealed class SpawnChanceHandler : CustomEventsHandler
{
	/// <inheritdoc/>
	public override void OnServerWaitingForPlayers()
	{
		CustomRoles.RolesSpawned.Clear();
		CustomRoles.RolesToSpawn.Clear();
	}

	/// <inheritdoc/>
	public override void OnServerRoundStarted()
	{
		// Round lock for certain roles.
		if (!Round.IsLocked)
		{
			Round.IsLocked = true;
			Timing.CallDelayed(5, () =>
			{
				Round.IsLocked = false;
			});
		}

		foreach (CustomRoleBase roleBase in CustomRoles.RolesStore)
		{
			if (roleBase is not ISpawnableRole spawnableRole)
			{
				continue;
			}

			if (roleBase is not ISpawnChanceRole spawnChanceRole)
			{
				continue;
			}

			for (int i = 0; i < spawnableRole.SpawnCount; i++)
			{
				if (roleBase is ISpawnConstrainsRole spawnConstrainsRole)
				{
					int players = Server.PlayerCount;
					if (spawnConstrainsRole.MaxPlayerCount != uint.MinValue || spawnConstrainsRole.MaxPlayerCount != uint.MinValue)
					{
						CL.Debug("Spawn constrains not implemented yet!");
						continue;
					}
				}

				bool isSpawning = false;
				int chance = spawnChanceRole.SpawnChance;
				int random = URandom.Range(1, 10_000);
				if (random <= chance)
				{
					isSpawning = true;
				}

				CL.Debug($"Rolled chance: {random}/{chance} for role: {roleBase.RoleName}. Role is " + (isSpawning ? string.Empty : "NOT ") + "spawning.");

				if (isSpawning)
				{
					CustomRoles.RolesToSpawn.Add(roleBase);
				}
			}

			CustomRoles.RolesToSpawn.ShuffleListSecure();

			foreach (CustomRoleBase rolesToSpawn in CustomRoles.RolesToSpawn)
			{
				Player? player = null;

				if (rolesToSpawn.ReplaceRole == PlayerRoles.RoleTypeId.None && rolesToSpawn.ReplaceTeam != PlayerRoles.Team.Dead)
				{
					player = Player.ReadyList.Where(x => x.Team == rolesToSpawn.ReplaceTeam && !CustomRoles.HasCustomRole(x)).GetRandom();
				}
				else
				{
					player = Player.ReadyList.Where(x => x.Role == rolesToSpawn.ReplaceRole && !CustomRoles.HasCustomRole(x)).GetRandom();
				}

				if (player == null)
				{
					continue;
				}

				CustomRoles.SetCustomRole(player, rolesToSpawn);
				CustomRoles.RolesSpawned.Add(rolesToSpawn);
			}

			CustomRoles.RolesToSpawn.Clear();
		}
	}
}
