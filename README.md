# Projecte P1: Trajectory Entries and Sector Demand

A Windows app that works out when every flight enters and leaves each open air traffic control sector over Spain, counts how many entries each sector receives over time, and shows when that exceeds its capacity. The day is replayed on a 2D map or a 3D globe, with charts and data exports.

It uses EUROCONTROL airspace and traffic data (AIRAC cycle 1608, the traffic of 28 July 2016) and was built for the PGTA course (Projectes en Gestió del Trànsit Aeri), Project 1.

<p align="center">
  <a href="https://github.com/PGTA-P1/Projecte/releases/latest/download/ProjecteP1-setup.exe">
    <img src="https://img.shields.io/badge/Download_for_Windows-ProjecteP1--setup.exe-1F6E6B?style=for-the-badge&logo=windows&logoColor=white" alt="Download for Windows: ProjecteP1-setup.exe">
  </a>
  <br>
  <sub>Windows 10/11, 64-bit · nothing else to install · <a href="https://github.com/PGTA-P1/Projecte/releases/latest">all releases</a></sub>
</p>

![The Spanish ACCs on the 3D globe at 09:50 on 28/07/2016, coloured by load, with the sector list sorted by load](docs/images/main-3d.jpg)

## Install

1. Download **[ProjecteP1-setup.exe](https://github.com/PGTA-P1/Projecte/releases/latest/download/ProjecteP1-setup.exe)**.
2. Run it. The setup is not signed, so Windows may show "Windows protected your PC": click **More info › Run anyway**.
3. Start **Projecte P1** from the Start menu.

It installs for your user only (no administrator rights needed) and includes everything it needs. It can be removed from **Settings › Apps**. An internet connection is needed for the map imagery.

## Features

- **Sector entries.** Entry, exit and duration of every flight in every open sector, from the exact 3D shape of the sectors and the opening scheme of each control centre. A minimum time in sector and a reentry time can be set.
- **Demand and capacity.** Entries counted in a sliding window and compared with each sector's capacity: green below 80 %, yellow up to 100 %, red when overloaded.
- **Map.** A 2D map or a 3D globe of the open sectors, coloured by load, with the aircraft moving through them. A traffic density view and a flight-level filter.
- **Replay.** A timeline from 1x to 1800x real speed; the sectors change as each centre opens and closes them.
- **Sector detail.** For any sector: demand against capacity over the day, aircraft inside, where its traffic comes from and goes to, and the flight levels used. Several sectors can be compared side by side.
- **Analysis.** A heat map of every sector's load over time, traffic over time, every overload and the busiest sectors.
- **Exports.** CSV files of the entries, demand, traffic, sectors and overloads; an Excel workbook per sector; the comparison of several sectors as CSV.
- **Your own data.** Load another set of input files; each file is checked and errors are reported with the file, the line and the reason.

## Usage

1. Choose **Load Data › Default data**. After about 10 seconds the sectors and the timeline appear.
2. Press **Play** (or Space). The pill next to it sets the speed; drag the time bar to jump.
3. Double-click a sector, on the map or in the list, to see it in detail. Tick two or more in the list to compare them. Click a column header of the list to sort it (again to reverse), e.g. by load to keep the busiest sectors on top.
4. Open **Analysis** for the whole day, and **Results** to save the files.

**Help** in the title bar (or F1) opens a short guide with a contents list on the left: getting started, what each part of the app does, and the keys and mouse actions. Every control also has a tooltip.

| | |
|---|---|
| ![The same moment on the flat 2D map](docs/images/map-2d.jpg) | ![Where the traffic flows over the whole simulation](docs/images/traffic-density.jpg) |
| 2D map | Traffic density |
| ![A sector's panel: load now, demand against capacity over the day, figures, flows and flight levels](docs/images/sector-panel.jpg) | ![Two sectors compared: load now, status over the day and figures](docs/images/comparison.jpg) |
| One sector in detail | Comparing sectors |

### Input files

The default data is built into the app. **Load Data › Your own files…** loads another set: add the files one by one, as a .zip, or drag them onto the window.

| File | Content |
|---|---|
| `.are` | Airblocks (the polygons sectors are made of) |
| `.sls` | Elementary sectors |
| `.spc` | Collapsed sectors |
| `.cfg` | Sector configurations of each control centre |
| `.cos` | Opening scheme: which configuration is open, and when |
| `.so6` | Flight trajectories |
| `.csv` | Hourly capacity per sector |
| `accs.txt` | The control centres to study |

### Parameters

Set in **Parameters**:

| Parameter | Default | Meaning |
|---|---|---|
| Minimum time in sector | 30 s | Shorter stays are not counted as entries |
| Reentry time | 60 s | A flight that comes back sooner keeps the same entry |
| Integration window | 20 min | Length of the window entries are counted in |
| Sliding step | 5 min | Time between the starts of two windows |

Capacity per window = hourly capacity × window / 60.

### Exports

The first export asks for a folder (default: `Documents\Projecte P1 exports`). The CSV files use `;` as separator, start with the parameters used, and give times in UTC.

| From | File | Content |
|---|---|---|
| **Results** menu | `entries.csv` | Every entry: flight, sector, entry and exit day and time, duration, ACC, configuration, cause |
| | `demand.csv`, `traffic.csv`, `sectors.csv`, `overloads.csv` | Demand per sector and step, traffic over time, the busiest sectors, every overload |
| A sector's panel, **↓** button | `sector_<NAME>.xlsx` | That sector's summary, demand over time, entries, flows and flight levels |
| The comparison, **↓** button | `comparison_load_<sectors>.csv` | The load of every compared sector side by side, at every sliding step |
| | `comparison_summary_<sectors>.csv` | One summary row per compared sector |

The **↓** buttons sit at the top of the sector panel and of the comparison, next to the **×**; they are easy to miss.

## Building from source

Needs the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), or Visual Studio 2022 with the ".NET desktop development" workload.

```bash
git clone https://github.com/PGTA-P1/Projecte.git
cd Projecte
dotnet run --project "Projecte1(WPF)/Projecte1(WPF).csproj"
```

Built with WPF on .NET 8, the [ArcGIS Maps SDK for .NET](https://developers.arcgis.com/net/) for the map and globe, and [NetTopologySuite](https://github.com/NetTopologySuite/NetTopologySuite) for the geometry. `installer/build-installer.ps1` builds the setup with [Inno Setup 6](https://jrsoftware.org/isinfo.php).

## Troubleshooting

- **The map stays black or grey:** the map imagery needs an internet connection.
- **An export fails:** the file is probably open in Excel. Close it and export again.
