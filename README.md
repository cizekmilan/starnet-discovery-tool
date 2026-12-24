# 🛰️ STARNET Discovery Tool

> Windows desktop utility for simultaneously monitoring, decoding and inspecting Cisco Discovery Protocol (CDP) traffic on selected network interfaces.

## 🎯 Overview

STARNET Discovery Tool (SDT) captures CDP frames from all user-enabled network interfaces at the same time and displays the information advertised by neighboring devices. The live list helps review discovered devices, while packet inspection makes it possible to examine or export the original frame.

## ✨ Features

- Monitor all enabled network interfaces simultaneously; choose the interfaces in settings and pause or resume each one individually.
- Decode device identifiers, addresses, ports, platform and software details, capabilities, VLAN data and other CDP fields.
- Filter records by Device ID using a regular expression.
- Save up to 10 named filter presets, including the default `NATy` preset.
- Group and sort records, and choose which technical columns are visible.
- Inspect individual frames, copy their hexadecimal data and export them as `.pcap` files.
- Retain the latest 500 records in the live list with FIFO eviction.
- Check for newer application versions using the configured version metadata.

## 📡 Network Capture

The application runs packet capture concurrently on every enabled network interface using Npcap. Users choose which interfaces to monitor and can pause or resume each one separately in the settings window. SDT displays only CDP frames visible to those interfaces; available traffic depends on the network and switch configuration.

## 🧾 Decoded CDP Information

| Field | Information |
| --- | --- |
| Device ID | Advertised device identifier |
| Addresses | Advertised IPv4 and IPv6 addresses |
| Port ID | Advertised port or interface identifier |
| Platform and software | Device platform and software version |
| Capabilities | Advertised device capabilities |
| Network parameters | IP prefix, VTP management domain, native VLAN and duplex |
| Other TLVs | Additional or unrecognized CDP values |

## 📋 Record List and Filtering

Records can be grouped by Device ID, sorted by visible columns and filtered with a regular expression. Settings include a `NATy` preset (`^nat\-\d+\.starnet\.cz$`) when preset storage is first initialized. Save up to 10 named presets and remove the selected preset from the list. Selecting a preset loads and applies its regular expression. Removing a preset leaves the current filter expression intact, and the initial `NATy` preset is not recreated after deletion. The most recently used regular expression is saved separately and is not added to the preset list automatically. The technical view has configurable columns; the selection can be reset to its default layout. The list keeps up to 500 records and removes the oldest records first.

## 📦 Packet Inspection and Export

Select a record to inspect its packet details. The context menu can copy the captured frame as hexadecimal text or export it to a `.pcap` file for use in packet-analysis software.

## 🔄 Version Check

SDT reads the current version and release location from `appinfo.ini`. If a newer version is available, the application offers to open the configured release page.

## 🗂️ Project Structure

```text
/
├── .github/
│   └── workflows/
│       └── ci.yml                    # Windows restore, build and test workflow
├── CDPSniffer/                       # Windows Forms application
│   ├── GUI/                          # Main window, settings, filter presets and dialogs
│   ├── Properties/                   # Application settings and resources
│   ├── BoundedList.cs                # Fixed-capacity FIFO collection
│   ├── CdpPacket.cs                  # Ethernet and CDP frame parser
│   ├── IpAddressParameters.cs        # CDP address decoder
│   ├── PacketCaptureWorker.cs        # Per-interface packet capture
│   ├── Updater.cs                    # Version metadata reader
│   └── CDPSniffer.csproj
├── CDPSnifferTest/                   # MSTest project
│   ├── BoundedListTests.cs
│   ├── CdpPacketTests.cs
│   ├── IpAddressParametersTests.cs
│   ├── NetworkUtilitiesTests.cs
│   ├── CaptureDiagnosticTests.cs
│   └── UpdaterTests.cs
├── CDPSniffer.slnx
├── appinfo.ini                       # Version and release metadata
├── installer/                        # Inno Setup installer sources
│   ├── InnoDependency/
│   │   ├── CodeDependencies.iss      # .NET runtime detection and installation
│   │   └── README.md                 # Upstream source information
│   ├── installscript.iss             # Installer configuration and actions
│   ├── InstImage.bmp                 # Installer wizard artwork
│   ├── InstImageSmall.bmp
│   └── npcap-1.90.exe                # Bundled packet-capture driver installer
├── LICENSE
└── README.md
```

## 🔧 Requirements

