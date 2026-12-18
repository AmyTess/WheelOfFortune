# Glücksrad

Namen eingeben, Rad drehen, Gewinner:in feiern – als eigenes kleines Fenster
auf dem Desktop.

## Starten

Doppelklick auf **Gluecksrad.exe**. Die Seite öffnet sich in einem eigenen
Edge-Fenster ohne Adressleiste (ist Edge nicht da, im Standardbrowser).

## Dateien

| Datei             | Zweck                                                  |
| ----------------- | ------------------------------------------------------ |
| `Gluecksrad.exe`  | Fertige App – doppelklicken                            |
| `index.html`      | Markup/Struktur der Seite                              |
| `styles.css`      | Styling                                                |
| `app.js`          | App-Logik (Rad, Ziehung, Sound, Import/Export)         |
| `Launcher.cs`     | Windows-Launcher (extrahiert Web-Assets, startet Edge) |
| `Gluecksrad.ico`  | Icon der EXE                                           |
| `build.cmd`       | Baut die EXE neu                                       |

Die EXE ist eine einzelne Datei: die Web-Assets (`index.html`, `styles.css`,
`app.js`) stecken eingebettet darin und werden beim Start nach
`%LOCALAPPDATA%\Gluecksrad\` entpackt. Der feste Pfad ist wichtig, weil der
Browser Namen/Logo/Einstellungen an die Datei-Adresse bindet.

Das EXPG-Logo ist als Standardlogo direkt in der App eingebettet. Über
„Bild wählen“ lässt es sich durch ein eigenes Bild ersetzen, „Entfernen“ holt
das EXPG-Logo zurück.

## Änderungen einbauen

1. `index.html`, `styles.css` oder `app.js` bearbeiten.
2. `build.cmd` ausführen.

Die EXE enthält immer den Stand der Web-Dateien zum Zeitpunkt des Builds.

## Gut zu wissen

- Namen, Gewinner, Logo, Ton- und Dauer-Einstellung speichert der Browser
  (Edge-Profil), nicht die EXE. Wer die EXE weitergeben will, nimmt nur
  `Gluecksrad.exe` mit.
- Die EXE ist selbst gebaut und nicht signiert. Lädt Windows sie aus dem
  Internet herunter, kann SmartScreen einmal nachfragen.
