using Robust.Shared.Player;
using Robust.Shared.Prototypes;
using Content.Shared.Preferences;
using Content.Shared._Starlight.Abstract.Conditions;
using Content.Shared.Administration.Managers;
using Robust.Shared.Utility;

namespace Content.Shared._Gearstation.Abstract.Conditions;

/// <summary>
/// Requires the player to have one of the admin titles provided.
/// </summary>
public sealed partial class AdminTitleRequirement : BaseRequirement
{
    [Dependency] private ISharedAdminManager _adminManager = default!;

    private const string AnyTitles = "Any";

    [DataField(required: true)]
    public List<string> Titles = new();

    public override bool Check(IEntityManager entManager, ICommonSession? player, IPrototypeManager protoManager,
        HumanoidCharacterProfile? profile, IReadOnlyDictionary<string, TimeSpan>? playTimes, out FormattedMessage reason)
    {
        reason = FormattedMessage.FromUnformatted(Loc.GetString("requirements-title", ("titles",String.Join(", ",Titles))));
        if (_adminManager is null) // i hate you starlight
        {
            IoCManager.InjectDependencies(this);
            if (_adminManager is null) return false;
        }

        if (player is null) { return false; }
        var data = _adminManager.GetAdminData(player);

        var title = data?.Title ?? null;

        return title is not null && (Titles.Contains(title) || Titles.Contains(AnyTitles));
    }
}
