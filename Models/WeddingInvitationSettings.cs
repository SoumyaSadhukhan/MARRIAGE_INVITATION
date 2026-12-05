namespace WeddingInvitation.Models;

/// <summary>
/// Root configuration object bound from the "WeddingInvitation" section of appsettings.json.
/// Every visible text string, event, image, map pin, music track, and palette token flows from here.
/// </summary>
public sealed class WeddingInvitationSettings
{
    public SiteMetaSettings Site { get; set; } = new();
    public ThemeSettings Theme { get; set; } = new();
    public ControlsSettings Controls { get; set; } = new();
    public MusicSettings Music { get; set; } = new();
    public CurtainEntranceSettings CurtainEntrance { get; set; } = new();
    public HeroInvitationSettings Hero { get; set; } = new();
    public ShubhodrishtiSettings Shubhodrishti { get; set; } = new();
    public WeddingDateScrollSettings WeddingDateScroll { get; set; } = new();
    public EventsSectionSettings EventsSection { get; set; } = new();
    public OurStorySectionSettings OurStorySection { get; set; } = new();
    public ReceptionSectionSettings ReceptionCard { get; set; } = new();
    public VenueMapSettings VenueMap { get; set; } = new();
    public RsvpSettings Rsvp { get; set; } = new();
    public FooterSettings Footer { get; set; } = new();
}

public sealed class SiteMetaSettings
{
    public string HtmlLang { get; set; } = "bn";
    public string PageTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string FaviconEmoji { get; set; } = "💍";
    public string OpenGraphTitle { get; set; } = string.Empty;
    public string OpenGraphDescription { get; set; } = string.Empty;
}

public sealed class ThemeSettings
{
    public string CrimsonDeep { get; set; } = "#4A0412";
    public string CrimsonMid { get; set; } = "#780B20";
    public string CrimsonBright { get; set; } = "#9E132F";
    public string GoldPrimary { get; set; } = "#E8C36A";
    public string GoldLight { get; set; } = "#F9E7B2";
    public string GoldSoft { get; set; } = "#C5983C";
    public string IvoryParchment { get; set; } = "#FFF8EB";
    public string WarmInk { get; set; } = "#3B131C";
    public string DisplayFontUrl { get; set; } = string.Empty;
    public string DisplayFontFamily { get; set; } = "'Noto Serif Bengali', 'Cormorant Garamond', Georgia, serif";
    public string BodyFontFamily { get; set; } = "'Hind Siliguri', 'Plus Jakarta Sans', system-ui, sans-serif";
    public bool EnablePetalsByDefault { get; set; } = true;
    public int PetalCount { get; set; } = 26;
}

public sealed class ControlsSettings
{
    public string SkipToContentLabel { get; set; } = string.Empty;
    public string MusicPlayLabel { get; set; } = string.Empty;
    public string MusicPauseLabel { get; set; } = string.Empty;
    public string MotionPauseLabel { get; set; } = string.Empty;
    public string MotionResumeLabel { get; set; } = string.Empty;
    public string RsvpQuickButtonLabel { get; set; } = string.Empty;
    public List<string> NavSectionLabels { get; set; } = [];
}

public sealed class MusicSettings
{
    public bool Enabled { get; set; } = true;
    public bool AutoStartOnCurtainOpen { get; set; } = true;
    public string AudioUrl { get; set; } = string.Empty;
    public double Volume { get; set; } = 0.38;
    public bool PlaySynthesizedShehnaiFallback { get; set; } = true;
    public int MelodyTempoBpm { get; set; } = 82;
}

public sealed class CurtainEntranceSettings
{
    public bool Enabled { get; set; } = true;
    public string HeaderTitle { get; set; } = string.Empty;
    public string CenterSymbol { get; set; } = "ॐ";
    public string PromptText { get; set; } = string.Empty;
    public string SubPromptText { get; set; } = string.Empty;
    public string GateWelcomeText { get; set; } = string.Empty;
    public string SkipButtonText { get; set; } = string.Empty;
}

public sealed class HeroInvitationSettings
{
    public string TopRibbonText { get; set; } = string.Empty;
    public string InvocationText { get; set; } = string.Empty;
    public string SubtitleAboveNames { get; set; } = string.Empty;
    public string GroomName { get; set; } = string.Empty;
    public string GroomParents { get; set; } = string.Empty;
    public string ConnectorSymbol { get; set; } = "ও";
    public string BrideName { get; set; } = string.Empty;
    public string BrideParents { get; set; } = string.Empty;
    public string BlessingLine { get; set; } = string.Empty;
    public string EventBadgeText { get; set; } = string.Empty;
    public string ScrollCueText { get; set; } = string.Empty;
}

public sealed class ShubhodrishtiSettings
{
    public string Kicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string RevealPrompt { get; set; } = string.Empty;
    public string HidePrompt { get; set; } = string.Empty;
    public string RevealedMessage { get; set; } = string.Empty;
    public string GroomTag { get; set; } = string.Empty;
    public string BrideTag { get; set; } = string.Empty;
}

