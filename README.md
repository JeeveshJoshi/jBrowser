# JBrowser — A Lightweight HTTP Browser

A minimalist desktop web browser built in **C# / .NET Framework 4.7.2 (WinForms)**. JBrowser fetches web pages over HTTP(S), displays the raw HTML source, and provides the core features you'd expect from a browser — navigation history, favourites, a configurable home page, and a private-browsing mode — all backed by a local **SQLite** database.

---

## Features

| Feature | Description |
| --- | --- |
| **URL navigation** | Enter a URL and fetch its content. The scheme (`http://`) is auto-prepended if omitted. |
| **HTTP status reporting** | The window title shows the response code, status message, and page `<title>`. |
| **Back / Forward** | Stack-based history traversal, just like a real browser. |
| **Browsing history** | Every visit (URL, response code, byte size) is persisted to SQLite and can be viewed, cleared, or exported to a `.txt` file. |
| **Favourites** | Add, view, modify, and delete named bookmarks, persisted across sessions. |
| **Home page** | Set any page as your home page; it loads on startup and via the Home button. Defaults to `https://www.hw.ac.uk/`. |
| **Private browsing** | A toggle that suppresses history logging for the session. |
| **Keyboard shortcuts** | `Enter` in the URL bar to navigate, `F5` to refresh. |

> **Note:** JBrowser is an *HTTP client / source viewer*, not a rendering engine. It displays the raw HTML returned by the server rather than a rendered page — the focus of the project is HTTP handling and clean application architecture.

---

## Architecture

The codebase follows a clean, single-responsibility design. Each concern lives in its own namespace and manager class, and the UI layer orchestrates them:

```
JBrowser/
├── Program.cs                    # Application entry point
├── UI/
│   ├── BrowserForm.cs            # Form logic, event handlers, wiring
│   └── BrowserForm.Designer.cs   # WinForms layout
├── HttpHandling/
│   └── HttpHandler.cs            # Async HTTP fetches, URL formatting
├── History/
│   └── HistoryManager.cs         # Back/forward stacks + history persistence
├── Favorites/
│   └── FavoritesManager.cs       # Favourites CRUD
├── Home/
│   └── HomePageManager.cs        # Home page preference (file-backed)
└── Data/
    └── SQLiteHelper.cs           # DB bootstrap + connection/query helpers
```

**Design highlights**
- **Separation of concerns** — networking, persistence, and each feature domain are isolated behind their own managers, so `BrowserForm` stays thin and readable.
- **Persistence** — history and favourites live in a SQLite database (`browser_data.db`), created automatically on first run. The home page is stored in a small `homePage.txt` preference file.
- **Async I/O** — network calls use `async`/`await` with `HttpClient`, keeping the UI responsive.

---

## Getting Started

### Option A — Install the packaged build
1. Open the `Appliction Setup/` folder.
2. Run `setup.exe` (a ClickOnce installer) and follow the prompts.

### Option B — Build from source
**Prerequisites:** Windows, Visual Studio 2019+ with the *.NET desktop development* workload (.NET Framework 4.7.2).

```powershell
# Open the solution
Project Source Code\JBrowser\JBrowser.sln
```

1. Open the solution in Visual Studio.
2. Restore NuGet packages (EntityFramework, System.Data.SQLite).
3. Set the build configuration to `Debug` or `Release` and press **F5** to run.

---

## Usage

1. Type a URL into the address bar and press **Enter** or click **Go**.
2. Use **Back** / **Forward** to move through your session history.
3. Click **Add to Favourites**, give the bookmark a name, and revisit it later from **View Favourites** (double-click to open).
4. Click **Set Home Page** to pin the current URL as your startup page.
5. Tick **Private Browsing** to stop the session from being recorded in history.
6. Use **Download History** to export your browsing history to a text file.

---

## Tech Stack

- **Language:** C# 7.x
- **Framework:** .NET Framework 4.7.2, Windows Forms
- **Database:** SQLite (via `System.Data.SQLite`)
- **Dependencies:** EntityFramework 6.4.4, System.Data.SQLite 1.0.119
- **Packaging:** ClickOnce

---

## Project Layout

```
JBrowser/
├── Project Source Code/     # Visual Studio solution and source
├── Appliction Setup/        # ClickOnce installer (setup.exe)
├── Report.pdf               # Design report and walkthrough
└── README.md
```

The design rationale, feature walkthrough, and reflections are documented in the accompanying **project report** (`Report.pdf`).

---

## License

Released for educational purposes. No formal license is attached; contact the author before reuse.
