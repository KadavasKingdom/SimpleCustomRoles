using LabApi.Events.Arguments.Scp049Events;
using LabApi.Events.CustomHandlers;
using SimpleCustomRoles.Interfaces;

namespace SimpleCustomRoles.EventHandlers;

/// <summary>
/// Represent a scp-049 event handler.
/// </summary>
internal sealed class Scp049Handler : CustomEventsHandler
{
	/// <inheritdoc/>
	public override void OnScp049UsingSense(Scp049UsingSenseEventArgs ev)
	{
		if (!CustomRoles.TryGetCustomRole(ev.Player, out var customRoleBase))
		{
			return;
		}

		/*
		if (customRoleBase is not IScp049Role scp049role)
		{
			return;
		}

		ev.IsAllowed = scp049role.CanUseSense;
		*/
	}

	/// <inheritdoc/>
	public override void OnScp049UsingDoctorsCall(Scp049UsingDoctorsCallEventArgs ev)
	{
		if (!CustomRoles.TryGetCustomRole(ev.Player, out var customRoleBase))
		{
			return;
		}

		/*
		if (customRoleBase is not IScp049Role scp049role)
		{
			return;
		}

		ev.IsAllowed = scp049role.CanUseDoctorsCall;
		*/
	}

	/// <inheritdoc/>
	public override void OnScp049StartingResurrection(Scp049StartingResurrectionEventArgs ev)
	{
		if (!ev.CanResurrect)
		{
			return;
		}

		if (!CustomRoles.TryGetCustomRole(ev.Player, out var customRoleBase))
		{
			return;
		}

		/*
		if (customRoleBase is not IScp049Role scp049role)
		{
			return;
		}

		ev.CanResurrect = scp049role.CanResurrect;
		*/
	}
}
