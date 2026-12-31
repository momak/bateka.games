using bateka.games.Services;
using bateka.games.Shared.Contracts.Matches;
using Bateka.UI.Components.Common;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Matches;

public partial class OnlineRecords : BusyComponentBase
{
    [Inject] private MatchesApiClient Matches { get; set; } = default!;

    /// <summary>Null while loading.</summary>
    private List<OpponentRecordDto>? _records;

    protected override async Task OnInitializedAsync() =>
        _records = await LoadAsync(() => Matches.ListRecordsAsync()) ?? [];
}
