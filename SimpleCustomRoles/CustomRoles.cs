using JankUI.DataTables;
using LabApi.Features.Stores;
using LabApi.Loader;
using PlayerRoles;
using SimpleCustomRoles.Roles;
using SimpleCustomRoles.Store;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace SimpleCustomRoles;

/// <summary>
/// Provides a management for custom roles.
/// </summary>
public static class CustomRoles
{
	/// <summary>
	/// The type mapping.
	/// </summary>
	public static readonly Dictionary<string, Type> TypeMapping = new()
	{
		[string.Empty] = typeof(SimpleRole),
	};

	/// <summary>
	/// Gets the custom roles.
	/// </summary>
	public static List<CustomRoleBase> RolesStore { get; } = [];

	/// <summary>
	/// Gets the custom roles from yaml.
	/// </summary>
	public static List<CustomRoleBase> YamlStore { get; } = [];

	/// <summary>
	/// Gets the roles to spawn in this round.
	/// </summary>
	public static List<CustomRoleBase> RolesToSpawn { get; } = [];

	/// <summary>
	/// Gets the roles spawned in this round.
	/// </summary>
	public static List<CustomRoleBase> RolesSpawned { get; } = [];

	/// <summary>
	/// Tries to get the custom role store.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="store">The store.</param>
	/// <returns><see langword="true"/> if success; otherwise <see langword="false"/>.</returns>
	public static bool TryGetCustomStore(this Player? player, [NotNullWhen(true)] out CustomRoleStore? store)
	{
		if (player == null)
		{
			store = null;
			return false;
		}

		store = CustomDataStore.GetOrAdd<CustomRoleStore>(player);
		return store != null;
	}

	/// <summary>
	/// Tries to get the custom role store.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns><see langword="true"/> if success; otherwise <see langword="false"/>.</returns>
	public static bool HasCustomRole(this Player? player)
	{
		if (player == null)
		{
			return false;
		}

		CustomRoleStore? store = CustomDataStore.Get<CustomRoleStore>(player);
		if (store == null)
		{
			return false;
		}

		return store.HasCustomRole();
	}

	/// <summary>
	/// Tries to get the custom role.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="customRole">The custom role.</param>
	/// <returns><see langword="true"/> if success; otherwise <see langword="false"/>.</returns>
	public static bool TryGetCustomRole(this Player? player, [NotNullWhen(true)] out CustomRoleBase? customRole)
	{
		customRole = null;
		if (player == null)
		{
			return false;
		}

		if (!TryGetCustomStore(player, out CustomRoleStore? store))
		{
			return false;
		}

		return store.TryGetCustomRole(out customRole);
	}

	/// <summary>
	/// Checks whenever the <paramref name="roleName"/> found.
	/// </summary>
	/// <param name="roleName">The name of the role.</param>
	/// <returns><see langword="true"/> if success; otherwise <see langword="false"/>.</returns>
	public static bool HasRoleName(string roleName)
	{
		CustomRoleBase? role = YamlStore.FirstOrDefault(x => x.RoleName == roleName);

		// If role not found in yaml store, check added assembly.
		role ??= RolesStore.FirstOrDefault(x => x.RoleName == roleName);

		return role != null;
	}

	/// <summary>
	/// Register custom roles with the Calling Assembly.
	/// </summary>
	public static void RegisterCustomRoles()
	{
		Assembly assembly = Assembly.GetCallingAssembly();
#if !DEBUG
		if (assembly == typeof(CustomRoleBase).Assembly)
		{
			return;
		}
#endif
		List<Type> types = [.. assembly.GetTypes().Where(item => !item.IsAbstract && typeof(CustomRoleBase).IsAssignableFrom(item))];

		RegisterCustomRoles([..types]);
	}

	/// <summary>
	/// Register only <paramref name="types"/> as custom roles.
	/// </summary>
	/// <param name="types">Parameter array of the <see cref="Type"/> of a <see cref="CustomRoleBase"/>.</param>
	public static void RegisterCustomRoles(params Type[] types)
	{
		if (types == null)
		{
			return;
		}

		foreach (Type type in types)
		{
			RegisterCustomRole(type);
		}
	}

	/// <summary>
	/// Register individual <paramref name="type"/> as a custom role.
	/// </summary>
	/// <param name="type">The <see cref="Type"/> of a <see cref="CustomRoleBase"/>.</param>
	public static void RegisterCustomRole(Type type)
	{
		if (type == null)
		{
			return;
		}

		// Do NOT load this type!
		if (type == typeof(SimpleRole))
		{
			return;
		}

		CL.Debug(type, Main.Instance.Config.Debug);
		CustomRoleBase customRole = (CustomRoleBase)Activator.CreateInstance(type);
		RegisterCustomRole(customRole);
	}

