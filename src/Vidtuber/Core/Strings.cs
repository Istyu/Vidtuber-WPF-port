namespace Vidtuber.Core;

/// <summary>
/// Translation table: key -> { English, Deutsch, Magyar }.
/// To add a text, add one line with all three languages.
/// </summary>
public static class Strings
{
    public static readonly Dictionary<string, string[]> Table = new(StringComparer.Ordinal);

    private static void A(string key, string en, string de, string hu) => Table[key] = new[] { en, de, hu };

    static Strings()
    {
        // ---------------------------------------------------------------- common
        A("app.error_title", "Vidtuber - Error", "Vidtuber - Fehler", "Vidtuber - Hiba");
        A("btn.ok", "OK", "OK", "OK");
        A("btn.cancel", "Cancel", "Abbrechen", "Mégse");
        A("btn.browse", "Browse...", "Durchsuchen...", "Tallózás...");
        A("btn.change", "Change", "Ändern", "Módosítás");
        A("btn.reset", "Reset", "Zurücksetzen", "Visszaállítás");
        A("btn.start", "Start", "Starten", "Indítás");
        A("btn.auto", "Automatic", "Automatisch", "Automatikus");
        A("status.ready", "Ready", "Bereit", "Kész");

        A("err.settings_load", "The settings could not be loaded:\n\n{0}",
            "Die Einstellungen konnten nicht geladen werden:\n\n{0}",
            "A beállítások nem tölthetők be:\n\n{0}");
        A("err.settings_save", "The settings could not be saved:\n\n{0}",
            "Die Einstellungen konnten nicht gespeichert werden:\n\n{0}",
            "A beállítások nem menthetők:\n\n{0}");
        A("err.unexpected", "An unexpected error occurred:\n\n{0}",
            "Ein unerwarteter Fehler ist aufgetreten:\n\n{0}",
            "Váratlan hiba történt:\n\n{0}");

        // ---------------------------------------------------------------- menu
        A("menu.file", "_File", "_Datei", "_Fájl");
        A("menu.open_downloads", "Open downloads folder", "Download-Ordner öffnen", "Letöltések mappa megnyitása");
        A("menu.change_outdir", "Change download folder...", "Download-Ordner ändern...", "Letöltési mappa módosítása...");
        A("menu.exit", "Exit", "Beenden", "Kilépés");
        A("menu.edit", "_Edit", "_Bearbeiten", "_Szerkesztés");
        A("menu.paste", "Paste URLs", "URLs einfügen", "URL-ek beillesztése");
        A("menu.delete", "Remove selected URL", "Ausgewählte URL entfernen", "Kijelölt URL törlése");
        A("menu.clear", "Clear list", "Liste leeren", "Lista ürítése");
        A("menu.tools", "_Tools", "_Werkzeuge", "_Eszközök");
        A("menu.ytdlp_version", "yt-dlp version", "yt-dlp-Version", "yt-dlp verzió");
        A("menu.ytdlp_update", "Update yt-dlp", "yt-dlp aktualisieren", "yt-dlp frissítése");
        A("menu.logs", "View log files", "Protokolldateien anzeigen", "Naplófájlok megtekintése");
        A("menu.settings", "Settings...", "Einstellungen...", "Beállítások...");
        A("menu.help", "_Help", "_Hilfe", "_Súgó");
        A("menu.project", "Original project (GitHub)", "Originalprojekt (GitHub)", "Eredeti projekt (GitHub)");
        A("menu.ytdlp_docs", "yt-dlp documentation", "yt-dlp-Dokumentation", "yt-dlp dokumentáció");
        A("menu.about", "About", "Über", "Névjegy");

        // ---------------------------------------------------------------- toolbar
        A("tb.back", "◀ Back", "◀ Zurück", "◀ Vissza");
        A("tb.back_tip", "Back to the previous panel", "Zurück zum vorherigen Bereich", "Vissza az előző panelre");
        A("tb.next", "Next ▶", "Weiter ▶", "Tovább ▶");
        A("tb.next_tip", "Go to the download settings", "Weiter zu den Download-Einstellungen",
            "Tovább a letöltési beállításokhoz");
        A("tb.download", "⬇ Download", "⬇ Herunterladen", "⬇ Letöltés");
        A("tb.download_tip", "Start download", "Download starten", "Letöltés indítása");
        A("tb.stop", "■ Stop", "■ Stopp", "■ Leállítás");
        A("tb.stop_tip", "Stop the process", "Vorgang anhalten", "Folyamat leállítása");
        A("tb.settings", "⚙ Settings", "⚙ Einstellungen", "⚙ Beállítások");

        // ---------------------------------------------------------------- main window
        A("status.stopping", "Please wait... stopping in progress", "Bitte warten... Vorgang wird abgebrochen",
            "Kérlek várj... leállítás folyamatban");
        A("status.downloading", "Downloading...", "Download läuft...", "Letöltés folyamatban...");
        A("status.settings_saved", "Settings saved.", "Einstellungen gespeichert.", "A beállítások mentve.");
        A("status.ytdlp_updating", "Updating yt-dlp...", "yt-dlp wird aktualisiert...", "yt-dlp frissítése...");
        A("dlg.choose_outdir", "Choose the destination folder for downloads", "Zielordner für Downloads wählen",
            "Válaszd ki a letöltések célmappáját");
        A("err.ytdlp_missing",
            "The «yt-dlp» executable was not found. Please check the settings (Tools > Settings > Executables).",
            "Die ausführbare Datei «yt-dlp» wurde nicht gefunden. Bitte prüfe die Einstellungen (Werkzeuge > Einstellungen > Ausführbare Dateien).",
            "A «yt-dlp» futtatható fájl nem található. Ellenőrizd a beállításokat (Eszközök > Beállítások > Futtatható fájlok).");
        A("msg.ytdlp_version", "yt-dlp version: {0}\n\n{1}", "yt-dlp-Version: {0}\n\n{1}", "yt-dlp verzió: {0}\n\n{1}");
        A("msg.ytdlp_update_confirm",
            "Updating yt-dlp (yt-dlp -U) only works with the standalone yt-dlp.exe.\n\nContinue?",
            "Die Aktualisierung (yt-dlp -U) funktioniert nur mit der eigenständigen yt-dlp.exe.\n\nFortfahren?",
            "A yt-dlp frissítése (yt-dlp -U) csak az önálló yt-dlp.exe esetén működik.\n\nFolytatod?");
        A("title.ytdlp_update", "yt-dlp update", "yt-dlp-Aktualisierung", "yt-dlp frissítés");
        A("about.text",
            "Vidtuber (C# / WPF port) {0}\n\nGraphical user interface for yt-dlp.\n\n" +
            "Original Python program: Vidtuber, © Gianluca Pernigotto\nhttps://github.com/jeanslack/Vidtuber\n\n" +
            "License: GNU General Public License v3\n\nSettings: {1}",
            "Vidtuber (C#-/WPF-Portierung) {0}\n\nGrafische Benutzeroberfläche für yt-dlp.\n\n" +
            "Ursprüngliches Python-Programm: Vidtuber, © Gianluca Pernigotto\nhttps://github.com/jeanslack/Vidtuber\n\n" +
            "Lizenz: GNU General Public License v3\n\nEinstellungen: {1}",
            "Vidtuber (C# / WPF port) {0}\n\nGrafikus felület a yt-dlp letöltőhöz.\n\n" +
            "Az eredeti Python program: Vidtuber, © Gianluca Pernigotto\nhttps://github.com/jeanslack/Vidtuber\n\n" +
            "Licenc: GNU General Public License v3\n\nBeállítások: {1}");
        A("status.ffmpeg_broken", "ffmpeg cannot be started, post-processing will not work.",
            "ffmpeg kann nicht gestartet werden, die Nachbearbeitung funktioniert nicht.",
            "Az ffmpeg nem indítható, az utófeldolgozás nem fog működni.");
        A("msg.ffmpeg_broken",
            "ffmpeg: {0}\n\n{1}\n\nDownloading still works without ffmpeg, but merging audio and video, the audio-only mode " +
            "and embedding metadata, thumbnails and subtitles will not.\n\nSolution: download a static ffmpeg build " +
            "(e.g. gyan.dev \"ffmpeg-release-essentials\") or copy the missing DLL files next to ffmpeg.exe.",
            "ffmpeg: {0}\n\n{1}\n\nDer Download funktioniert auch ohne ffmpeg, aber das Zusammenführen von Audio und Video, " +
            "der Nur-Audio-Modus sowie das Einbetten von Metadaten, Vorschaubildern und Untertiteln nicht.\n\n" +
            "Lösung: Lade einen statischen ffmpeg-Build herunter (z. B. gyan.dev \"ffmpeg-release-essentials\") " +
            "oder kopiere die fehlenden DLL-Dateien neben ffmpeg.exe.",
            "ffmpeg: {0}\n\n{1}\n\nA letöltés ffmpeg nélkül is elindul, de a hang és videó összefűzése, a csak hang mód, " +
            "valamint a metaadatok, bélyegképek és feliratok beágyazása nem fog működni.\n\n" +
            "Megoldás: tölts le egy statikus ffmpeg buildet (pl. gyan.dev „ffmpeg-release-essentials”), " +
            "vagy másold a hiányzó DLL fájlokat az ffmpeg.exe mellé.");
        A("status.missing_exe", "Missing executable: {0}", "Fehlende ausführbare Datei: {0}", "Hiányzó futtatható fájl: {0}");
        A("msg.missing_exe",
            "Not found: {0}\n\nCopy yt-dlp.exe, ffmpeg.exe and ffprobe.exe here:\n{1}\n\nor set their paths in Tools > Settings > Executables.\n\n" +
            "Download:\n  https://github.com/yt-dlp/yt-dlp/releases\n  https://ffmpeg.org/download.html",
            "Nicht gefunden: {0}\n\nKopiere yt-dlp.exe, ffmpeg.exe und ffprobe.exe hierher:\n{1}\n\noder gib ihre Pfade unter Werkzeuge > Einstellungen > Ausführbare Dateien an.\n\n" +
            "Download:\n  https://github.com/yt-dlp/yt-dlp/releases\n  https://ffmpeg.org/download.html",
            "Nem található: {0}\n\nMásold a yt-dlp.exe, ffmpeg.exe és ffprobe.exe fájlokat ide:\n{1}\n\nvagy add meg az elérési útjukat: Eszközök > Beállítások > Futtatható fájlok.\n\n" +
            "Letöltés:\n  https://github.com/yt-dlp/yt-dlp/releases\n  https://ffmpeg.org/download.html");
        A("msg.running_exit", "A process is still running. Stop it and exit?",
            "Ein Vorgang läuft noch. Anhalten und beenden?", "Egy folyamat még fut. Leállítod és kilépsz?");
        A("msg.confirm_exit", "Are you sure you want to exit?", "Möchtest du das Programm wirklich beenden?",
            "Biztosan kilépsz?");
        A("msg.restart_lang", "The new language takes effect after restarting the program.\n\nRestart now?",
            "Die neue Sprache wird nach einem Neustart des Programms wirksam.\n\nJetzt neu starten?",
            "Az új nyelv a program újraindítása után lép életbe.\n\nÚjraindítod most?");

        // probe results (ffmpeg check)
        A("probe.not_found", "not found", "nicht gefunden", "nem található");
        A("probe.no_response", "does not respond", "reagiert nicht", "nem válaszol");
        A("probe.dll_missing",
            "cannot be started: missing DLL files (avcodec, avformat, etc.). Probably a \"shared\" build, use an \"essentials/full\" (static) build.",
            "kann nicht gestartet werden: fehlende DLL-Dateien (avcodec, avformat usw.). Vermutlich ein „shared“-Build, verwende einen „essentials/full“-Build (statisch).",
            "nem indítható: hiányzó DLL fájlok (avcodec, avformat stb.). Valószínűleg „shared” build, használj „essentials/full” (statikus) változatot.");
        A("probe.bad_arch", "cannot be started: wrong architecture or corrupt DLL",
            "kann nicht gestartet werden: falsche Architektur oder beschädigte DLL",
            "nem indítható: hibás architektúra vagy sérült DLL");
        A("probe.exit_code", "exited with error code 0x{0:X8}", "mit Fehlercode 0x{0:X8} beendet",
            "hibakóddal kilépett: 0x{0:X8}");

        // ---------------------------------------------------------------- URL panel
        A("url.title", "Drag or paste (Ctrl+V) URLs here", "URLs hierher ziehen oder einfügen (Strg+V)",
            "Húzd ide vagy illeszd be (Ctrl+V) az URL-eket");
        A("url.add", "Add", "Hinzufügen", "Hozzáadás");
        A("url.add_tip", "Enter one or more URLs (separated by spaces), then press Enter",
            "Eine oder mehrere URLs eingeben (durch Leerzeichen getrennt), dann Enter drücken",
            "Írj be egy vagy több URL-t (szóközzel elválasztva), majd nyomj Entert");
        A("url.fetching", "Retrieving data...", "Daten werden abgerufen...", "Adatok lekérése...");
        A("url.fetching_url", "Retrieving data: {0}", "Daten werden abgerufen: {0}", "Adatok lekérése: {0}");
        A("url.save_to", "Save to:", "Speichern in:", "Mentés ide:");
        A("url.change_tip", "Set a new destination folder for downloads", "Neuen Zielordner für Downloads festlegen",
            "Új célmappa a letöltésekhez");
        A("url.outdir_tip", "Destination folder of downloads", "Zielordner der Downloads", "A letöltések célmappája");
        A("ctx.paste", "Paste", "Einfügen", "Beillesztés");
        A("ctx.copy_url", "Copy URL", "URL kopieren", "URL másolása");
        A("ctx.open_url", "Open in browser", "Im Browser öffnen", "Megnyitás böngészőben");
        A("msg.rejected", "The following texts are not valid URLs and were skipped:\n\n{0}",
            "Die folgenden Texte sind keine gültigen URLs und wurden übersprungen:\n\n{0}",
            "A következő szövegek nem érvényes URL-ek, ezért kimaradtak:\n\n{0}");
        A("msg.fetch_errors",
            "Errors occurred while retrieving the requested data.\nSee the log file for details.\n\nOpen the log?",
            "Beim Abrufen der Daten sind Fehler aufgetreten.\nDetails stehen in der Protokolldatei.\n\nProtokoll öffnen?",
            "Hiba történt a kért adatok lekérése közben.\nRészletek a naplófájlban.\n\nMegnyitod a naplót?");

        // ---------------------------------------------------------------- columns
        A("col.url", "URL", "URL", "URL");
        A("col.title", "Title", "Titel", "Cím");
        A("col.duration", "Duration", "Dauer", "Időtartam");
        A("col.domain", "Domain", "Domain", "Domain");
        A("col.type", "Type", "Typ", "Típus");
        A("col.ext", "Extension", "Erweiterung", "Kiterjesztés");
        A("col.resolution", "Resolution", "Auflösung", "Felbontás");
        A("col.vcodec", "Video codec", "Videocodec", "Videó kodek");
        A("col.acodec", "Audio codec", "Audiocodec", "Hang kodek");
        A("col.lang", "Language", "Sprache", "Nyelv");
        A("col.size", "Size", "Größe", "Méret");
        A("col.playlist", "List", "Liste", "Lista");
        A("col.index", "Index / range", "Index / Bereich", "Index / tartomány");

        // ---------------------------------------------------------------- downloader panel
        A("dl.mode", "Download mode:", "Download-Modus:", "Letöltési mód:");
        A("dl.mode0", "Combined videos", "Kombinierte Videos", "Egyesített videók");
        A("dl.mode1", "Videos by resolution", "Videos nach Auflösung", "Videók felbontás szerint");
        A("dl.mode2", "Split audio and video", "Audio und Video getrennt", "Hang és videó külön");
        A("dl.mode3", "Audio only", "Nur Audio", "Csak hang");
        A("dl.mode4", "Format codes", "Formatcodes", "Formátumkódok");
        A("dl.playlist", "Playlist", "Wiedergabeliste", "Lejátszási lista");
        A("dl.playlist_tip", "Playlist editor", "Wiedergabelisten-Editor", "Lejátszási lista szerkesztő");
        A("dl.subtitles", "Subtitles", "Untertitel", "Feliratok");
        A("dl.subtitles_tip", "Subtitle editor", "Untertitel-Editor", "Felirat szerkesztő");
        A("dl.quality_box", "Quality settings", "Qualitätseinstellungen", "Minőségi beállítások");
        A("dl.vformat", "Video format:", "Videoformat:", "Videó formátum:");
        A("dl.aformat", "Audio format:", "Audioformat:", "Hang formátum:");
        A("dl.fc_box", "Format code properties", "Formatcode-Eigenschaften", "Formátumkód tulajdonságok");
        A("dl.merge", "Merge files into one file", "Dateien zu einer Datei zusammenführen", "Fájlok egyesítése egy fájlba");
        A("dl.best", "Download only the best selected qualities", "Nur die besten ausgewählten Qualitäten herunterladen",
            "Csak a legjobb kijelölt minőség letöltése");
        A("dl.load", "↻ Load", "↻ Laden", "↻ Betöltés");
        A("dl.load_tip", "Reload format codes if needed", "Formatcodes bei Bedarf neu laden",
            "Formátumkódok újratöltése");
        A("dl.hint0",
            "Combined videos: downloads the format offered by the website that contains both audio and video.",
            "Kombinierte Videos: lädt das von der Website angebotene Format herunter, das Audio und Video enthält.",
            "Egyesített videók: a weboldal által kínált, hangot és képet egyben tartalmazó formátum letöltése.");
        A("dl.hint1",
            "Videos by resolution: downloads the version with the selected resolution, optionally in a given container (webm / mp4).",
            "Videos nach Auflösung: lädt die Version mit der gewählten Auflösung herunter, optional in einem bestimmten Container (webm / mp4).",
            "Videók felbontás szerint: a kiválasztott felbontású változat letöltése, opcionálisan adott konténerben (webm / mp4).");
        A("dl.hint2", "Split audio and video: the video and audio tracks are saved to separate files.",
            "Audio und Video getrennt: Video- und Audiospur werden in getrennten Dateien gespeichert.",
            "Hang és videó külön: a videó- és a hangsáv külön fájlba kerül.");
        A("dl.hint3", "Audio only: extracts the audio track to the selected format (requires ffmpeg).",
            "Nur Audio: extrahiert die Audiospur in das gewählte Format (ffmpeg erforderlich).",
            "Csak hang: a hangsáv kinyerése a kiválasztott formátumba (ffmpeg szükséges).");
        A("dl.hint4",
            "Format codes: check at least one format code for each URL. The green row is the first format of the URL.",
            "Formatcodes: Wähle für jede URL mindestens einen Formatcode. Die grüne Zeile ist das erste Format der URL.",
            "Formátumkódok: jelölj ki legalább egy formátumkódot minden URL-hez. A zöld sor az URL első formátuma.");
        A("dl.load_hint",
            " Use the Load button to list the available formats; checked format codes only apply in Format codes mode.",
            " Mit „Laden“ werden die verfügbaren Formate angezeigt; ausgewählte Formatcodes gelten nur im Modus Formatcodes.",
            " A Betöltés gombbal megnézheted az elérhető formátumokat; a kijelölt formátumkódok csak Formátumkódok módban érvényesek.");
        A("q.best_avail", "Best available quality", "Beste verfügbare Qualität", "Legjobb elérhető minőség");
        A("q.format18", "Format 18 (youtube.com only)", "Format 18 (nur youtube.com)", "18-as formátum (csak youtube.com)");
        A("q.worst_avail", "Worst available quality", "Schlechteste verfügbare Qualität", "Leggyengébb elérhető minőség");
        A("q.best_video", "Best quality video", "Video in bester Qualität", "Legjobb minőségű videó");
        A("q.worst_video", "Worst quality video", "Video in schlechtester Qualität", "Leggyengébb minőségű videó");
        A("q.best_audio", "Best quality audio", "Audio in bester Qualität", "Legjobb minőségű hang");
        A("q.worst_audio", "Worst quality audio", "Audio in schlechtester Qualität", "Leggyengébb minőségű hang");
        A("q.default_best", "default best quality", "Standard: beste Qualität", "alapértelmezett legjobb minőség");
        A("status.quality", "Quality: {0}", "Qualität: {0}", "Minőség: {0}");
        A("status.quality_fmt", "Quality: {0} (format={1})", "Qualität: {0} (Format={1})", "Minőség: {0} (formátum={1})");
        A("msg.fc_unsupported",
            "Format codes cannot be retrieved for playlists, channels and/or multiple videos.\n" +
            "Please list only individual video URLs or choose another download mode.\n\nUnsupported URLs:\n{0}",
            "Für Wiedergabelisten, Kanäle und/oder mehrere Videos können keine Formatcodes abgerufen werden.\n" +
            "Bitte nur einzelne Video-URLs angeben oder einen anderen Download-Modus wählen.\n\nNicht unterstützte URLs:\n{0}",
            "Lejátszási listákhoz, csatornákhoz és/vagy több videóhoz nem kérhetők le formátumkódok.\n" +
            "Csak egyedi videó URL-eket adj meg, vagy válassz másik letöltési módot.\n\nNem támogatott URL-ek:\n{0}");
        A("title.fc_unsupported", "Unsupported URLs", "Nicht unterstützte URLs", "Nem támogatott URL-ek");
        A("msg.fc_missing", "Click the Load button to get the format code list.",
            "Klicke auf „Laden“, um die Formatcode-Liste abzurufen.",
            "Kattints a Betöltés gombra a formátumkódok listájához.");
        A("title.fc_missing", "Format code list missing", "Formatcode-Liste fehlt", "Hiányzó formátumkód lista");
        A("msg.fc_incomplete", "At least one format code must be checked for each URL.",
            "Für jede URL muss mindestens ein Formatcode ausgewählt sein.",
            "Minden URL-hez legalább egy formátumkódot ki kell jelölni.");
        A("title.fc_incomplete", "Incomplete format code selection", "Unvollständige Formatcode-Auswahl",
            "Hiányos formátumkód választás");
        A("msg.args_changed", "The command arguments have been changed.\n\nAre you sure you want to apply them?",
            "Die Befehlsargumente wurden geändert.\n\nMöchtest du die Änderungen wirklich übernehmen?",
            "A parancs argumentumai módosultak.\n\nBiztosan alkalmazod a változtatásokat?");
        A("title.args_changed", "Apply changes?", "Änderungen übernehmen?", "Változások alkalmazása?");

        // ---------------------------------------------------------------- process panel
        A("proc.title", "Download status", "Download-Status", "Letöltés állapota");
        A("proc.view_log", "Current log", "Aktuelles Protokoll", "Aktuális napló");
        A("proc.open_dir", "Open destination folder", "Zielordner öffnen", "Célmappa megnyitása");
        A("proc.fatal", "The process was stopped due to a fatal error.",
            "Der Vorgang wurde wegen eines schwerwiegenden Fehlers angehalten.",
            "A folyamat végzetes hiba miatt leállt.");
        A("status.fatal", "Fatal error!", "Schwerwiegender Fehler!", "Végzetes hiba!");
        A("proc.interrupted", "Interrupted process!", "Vorgang abgebrochen!", "A folyamat megszakítva!");
        A("status.interrupted", "Interrupted", "Abgebrochen", "Megszakítva");
        A("proc.completed", "Successfully completed!", "Erfolgreich abgeschlossen!", "Sikeresen befejezve!");
        A("status.completed", "...Finished. Get your files at the destination you specified.",
            "...Fertig. Die Dateien befinden sich im angegebenen Zielordner.",
            "...Befejezve. A fájlokat a megadott célmappában találod.");
        A("proc.all_failed", "Sorry, all tasks failed!", "Leider sind alle Aufgaben fehlgeschlagen!",
            "Sajnos minden feladat sikertelen!");
        A("status.all_failed", "...Finished with errors. Check the output or the log file.",
            "...Mit Fehlern beendet. Prüfe die Ausgabe oder die Protokolldatei.",
            "...Befejezve, hibákkal. Nézd meg a kimenetet vagy a naplót.");
        A("proc.unfinished", "Not everything was successful.", "Nicht alles war erfolgreich.", "Nem minden sikerült.");
        A("status.unfinished", "...Finished, partly failed. Check the output or the log file.",
            "...Beendet, teilweise fehlgeschlagen. Prüfe die Ausgabe oder die Protokolldatei.",
            "...Befejezve, részben sikertelen. Nézd meg a kimenetet vagy a naplót.");
        A("proc.url_failed", "[Vidtuber]: FAILED! (exit code: {0})", "[Vidtuber]: FEHLGESCHLAGEN! (Exit-Code: {0})",
            "[Vidtuber]: SIKERTELEN! (kilépési kód: {0})");
        A("proc.url_done", "[Vidtuber]: SUCCESS!", "[Vidtuber]: ERFOLGREICH!", "[Vidtuber]: SIKERES!");
        A("proc.stop_received", "[Vidtuber]: STOP command received.", "[Vidtuber]: STOPP-Befehl empfangen.",
            "[Vidtuber]: LEÁLLÍTÁSI parancs érkezett.");

        // ---------------------------------------------------------------- confirm dialog
        A("confirm.title", "Confirm download", "Download bestätigen", "Letöltés megerősítése");
        A("confirm.info",
            "The following yt-dlp commands will be executed (the URL is appended to the end of each command). The commands can be edited if necessary.",
            "Die folgenden yt-dlp-Befehle werden ausgeführt (die URL wird am Ende jedes Befehls angehängt). Die Befehle können bei Bedarf bearbeitet werden.",
            "Az alábbi yt-dlp parancsok fognak lefutni (az URL a parancs végére kerül). A parancsok szükség esetén szerkeszthetők.");
        A("msg.cmd_empty", "A command cannot be empty.", "Ein Befehl darf nicht leer sein.", "Egy parancs sem lehet üres.");

        // ---------------------------------------------------------------- subtitles dialog
        A("sub.title", "Subtitle editor", "Untertitel-Editor", "Felirat szerkesztő");
        A("sub.write", "Download subtitles (--write-subs)", "Untertitel herunterladen (--write-subs)",
            "Feliratok letöltése (--write-subs)");
        A("sub.langs_info",
            "Subtitle languages separated by commas, e.g. \"en,de\", \"en.*,ja\" or \"all,-live_chat\". Leave empty for the default language.",
            "Untertitelsprachen durch Kommas getrennt, z. B. \"de,en\", \"en.*,ja\" oder \"all,-live_chat\". Leer lassen für die Standardsprache.",
            "Felirat nyelvek vesszővel elválasztva, pl. \"hu,en\", \"en.*,ja\" vagy \"all,-live_chat\". Üresen hagyva az alapértelmezett nyelv töltődik le.");
        A("sub.auto", "Also automatically generated subtitles (--write-auto-subs)",
            "Auch automatisch erzeugte Untertitel (--write-auto-subs)",
            "Automatikusan generált feliratok is (--write-auto-subs)");
        A("sub.embed", "Embed subtitles in the video (--embed-subs)", "Untertitel in das Video einbetten (--embed-subs)",
            "Feliratok beágyazása a videóba (--embed-subs)");
        A("sub.skip", "Download subtitles only, without video (--skip-download)",
            "Nur Untertitel herunterladen, ohne Video (--skip-download)",
            "Csak a feliratok letöltése, videó nélkül (--skip-download)");

        // ---------------------------------------------------------------- playlist dialog
        A("pl.title", "Playlist editor", "Wiedergabelisten-Editor", "Lejátszási lista szerkesztő");
        A("pl.info",
            "Check the URLs you want to download as playlists. In the \"Index / range\" field you can specify the items to download (e.g. 1,3,5-8); leave it empty to download the whole playlist.",
            "Wähle die URLs aus, die als Wiedergabeliste heruntergeladen werden sollen. Im Feld „Index / Bereich“ können die Einträge angegeben werden (z. B. 1,3,5-8); leer lassen, um die ganze Liste herunterzuladen.",
            "Jelöld be azokat az URL-eket, amelyeket lejátszási listaként szeretnél letölteni. Az \"Index / tartomány\" mezőben megadhatod a letöltendő elemeket (pl. 1,3,5-8); üresen hagyva a teljes lista letöltődik.");
        A("pl.clear_all", "Clear all", "Alle löschen", "Mindet törli");
        A("pl.err_format", "Invalid format: \"{0}\" (example: 1,3,5-8)", "Ungültiges Format: \"{0}\" (Beispiel: 1,3,5-8)",
            "Érvénytelen formátum: \"{0}\" (példa: 1,3,5-8)");
        A("pl.err_range", "Invalid range: \"{0}\" > \"{1}\"", "Ungültiger Bereich: \"{0}\" > \"{1}\"",
            "Érvénytelen tartomány: \"{0}\" > \"{1}\"");
        A("pl.err_dup", "Index \"{0}\" is included more than once.", "Index \"{0}\" ist mehrfach enthalten.",
            "A(z) \"{0}\" index többször szerepel.");

        // ---------------------------------------------------------------- settings dialog
        A("set.title", "Settings", "Einstellungen", "Beállítások");
        A("tab.general", "General", "Allgemein", "Általános");
        A("tab.exec", "Executables", "Ausführbare Dateien", "Futtatható fájlok");
        A("tab.network", "Network", "Netzwerk", "Hálózat");
        A("tab.auth", "Authentication", "Anmeldung", "Hitelesítés");
        A("tab.geo", "Geo restriction", "Geo-Beschränkung", "Földrajzi korlátozás");
        A("set.language", "Language:", "Sprache:", "Nyelv:");
        A("lang.default", "System default", "Systemstandard", "Rendszer alapértelmezett");
        A("set.outdir", "Download destination folder:", "Zielordner für Downloads:", "Letöltések célmappája:");
        A("set.playlist_sub", "Create subfolders when downloading playlists",
            "Beim Herunterladen von Wiedergabelisten Unterordner erstellen",
            "Almappák létrehozása lejátszási listák letöltésekor");
        A("set.include_id", "Include the video ID in the file name", "Video-ID in den Dateinamen aufnehmen",
            "Videó azonosító (ID) a fájlnévben");
        A("set.restrict", "ASCII-only characters in file names (--restrict-filenames)",
            "Nur ASCII-Zeichen in Dateinamen (--restrict-filenames)",
            "Csak ASCII karakterek a fájlnevekben (--restrict-filenames)");
        A("set.overwrite", "Overwrite existing files (--force-overwrites)",
            "Vorhandene Dateien überschreiben (--force-overwrites)", "Létező fájlok felülírása (--force-overwrites)");
        A("set.metadata", "Embed metadata (--embed-metadata)", "Metadaten einbetten (--embed-metadata)",
            "Metaadatok beágyazása (--embed-metadata)");
        A("set.thumb", "Embed thumbnail (--embed-thumbnail)", "Vorschaubild einbetten (--embed-thumbnail)",
            "Bélyegkép beágyazása (--embed-thumbnail)");
        A("set.warn_exit", "Ask for confirmation on exit", "Beim Beenden nachfragen", "Megerősítés kérése kilépéskor");
        A("set.clear_logs", "Clear log files on exit", "Protokolldateien beim Beenden leeren",
            "Naplófájlok törlése kilépéskor");
        A("set.auto_tip", "Search in the bin folder, the program folder and PATH",
            "Suche im bin-Ordner, im Programmordner und im PATH",
            "Keresés a bin mappában, a program mappájában és a PATH-ban");
        A("set.found", "✔ Found: {0}", "✔ Gefunden: {0}", "✔ Megtalálva: {0}");
        A("set.not_found", "✘ Not found", "✘ Nicht gefunden", "✘ Nem található");
        A("set.ffmpeg_problem", "⚠ {0}\nffmpeg: {1}", "⚠ {0}\nffmpeg: {1}", "⚠ {0}\nffmpeg: {1}");
        A("set.bin_hint",
            "Tip: if yt-dlp.exe and ffmpeg.exe are in this folder, the program finds them automatically:\n{0}",
            "Tipp: Liegen yt-dlp.exe und ffmpeg.exe in diesem Ordner, findet das Programm sie automatisch:\n{0}",
            "Tipp: ha a yt-dlp.exe és ffmpeg.exe ebben a mappában van, a program automatikusan megtalálja:\n{0}");
        A("msg.exe_not_found_auto", "{0} was not found in the bin folder, the program folder or PATH.",
            "{0} wurde weder im bin-Ordner noch im Programmordner oder im PATH gefunden.",
            "A(z) {0} nem található a bin mappában, a program mappájában és a PATH-ban sem.");
        A("dlg.exe_location", "{0} location", "Speicherort von {0}", "{0} helye");
        A("dlg.exe_filter", "{0} executable ({0}.exe)|{0}.exe|All executables (*.exe)|*.exe",
            "{0}-Programmdatei ({0}.exe)|{0}.exe|Alle Programmdateien (*.exe)|*.exe",
            "{0} futtatható fájl ({0}.exe)|{0}.exe|Minden futtatható fájl (*.exe)|*.exe");
        A("set.proxy", "Proxy:", "Proxy:", "Proxy:");
        A("set.proxy_hint", "HTTP/HTTPS/SOCKS proxy, e.g. socks5://user:pass@127.0.0.1:1080/",
            "HTTP/HTTPS/SOCKS-Proxy, z. B. socks5://user:pass@127.0.0.1:1080/",
            "HTTP/HTTPS/SOCKS proxy, pl. socks5://user:pass@127.0.0.1:1080/");
        A("set.timeout", "Timeout (s):", "Zeitlimit (s):", "Időtúllépés (mp):");
        A("set.retries", "Retries:", "Wiederholungen:", "Újrapróbálások:");
        A("set.frag_retries", "Fragment retries:", "Fragment-Wiederholungen:", "Fragmens újrapróbálások:");
        A("set.no_cert", "Skip SSL certificate verification (--no-check-certificates)",
            "SSL-Zertifikatsprüfung überspringen (--no-check-certificates)",
            "SSL tanúsítvány ellenőrzésének kihagyása (--no-check-certificates)");
        A("set.ext_dl", "External downloader:", "Externer Downloader:", "Külső letöltő:");
        A("set.ext_dl_args", "Downloader arguments:", "Downloader-Argumente:", "Külső letöltő arg.:");
        A("set.ext_dl_hint", "E.g. the path of aria2c and its arguments: -x 16 -s 16 -k 1M",
            "Z. B. Pfad zu aria2c und dessen Argumente: -x 16 -s 16 -k 1M",
            "Pl. aria2c elérési útja és argumentumai: -x 16 -s 16 -k 1M");
        A("set.username", "Username:", "Benutzername:", "Felhasználónév:");
        A("set.password", "Password:", "Passwort:", "Jelszó:");
        A("set.video_password", "Video password:", "Video-Passwort:", "Videó jelszó:");
        A("set.pwd_warning",
            "Warning: as in the original program, passwords are stored unencrypted in the settings file and passed on the command line.",
            "Achtung: Wie im Originalprogramm werden Passwörter unverschlüsselt in der Einstellungsdatei gespeichert und in der Befehlszeile übergeben.",
            "Figyelem: a jelszavak az eredeti programhoz hasonlóan titkosítatlanul kerülnek a beállítási fájlba és a parancssorba.");
        A("set.cookie_file", "Use a cookie file (--cookies)", "Cookie-Datei verwenden (--cookies)",
            "Sütifájl használata (--cookies)");
        A("set.cookie_browser", "Load cookies from browser (--cookies-from-browser)",
            "Cookies aus dem Browser laden (--cookies-from-browser)",
            "Sütik betöltése böngészőből (--cookies-from-browser)");
        A("set.browser_opt", "Extra:", "Zusatz:", "Kiegészítés:");
        A("set.browser_opt_tip", "Optional, e.g. :Profile 1 or +gnomekeyring", "Optional, z. B. :Profile 1 oder +gnomekeyring",
            "Opcionális, pl. :Profile 1 vagy +gnomekeyring");
        A("dlg.cookie_title", "Cookie file (Netscape format)", "Cookie-Datei (Netscape-Format)", "Sütifájl (Netscape formátum)");
        A("dlg.cookie_filter", "Text file (*.txt)|*.txt|All files (*.*)|*.*", "Textdatei (*.txt)|*.txt|Alle Dateien (*.*)|*.*",
            "Szövegfájl (*.txt)|*.txt|Minden fájl (*.*)|*.*");
        A("set.geo_proxy", "Geo verification proxy:", "Geo-Verifizierungsproxy:", "Geo-ellenőrző proxy:");
        A("set.geo_bypass", "Geo bypass (--xff):", "Geo-Umgehung (--xff):", "Geo bypass (--xff):");
        A("set.geo_country", "Country code:", "Ländercode:", "Ország kód:");
        A("set.geo_ip", "IP block (CIDR):", "IP-Block (CIDR):", "IP blokk (CIDR):");
        A("set.geo_hint",
            "The values of the three --xff fields are joined with spaces. Accepted values: \"default\", \"never\", a two-letter country code (e.g. DE) or an IP block in CIDR notation.",
            "Die Werte der drei --xff-Felder werden mit Leerzeichen verbunden. Erlaubt sind: \"default\", \"never\", ein zweistelliger Ländercode (z. B. DE) oder ein IP-Block in CIDR-Notation.",
            "A három --xff mező értéke szóközzel összefűzve kerül átadásra. Elfogadott értékek: \"default\", \"never\", kétbetűs országkód (pl. HU) vagy IP blokk CIDR formában.");
        A("msg.outdir_missing", "The download destination folder does not exist.",
            "Der Zielordner für Downloads existiert nicht.", "A letöltési célmappa nem létezik.");
        A("msg.int_fields", "Timeout and retries must be whole numbers (timeout at least 1).",
            "Zeitlimit und Wiederholungen müssen ganze Zahlen sein (Zeitlimit mindestens 1).",
            "Az időtúllépés és az újrapróbálások száma csak egész szám lehet (az időtúllépés legalább 1).");
        A("msg.cookie_missing", "The specified cookie file does not exist.", "Die angegebene Cookie-Datei existiert nicht.",
            "A megadott sütifájl nem létezik.");
        A("msg.ytdlp_save_anyway", "yt-dlp was not found at the specified location. Save anyway?",
            "yt-dlp wurde am angegebenen Ort nicht gefunden. Trotzdem speichern?",
            "A yt-dlp nem található a megadott helyen. Mented így is?");

        // ---------------------------------------------------------------- log viewer
        A("btn.close", "Close", "Schließen", "Bezárás");
        A("logs.title", "Log messages", "Protokollmeldungen", "Naplóüzenetek");
        A("logs.list", "Log file list", "Liste der Protokolldateien", "Naplófájlok listája");
        A("logs.messages", "Log messages", "Protokollmeldungen", "Naplóüzenetek");
        A("logs.refresh", "Refresh log messages", "Protokollmeldungen aktualisieren", "Naplóüzenetek frissítése");
        A("logs.clear", "Clear log messages", "Protokollmeldungen löschen", "Naplóüzenetek törlése");
        A("logs.open_folder", "Open folder", "Ordner öffnen", "Mappa megnyitása");
        A("logs.select", "Select a log file", "Wähle eine Protokolldatei aus", "Válassz egy naplófájlt");
        A("logs.clear_confirm", "Are you sure you want to clear the selected log file?\n\n{0}",
            "Soll die ausgewählte Protokolldatei wirklich geleert werden?\n\n{0}",
            "Biztosan törlöd a kijelölt naplófájl tartalmát?\n\n{0}");
        A("logs.confirm_title", "Please confirm", "Bitte bestätigen", "Megerősítés");

        // ---------------------------------------------------------------- exit and shutdown
        A("tab.exit", "Exit and Shutdown", "Beenden und Herunterfahren", "Kilépés és leállítás");
        A("set.on_exit", "Upon exiting the application", "Beim Beenden der Anwendung", "A programból való kilépéskor");
        A("set.clear_cache", "Remove cached files", "Zwischengespeicherte Dateien entfernen",
            "Gyorsítótárazott fájlok törlése");
        A("set.on_completion", "On operations completion", "Nach Abschluss der Vorgänge", "A műveletek befejezésekor");
        A("set.on_completion_hint",
            "These settings will remain active until the application is closed. If necessary, remember to reactivate them.",
            "Diese Einstellungen bleiben aktiv, bis die Anwendung geschlossen wird. Bei Bedarf müssen sie erneut aktiviert werden.",
            "Ezek a beállítások a program bezárásáig maradnak érvényben. Ha kell, a következő indításkor kapcsold be őket újra.");
        A("set.auto_exit", "Exit the application", "Anwendung beenden", "Kilépés a programból");
        A("set.shutdown", "Shutdown the system", "System herunterfahren", "A számítógép leállítása");
        A("cd.exit_title", "Vidtuber - Exiting!", "Vidtuber - Wird beendet!", "Vidtuber - Kilépés!");
        A("cd.exit_msg", "Exiting the application in {0} seconds", "Die Anwendung wird in {0} Sekunden beendet",
            "A program {0} másodperc múlva kilép");
        A("cd.shutdown_title", "Vidtuber - Shutdown!", "Vidtuber - Herunterfahren!", "Vidtuber - Leállítás!");
        A("cd.shutdown_msg", "The system will turn off in {0} seconds", "Das System wird in {0} Sekunden heruntergefahren",
            "A számítógép {0} másodperc múlva leáll");
        A("msg.shutdown_error", "Error while shutting down. Please see the log file for details.",
            "Fehler beim Herunterfahren. Details stehen in der Protokolldatei.",
            "Hiba történt a leállításkor. A részleteket lásd a naplófájlban.");

        // ---------------------------------------------------------------- playlist index/range
        A("pl.readme", "Read me", "Lies mich", "Olvass el");
        A("pl.readme_text",
            "To enable a playlist, check the box in the first column of the desired row. This will download the title and the playlist containing it. If no title is present, the playlist will still be downloaded if the URL refers to a playlist.\n\n" +
            "To index the playlist, select the row, use the «Index» and/or «Range» fields and click the corresponding «Add» button. You can use these controls multiple times for the same playlist. The index can also be typed directly in the last column.\n\n" +
            "To remove a playlist, uncheck its box and clear its index. To remove all settings, click «Clear all». To confirm everything, click «OK».\n\n" +
            "Examples:\nAdd item 8 to download only index 8 of the playlist.\nAdd the range 10-13 to download the videos within that range.\n1-3,7,10-13 downloads the items 1, 2, 3, 7, 10, 11, 12 and 13.",
            "Um eine Wiedergabeliste zu aktivieren, das Kästchen in der ersten Spalte der gewünschten Zeile ankreuzen. Dadurch werden der Titel und die Wiedergabeliste, die ihn enthält, heruntergeladen. Ist kein Titel vorhanden, wird die Liste trotzdem heruntergeladen, wenn die URL auf eine Wiedergabeliste verweist.\n\n" +
            "Zum Indizieren die Zeile auswählen, die Felder «Index» und/oder «Bereich» verwenden und auf das zugehörige «Hinzufügen» klicken. Diese Steuerelemente können für dieselbe Liste mehrfach verwendet werden. Der Index kann auch direkt in die letzte Spalte eingegeben werden.\n\n" +
            "Um eine Wiedergabeliste zu entfernen, das Kästchen abwählen und den Index löschen. Alle Einstellungen entfernt «Alle löschen». Mit «OK» wird alles bestätigt.\n\n" +
            "Beispiele:\nEintrag 8 hinzufügen, um nur Index 8 der Liste herunterzuladen.\nBereich 10-13 hinzufügen, um die Videos in diesem Bereich herunterzuladen.\n1-3,7,10-13 lädt die Einträge 1, 2, 3, 7, 10, 11, 12 und 13 herunter.",
            "Lejátszási lista engedélyezéséhez jelöld be a kívánt sor első oszlopában lévő négyzetet. Ekkor a cím és az azt tartalmazó lejátszási lista is letöltődik. Ha nincs cím, a lista akkor is letöltődik, ha az URL lejátszási listára mutat.\n\n" +
            "Indexeléshez jelöld ki a sort, add meg az «Index» és/vagy «Tartomány» értéket, majd kattints a hozzá tartozó «Hozzáadás» gombra. Ugyanahhoz a listához többször is használhatod. Az indexet közvetlenül az utolsó oszlopba is beírhatod.\n\n" +
            "Lista eltávolításához vedd ki a jelölést, és töröld az indexet. Minden beállítást a «Mindet törli» gomb töröl. Az «OK» gomb mindent jóváhagy.\n\n" +
            "Példák:\nA 8-as elem hozzáadásával csak a lista 8. eleme töltődik le.\nA 10-13 tartománnyal az ebbe eső videók töltődnek le.\nAz 1-3,7,10-13 az 1., 2., 3., 7., 10., 11., 12. és 13. elemet tölti le.");
        A("pl.add_group", "Add Index/Range", "Index/Bereich hinzufügen", "Index/tartomány hozzáadása");
        A("pl.index", "Index", "Index", "Index");
        A("pl.range", "Range", "Bereich", "Tartomány");
        A("pl.add", "Add", "Hinzufügen", "Hozzáadás");
        A("pl.add_index_tip", "Add index to the selected playlist", "Index zur ausgewählten Wiedergabeliste hinzufügen",
            "Index hozzáadása a kijelölt lejátszási listához");
        A("pl.add_range_tip", "Add range (from Index to Range) to the selected playlist",
            "Bereich (von Index bis Bereich) zur ausgewählten Wiedergabeliste hinzufügen",
            "Tartomány (Indextől Tartományig) hozzáadása a kijelölt lejátszási listához");
        A("pl.err_number", "Enter a positive whole number.", "Gib eine positive ganze Zahl ein.",
            "Adj meg egy pozitív egész számot.");
        A("pl.added_index", "Added index: \"{0}\"", "Index hinzugefügt: \"{0}\"", "Hozzáadott index: \"{0}\"");
        A("pl.added_range", "Added range indexes: \"{0}-{1}\"", "Bereich hinzugefügt: \"{0}-{1}\"",
            "Hozzáadott tartomány: \"{0}-{1}\"");
        A("pl.err_idx_exists", "Index \"{0}\" already included in this row",
            "Index \"{0}\" ist in dieser Zeile bereits enthalten",
            "A(z) \"{0}\" index már szerepel ebben a sorban");
        A("pl.err_range_exists", "Items in range \"{0}\" already included in this row",
            "Einträge im Bereich \"{0}\" sind in dieser Zeile bereits enthalten",
            "A(z) \"{0}\" tartomány egyes elemei már szerepelnek ebben a sorban");
    }
}
