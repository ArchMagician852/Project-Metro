# Development roadmap

1. Dashboard foundation: WPF, theme resources, tabs, tiles, fullscreen and safe exit.
2. Controller navigation: XInput, focus, dead zones, repeat timing, keyboard fallback. Investigate Guide button handling separately.
3. Game library: Steam manifests, other launcher metadata, manual entries, custom covers, launching and return to dashboard.
4. App library: Start menu shortcuts and installed app discovery; manual entries.
5. Media: local audio/video, playlists, background playback, optional streaming shortcuts. Evaluate LibVLCSharp.
6. Universal Guide: independent overlay, controller activation, music controls, quick launch and game return. Disable Steam overlay manually if desired. Start with borderless games; no injection or anti-cheat bypass. Exclusive fullscreen and Guide button compatibility are not guaranteed.
7. Personalization: profiles, backgrounds, artwork, settings, optional SQLite storage, scaling and optional startup.
8. Release: testing, accessibility, installer, documentation, asset licensing.

Reference: later Xbox 360 Metro dashboard (exact revision to be confirmed). Planned tabs: Search, Home, Social, Games, TV & Movies, Music, Apps, Settings. Online features depend on supported APIs and permissions.