public sealed class WeddingDateScrollSettings
{
    public string Kicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string TapPrompt { get; set; } = string.Empty;
    public string OpenedPrompt { get; set; } = string.Empty;
    public string WeekdayText { get; set; } = string.Empty;
    public string DayNumberText { get; set; } = string.Empty;
    public string MonthYearText { get; set; } = string.Empty;
    public string BengaliDateText { get; set; } = string.Empty;
    public string LagnaTimeText { get; set; } = string.Empty;
    public string WeddingIsoDateTime { get; set; } = string.Empty;
    public string TimeZoneId { get; set; } = "Asia/Kolkata";
    public string CountdownEndedText { get; set; } = string.Empty;
    public CountdownLabelsSettings CountdownLabels { get; set; } = new();
    public string AddToCalendarLabel { get; set; } = string.Empty;
    public string CalendarSummary { get; set; } = string.Empty;
    public string CalendarDescription { get; set; } = string.Empty;
    public string CalendarLocation { get; set; } = string.Empty;
    public int CalendarDurationHours { get; set; } = 6;
}

public sealed class CountdownLabelsSettings
{
    public string Days { get; set; } = string.Empty;
    public string Hours { get; set; } = string.Empty;
    public string Minutes { get; set; } = string.Empty;
    public string Seconds { get; set; } = string.Empty;
}

public sealed class EventsSectionSettings
{
    public string Kicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string PrevAriaLabel { get; set; } = string.Empty;
    public string NextAriaLabel { get; set; } = string.Empty;
    public string DressCodePrefix { get; set; } = string.Empty;
    public List<EventCardItem> Items { get; set; } = [];
}

public sealed class EventCardItem
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public string TimeText { get; set; } = string.Empty;
    public string VenueText { get; set; } = string.Empty;
    public string DressCodeText { get; set; } = string.Empty;
    public string ThemeVariant { get; set; } = "haldi";
    public string IconGlyph { get; set; } = "✿";
    public List<string> DressDotColors { get; set; } = [];
}

public sealed class OurStorySectionSettings
{
    public string Kicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string PrevAriaLabel { get; set; } = string.Empty;
    public string NextAriaLabel { get; set; } = string.Empty;
    public List<StorySlideItem> Slides { get; set; } = [];
}

public sealed class StorySlideItem
{
    public string ImageUrl { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string TagText { get; set; } = string.Empty;
}

public sealed class ReceptionSectionSettings
{
    public string HeaderKicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string InvitationLine { get; set; } = string.Empty;
    public string DayDateText { get; set; } = string.Empty;
    public string TimeText { get; set; } = string.Empty;
    public string VenueText { get; set; } = string.Empty;
    public string NoteText { get; set; } = string.Empty;
    public string RsvpCtaLabel { get; set; } = string.Empty;
    public string BlessingsFooter { get; set; } = string.Empty;
}

public sealed class VenueMapSettings
{
    public string Kicker { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string VenueName { get; set; } = string.Empty;
    public string VenueAddress { get; set; } = string.Empty;
    public string StartLandmarkLabel { get; set; } = string.Empty;
    public string MidLandmarkLabel { get; set; } = string.Empty;
    public string SideLandmarkLabel { get; set; } = string.Empty;
    public string DestinationPinLabel { get; set; } = string.Empty;
    public string DirectionsButtonLabel { get; set; } = string.Empty;
    public string GoogleMapsUrl { get; set; } = string.Empty;
    public string CopyAddressButtonLabel { get; set; } = string.Empty;
    public string AddressCopiedMessage { get; set; } = string.Empty;
    public string DetailsButtonLabel { get; set; } = string.Empty;
}

public sealed class RsvpSettings
{
    public bool Enabled { get; set; } = true;
    public bool ShowRecentWishes { get; set; } = true;
    public string SectionButtonLabel { get; set; } = string.Empty;
    public string DialogTitle { get; set; } = string.Empty;
    public string DialogSubtitle { get; set; } = string.Empty;
    public string CloseLabel { get; set; } = string.Empty;
    public string NameLabel { get; set; } = string.Empty;
    public string NamePlaceholder { get; set; } = string.Empty;
    public string ContactLabel { get; set; } = string.Empty;
    public string ContactPlaceholder { get; set; } = string.Empty;
    public string AttendanceLabel { get; set; } = string.Empty;
    public string AttendYesLabel { get; set; } = string.Empty;
    public string AttendNoLabel { get; set; } = string.Empty;
    public string GuestCountLabel { get; set; } = string.Empty;
    public string EventsAttendingLabel { get; set; } = string.Empty;
    public List<string> EventChoices { get; set; } = [];
    public string BlessingLabel { get; set; } = string.Empty;
    public string BlessingPlaceholder { get; set; } = string.Empty;
    public string SubmitLabel { get; set; } = string.Empty;
    public string SubmittingLabel { get; set; } = string.Empty;
    public string SuccessTitle { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;
    public string ValidationErrorText { get; set; } = string.Empty;
    public string RecentWishesHeading { get; set; } = string.Empty;
}

public sealed class FooterSettings
{
    public string CoupleMonogram { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string FamilySignature { get; set; } = string.Empty;
    public string CopyrightNote { get; set; } = string.Empty;
}

public sealed class RsvpSubmissionRequest
{
    public string GuestName { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public bool Attending { get; set; } = true;
    public int GuestCount { get; set; } = 1;
    public List<string> SelectedEvents { get; set; } = [];
    public string BlessingMessage { get; set; } = string.Empty;
}

public sealed class RsvpRecord
{
    public string Id { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public bool Attending { get; set; }
    public int GuestCount { get; set; }
    public List<string> SelectedEvents { get; set; } = [];
    public string BlessingMessage { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAtUtc { get; set; }
}

public sealed record PublicWishDto(
    string Id,
    string GuestName,
    bool Attending,
    int GuestCount,
    IReadOnlyList<string> SelectedEvents,
    string BlessingMessage,
    DateTimeOffset SubmittedAtUtc);
