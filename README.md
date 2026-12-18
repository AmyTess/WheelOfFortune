# Glücksrad

Namen eingeben, Rad drehen, Gewinner:in feiern – als eigenes kleines Fenster
auf dem Desktop.

## Starten

Doppelklick auf **Gluecksrad.exe**. Die Seite öffnet sich in einem eigenen
Edge-Fenster ohne Adressleiste (ist Edge nicht da, im Standardbrowser).

## Dateien

| Datei             | Zweck                                          |
| ----------------- | ---------------------------------------------- |
| `Gluecksrad.exe`  | Fertige App – doppelklicken                    |
| `index.html`      | Quellseite, läuft auch direkt im Browser       |
| `Launcher.cs`     | Startcode der EXE                              |
| `Gluecksrad.ico`  | Icon der EXE                                   |
| `build.cmd`       | Baut die EXE neu                               |

Die EXE ist eine einzelne Datei: `index.html` steckt eingebettet darin und wird
beim Start nach `%LOCALAPPDATA%\Gluecksrad\index.html` entpackt. Der feste Pfad
ist wichtig, weil der Browser Namen und Logo an die Datei-Adresse bindet.

Das EXPG-Logo ist als Standardlogo direkt in der Seite eingebettet. Über
„Bild wählen“ lässt es sich durch ein eigenes Bild ersetzen, „Entfernen“ holt
das EXPG-Logo zurück.

## Änderungen einbauen

1. `index.html` bearbeiten.
2. `build.cmd` doppelklicken.

Die EXE enthält immer den Stand der Seite zum Zeitpunkt des Builds.

## Gut zu wissen

- Namen und Logo speichert der Browser (Edge-Profil), nicht die EXE. Wer die
  EXE weitergeben will, nimmt nur `Gluecksrad.exe` mit.
- Die EXE ist selbst gebaut und nicht signiert. Lädt Windows sie aus dem
  Internet herunter, kann SmartScreen einmal nachfragen.
