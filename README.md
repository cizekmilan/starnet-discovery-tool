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

The Windows CI workflow currently installs .NET SDK 8 and 10.

## 🚀 Running the Application

Install Npcap, start `Discovery.exe`, and select the network interfaces to monitor in the settings window.

From the solution directory, the application can also be restored and started with:

```powershell
dotnet restore CDPSniffer.slnx
dotnet run --project CDPSniffer\CDPSniffer.csproj
```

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