	/// <summary>
	/// Register <paramref name="customRoleBase"/> as a custom role.
	/// </summary>
	/// <param name="customRoleBase">The new <see cref="CustomRoleBase"/>.</param>
	public static void RegisterCustomRole(this CustomRoleBase? customRoleBase)
	{
		if (customRoleBase == null)
		{
			return;
		}

		if (string.IsNullOrEmpty(customRoleBase.ParserClassName))
		{
			CL.Warn($"Custom role parser is null or empty from assembly! Cannot create custom type mapping for type: {customRoleBase.GetType().FullName}");
			return;
		}

		RolesStore.Add(customRoleBase);
		TypeMapping.Add(customRoleBase.ParserClassName, customRoleBase.GetType());
		customRoleBase.OnRegistered();
		CustomRolesEvents.OnRegistered(customRoleBase);
	}

	/// <summary>
	/// Loads all role from config storage.
	/// </summary>
	public static void LoadRoles()
	{
		YamlStore.Clear();

		string rolesPath = Path.Combine(Main.Instance.GetConfigDirectory(Main.Instance.Config.UseGlobal).FullName, "Roles");
		if (!Directory.Exists(rolesPath))
		{
			Directory.CreateDirectory(rolesPath);
			return;
		}

		foreach (string file in Directory.GetFiles(rolesPath, "*.*", SearchOption.AllDirectories))
		{
			if (file.Contains(".disable") || file.Contains(".d") || file.Contains(".txt"))
			{
				continue;
			}

			bool isYaml = file.EndsWith(".yaml", StringComparison.CurrentCultureIgnoreCase) || file.EndsWith(".yml", StringComparison.CurrentCultureIgnoreCase);

			if (!isYaml)
			{
				continue;
			}

			try
			{
				CustomRoleBase info = CustomRoleYamlParser.Deserializer.Deserialize<CustomRoleBase>(File.ReadAllText(file));
				YamlStore.Add(info);
				CustomRolesEvents.OnYamlAdded(info);
			}
			catch (Exception ex)
			{
				CL.Error($"Loading role errored on file {file}, error: {ex}");
			}
		}
	}

	/// <summary>
	/// Set custom role for <paramref name="player"/>.
	/// </summary>
	/// <param name="player">The player to set to.</param>
	/// <param name="roleName">The name of the custom role.</param>
	public static void SetCustomRole([NotNull] this Player player, string roleName)
	{
		if (string.IsNullOrEmpty(roleName))
		{
			return;
		}

		CustomRoleBase? role = YamlStore.FirstOrDefault(x => x.RoleName == roleName);

		// If role not found in yaml store, check added assembly.
		role ??= RolesStore.FirstOrDefault(x => x.RoleName == roleName);

		if (role == null)
		{
			return;
		}

		SetCustomRole(player, role);
	}

	/// <summary>
	/// Set custom role for <paramref name="player"/>.
	/// </summary>
	/// <param name="player">The player to set to.</param>
	/// <param name="customRoleBase">The custom role.</param>
	public static void SetCustomRole([NotNull] this Player player, [NotNull] CustomRoleBase customRoleBase)
	{
		UnsetCustomRole(player);
		CustomRoleStore customRoleStore = CustomDataStore.GetOrAdd<CustomRoleStore>(player);
		customRoleStore.SetCustomRole(customRoleBase);
		customRoleBase.OnSet(player);
		CustomRolesEvents.OnSetRole(customRoleBase, player);
	}

	/// <summary>
	/// Unset custom role for <paramref name="player"/>.
	/// </summary>
	/// <param name="player">The player to set to.</param>
	public static void UnsetCustomRole([NotNull] this Player player)
	{
		CustomRoleStore customRoleStore = CustomDataStore.GetOrAdd<CustomRoleStore>(player);
		customRoleStore.TryGetCustomRole(out var role);
		customRoleStore.SetCustomRole(null);
		if (role != null)
		{
			role.OnUnset(player);
			CustomRolesEvents.OnUnSetRole(role, player);
		}
	}

	/// <summary>
	/// Get all players who has custom roles.
	/// </summary>
	/// <returns>The list of players.</returns>
	public static List<Player> GetPlayers()
	{
		var players = CustomDataStoreManagerExtended.GetAll<CustomRoleStore>();
		return [.. players.Where(store => store.Value is CustomRoleStore customRoleStore && customRoleStore != null && customRoleStore.HasCustomRole()).Select(x => x.Key)];
	}

	/// <summary>
	/// Writes custom role into yml.
	/// </summary>
	/// <typeparam name="T">The custom role type.</typeparam>
	/// <param name="role">The role.</param>
	public static void WriteCustomRole<T>(T role)
		where T : CustomRoleBase
	{
		string yaml = CustomRoleYamlParser.Serializer.Serialize(role);
		string path = Path.Combine(Main.Instance.GetConfigDirectory().FullName, "Roles", $"{typeof(T).Name}.yaml");
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		File.WriteAllText(path, yaml);
	}
}