- Windows
- .NET 8 Desktop Runtime to run the application
- Npcap for live packet capture
- A .NET SDK that supports the `.slnx` solution format to build and test the solution

Main NuGet packages:

- `SharpPcap`
- `ObjectListView.Repack.NET6Plus`

The test project uses:

- `Microsoft.NET.Test.Sdk`
- `MSTest.TestAdapter`
- `MSTest.TestFramework`

Building a custom installer additionally requires Inno Setup 6.7 or newer; the installer was tested with version 7.1.1.

The Windows CI workflow currently installs .NET SDK 8 and 10.

## 🚀 Running the Application

Install Npcap, start `Discovery.exe`, and select the network interfaces to monitor in the settings window.

From the solution directory, the application can also be restored and started with:

```powershell
dotnet restore CDPSniffer.slnx
dotnet run --project CDPSniffer\CDPSniffer.csproj
```

## 📦 Building a Custom Installer

The `installer` directory contains the Inno Setup script and the files it needs. The installer is built for the application version in the published `Discovery.exe` and reads the root `appinfo.ini` from GitHub's raw file endpoint when checking for a newer release. The metadata file is not duplicated under `installer`.

### Prerequisites

- Windows and the .NET 8 SDK
- [Inno Setup](https://jrsoftware.org/isinfo.php) 6.7 or newer (tested with version 7.1.1)
- [Npcap](https://npcap.com/) installer `npcap-1.90.exe` and installer artwork in `installer`
- [InnoDependencyInstaller](https://github.com/DomGries/InnoDependencyInstaller), which provides `CodeDependencies.iss`
- Internet access when the .NET 8 Desktop Runtime is not already installed, and for the optional version check

### Build steps

Run these commands from the repository root:

```powershell
dotnet restore CDPSniffer.slnx
dotnet publish CDPSniffer\CDPSniffer.csproj --configuration Release --output CDPSniffer\bin\Release\net8.0-windows
& "C:\Program Files\Inno Setup 7\ISCC.exe" installer\installscript.iss
```

The publish output path matches `ReleaseDir` in `installer\installscript.iss`. Confirm that `CDPSniffer\bin\Release\net8.0-windows\Discovery.exe` exists before compiling the Inno Setup script; Inno Setup packages the published files but does not build the application. The script reads the file version from `Discovery.exe` and copies the executable, its DLL dependencies, configuration files and JSON runtime files into the installer. Inno Setup writes the installer to `installer\Output`.

### What the installer does

1. Checks the root `appinfo.ini` hosted on GitHub with a bounded request timeout. If it finds a newer version, it offers to open the release page and stops the current setup if the page opens successfully. If the page cannot be opened, it reports the error and continues setup.
2. Checks for the .NET 8 Desktop Runtime. If it is missing, InnoDependencyInstaller downloads and installs it; the dependency script includes checksum validation and retries for failed downloads.
3. Installs SDT under Program Files, creates Start Menu shortcuts, and registers an uninstaller. The setup requires administrator privileges.
4. Runs the bundled Npcap installer if the Npcap service is not installed. If Npcap is present, the wizard offers an optional task to reinstall or update it.
5. Offers to start SDT after installation.

The installer downloads the .NET runtime only when it is missing. Npcap is bundled with the installer, so its setup does not depend on a separate Npcap download.

## 🧪 Testing

Run all tests from the solution directory:

```powershell
dotnet test CDPSniffer.slnx
```

The test suite covers:

- CDP Ethernet frame and TLV parsing
- IPv4 and IPv6 address decoding
- bounded FIFO collection behavior
- network utilities and capture diagnostics
- version metadata parsing

The Windows CI workflow restores, builds and tests the solution on pushes and pull requests.

## ⚠️ Current Limitations

- SDT can display only CDP frames that reach a selected capture interface.
- The application is Windows-only because it uses Windows Forms and Npcap.
- The live list retains at most 500 records; older records are discarded first.
- The user interface is primarily in Czech, while source-code comments are primarily in English.

## Status

Current status:

- ✅ simultaneous live capture from all enabled interfaces
- ✅ CDP parsing and decoded record display
- ✅ regular-expression filtering with saved presets and configurable columns
- ✅ packet inspection, hexadecimal copy and `.pcap` export
- ✅ bounded FIFO history and automated tests
- ✅ Windows CI workflow for restore, build and tests

## License

Educational project intended for study and demonstration purposes.
