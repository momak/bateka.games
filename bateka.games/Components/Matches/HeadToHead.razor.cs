using bateka.games.Services;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Matches;
using Bateka.UI.Components.Common;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Matches;

/// <summary>Reads the record once: show it when the match is over, with the match id as @key.</summary>
public partial class HeadToHead : BusyComponentBase
{
    [Inject] private MatchesApiClient Matches { get; set; } = default!;

    [Parameter, EditorRequired] public string Opponent { get; set; } = string.Empty;

    [Parameter, EditorRequired] public GameKind Game { get; set; }

    private GameRecordDto? _record;

    protected override async Task OnInitializedAsync()
    {
        var records = await LoadAsync(() => Matches.ListRecordsAsync()) ?? [];
        _record = records.FirstOrDefault(r => r.Opponent == Opponent)?.Games.FirstOrDefault(g => g.Game == Game);
    }
}
