# Royal Heritage Wedding Invitation (`MARRIAGE_INVITATION`)

A responsive, fully animated **ASP.NET Core 9** digital wedding invitation web application where **100% of text, theme colors, dates, events, gallery photos, map landmarks, music playback, and RSVP options are driven dynamically from [`appsettings.json`](appsettings.json)**.

---

## Features

- **Theatre Velvet Curtains & Rajbari Gate Entrance**: Interactive touch/click pleated velvet curtains parting to reveal golden palace double doors, falling petals burst, and ambient festive melody.
- **Royal Heritage Invitation Card**: Illuminated Rajbari palace skyline with swaying chandeliers, gilded serif typography shimmer, and couple & family blessings loaded from `appsettings.json`.
- **Interactive *Shubhodrishti* Stage**: Illustrated Bengali bride and groom stage where guests tap to part the green *Paan* (betel) leaves and reveal the auspicious gaze.
- **Expandable Parchment Scroll & Live Countdown**: Interactive date scroll with a real-time multi-unit countdown timer and dynamic **RFC 5545 `.ics` Calendar download** (`/api/calendar.ics`).
- **Events Itinerary & Scalloped Arch Gallery Carousels**: Smooth horizontal scroll-snap event cards (`Haldi`, `Sangeet`, `Wedding`, `Reception`) and golden Mughal-arch portrait carousel (`Our Story`).
- **Stylized Venue Route Map & Native Top-Layer RSVP Modal**: Custom SVG route map with one-tap Google Maps navigation, clipboard copy, accessible `<dialog>` RSVP submission (`POST /api/rsvp`), and live guest blessing wall (`/api/wishes`).
- **100% `appsettings.json` Controlled**: Live reloaded via `IOptionsSnapshot<WeddingInvitationSettings>` — update names, dates, language strings, palette colors, music URL, or event list without recompiling.

---

## Tech Stack

- **Backend**: ASP.NET Core 9 Razor Pages + Minimal APIs (`/health`, `/api/settings`, `/api/calendar.ics`, `/api/rsvp`, `/api/wishes`)
- **Frontend**: Responsive Modern CSS (Grid, Flexbox, Scroll-Driven Animations with `IntersectionObserver` fallback, native `<dialog>`, `@starting-style`), zero external JS UI dependencies
- **Deployment**: Multi-stage `.NET 9` [`Dockerfile`](Dockerfile) + [`render.yaml`](render.yaml) configured for **Render Web Service** (`deploy` branch)

---

## Project Structure

```text
Wedding_Invitation/
├── Models/
│   └── WeddingInvitationSettings.cs    # Strongly typed POCO schema for appsettings.json
├── Pages/
│   ├── Shared/_Layout.cshtml           # Dynamic palette CSS vars, fonts, metadata
│   ├── Index.cshtml & Index.cshtml.cs  # Animated single-page invitation view
│   └── Error.cshtml & Error.cshtml.cs
├── Services/
│   ├── IcsCalendarService.cs           # Dynamic .ics generator from appsettings.json
│   └── RsvpStoreService.cs             # Thread-safe local JSON RSVP & blessings store
├── wwwroot/
│   ├── css/invitation.css              # Velvet curtains, animations, carousels, top-layer dialog
│   ├── js/invitation.js                # Web Audio synth, countdown, scroll reveals, RSVP API
│   └── images/                         # Story portrait photography / artwork
├── Tests/                              # Integration tests verifying appsettings binding & APIs
├── appsettings.json                    # Single source of truth for all site content & theming
├── Dockerfile                          # Production container binding $PORT for Render
└── render.yaml                         # Render blueprint tracking the `deploy` branch
```

---

## Controlling Everything via `appsettings.json`

Every visible text string, font, hex color token, image, event card, map landmark, and countdown target lives under `"WeddingInvitation"` in [`appsettings.json`](appsettings.json):

| Section Key | What It Controls |
| :--- | :--- |
| `Site` & `Theme` | Page `<title>`, `lang`, Google Fonts URL, crimson/gold palette, petal count & toggle |
| `Controls` & `Music` | Top bar button text, section dot labels, custom MP3 `AudioUrl`, or built-in Web Audio chime tempo |
| `CurtainEntrance` | Velvet curtain symbol, tap prompt, welcome plaque text, skip label |
| `Hero` | Invocation, groom & bride names, parent details, invitation prose, badge |
| `Shubhodrishti` | Section copy, groom/bride tags, *Paan*-leaf toggle prompt & revealed blessing |
| `WeddingDateScroll` | Scroll day/month/weekday, Bengali calendar date, `WeddingIsoDateTime`, `.ics` calendar details |
| `EventsSection` | Dynamic array of ceremony cards (`Title`, `DateText`, `TimeText`, `VenueText`, `ThemeVariant`, dress swatch colors) |
| `OurStorySection` | Arched portrait image paths (`ImageUrl`), captions, and tags |
| `ReceptionCard` & `VenueMap` | Reception card info, illustrated route landmark labels, venue address & `GoogleMapsUrl` |
| `Rsvp` & `Footer` | Modal field labels/placeholders, attending choices, success text, blessings toggle, footer signature |

---

## Running Locally

```bash
dotnet restore
dotnet run
```

Open `http://localhost:5280` in your browser.

### Running Tests

```bash
dotnet test Tests/WeddingInvitation.Tests.csproj
```

---

## Deploying to Render

This repository uses two synced branches:
- **`test`** — staging / pre-release verification branch
- **`deploy`** — production deployment branch (configured in [`render.yaml`](render.yaml))

1. In Render Dashboard, create a **New Web Service** connected to `SoumyaSadhukhan/MARRIAGE_INVITATION`.
2. Select branch **`deploy`** and runtime **Docker** (or use Render Blueprint via `render.yaml`).
3. Health Check Path: **`/health`**.
4. Push updates to `test`, verify locally/CI, then merge/sync into **`deploy`** to trigger automatic Render publishing.
