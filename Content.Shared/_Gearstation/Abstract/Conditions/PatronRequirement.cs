using Robust.Shared.Player;
using Content.Shared.Preferences;
using Robust.Shared.Prototypes;
using Content.Shared._Starlight.Abstract.Conditions;
using Robust.Shared.Utility;

namespace Content.Shared._Gearstation.Abstract.Conditions;

/// <summary>
/// Requires the player to have a Patreon tier.
/// </summary>
public sealed partial class PatronRequirement : BaseRequirement
{
    public override bool Check(IEntityManager entManager, ICommonSession? player, IPrototypeManager protoManager,
        HumanoidCharacterProfile? profile, IReadOnlyDictionary<string, TimeSpan>? playTimes, out FormattedMessage reason)
    {
        reason = FormattedMessage.FromUnformatted(Loc.GetString("requirements-patron"));
        return player != null && player.Channel.UserData.PatronTier is not null;
    }
}
