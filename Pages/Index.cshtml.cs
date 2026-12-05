using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using WeddingInvitation.Models;
using WeddingInvitation.Services;

namespace WeddingInvitation.Pages;

/// <summary>
/// Serves the primary wedding invitation experience completely driven by appsettings.json.
/// </summary>
public sealed class IndexModel : PageModel
{
    private readonly IOptionsSnapshot<WeddingInvitationSettings> _settingsSnapshot;
    private readonly RsvpStoreService _rsvpStore;

    public IndexModel(
        IOptionsSnapshot<WeddingInvitationSettings> settingsSnapshot,
        RsvpStoreService rsvpStore)
    {
        _settingsSnapshot = settingsSnapshot;
        _rsvpStore = rsvpStore;
    }

    public WeddingInvitationSettings Invitation => _settingsSnapshot.Value;

    public IReadOnlyList<PublicWishDto> RecentWishes { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        if (Invitation.Rsvp.ShowRecentWishes)
        {
            RecentWishes = await _rsvpStore.GetPublicWishesAsync(8, cancellationToken);
        }
    }
}
