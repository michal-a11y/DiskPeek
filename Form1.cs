
using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DiskPeek
{
    public partial class Form1 : Form
    {
        private FlowLayoutPanel drivePanel;
        private Label timestampLabel;
        private Button refreshButton;

        private const string BackgroundColor = "#080A12";
        private const string CardColor = "#121727";
        private const string AccentColor = "#A78BFA";
        private const string StorageNamespace = @"root\Microsoft\Windows\Storage";

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
            RefreshDrives();
        }

        private void BuildInterface()
        {
            Text = "DiskPeek 0.9.4.7-INDEV";
            Size = new Size(850, 820);
            MinimumSize = new Size(700, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorTranslator.FromHtml(BackgroundColor);
            ForeColor = Color.White;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 125,
                BackColor = ColorTranslator.FromHtml(BackgroundColor)
            };

            Label title = new Label
            {
                Text = "DiskPeek",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 8),
                AutoSize = true
            };

            Label version = new Label
            {
                Text = "0.9.4.7-INDEV",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml(AccentColor),
                Location = new Point(27, 62),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "DRIVE MONITOR  |  POWERSHELL STORAGE TEMPERATURE",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Silver,
                Location = new Point(27, 87),
                AutoSize = true
            };

            refreshButton = new Button
            {
                Text = "Refresh",
                Size = new Size(110, 38),
                Location = new Point(700, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorTranslator.FromHtml("#25203A"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            refreshButton.FlatAppearance.BorderColor =
                ColorTranslator.FromHtml(AccentColor);

            refreshButton.Click += (s, e) => RefreshDrives();

            header.Controls.Add(title);
            header.Controls.Add(version);
            header.Controls.Add(subtitle);
            header.Controls.Add(refreshButton);

            drivePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(15),
                BackColor = ColorTranslator.FromHtml(BackgroundColor)
            };

            timestampLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                Padding = new Padding(15, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.Gray,
                BackColor = ColorTranslator.FromHtml(BackgroundColor)
            };

            Controls.Add(drivePanel);
            Controls.Add(timestampLabel);
            Controls.Add(header);
        }

        private void RefreshDrives()
        {
            drivePanel.SuspendLayout();
            drivePanel.Controls.Clear();

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (drive.IsReady)
                        drivePanel.Controls.Add(CreateDriveCard(drive));
                }
                catch
                {
                }
            }

            timestampLabel.Text =
                "Last refreshed: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            drivePanel.ResumeLayout();
        }

        private Panel CreateDriveCard(DriveInfo drive)
        {
            long total = drive.TotalSize;
            long free = drive.AvailableFreeSpace;
            long used = total - free;

            double percentage = total > 0
                ? (double)used / total * 100
                : 0;

            string volume = SafeGet(() => drive.VolumeLabel, "Unknown");
            string filesystem = SafeGet(() => drive.DriveFormat, "Unknown");

            DiagnosticResult media = GetMediaType(drive.Name);
            DiagnosticResult health = GetHealthStatus(drive.Name);
            DiagnosticResult temperature = GetTemperature(drive.Name);

            Color statusColor = GetStatusColor(free);

            Panel card = new Panel
            {
                Width = 770,
                Height = 300,
                Margin = new Padding(4, 5, 4, 10),
                BackColor = ColorTranslator.FromHtml(CardColor),
                Padding = new Padding(12)
            };

            Label driveName = new Label
            {
                Text = drive.Name,
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(14, 10),
                AutoSize = true
            };

            Label volumeName = new Label
            {
                Text = volume,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Silver,
                Location = new Point(17, 44),
                AutoSize = true
            };

            Label filesystemLabel = new Label
            {
                Text = "FILESYSTEM   " + filesystem,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightGray,
                Location = new Point(17, 70),
                AutoSize = true
            };

            Label mediaLabel = new Label
            {
                Text = "MEDIA   " + media.Value,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml(AccentColor),
                Location = new Point(210, 70),
                AutoSize = true
            };

            Label driveTypeLabel = new Label
            {
                Text = "TYPE   " + drive.DriveType,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightGray,
                Location = new Point(350, 70),
                AutoSize = true
            };

            Label capacity = new Label
            {
                Text = $"{FormatBytes(used)} used / {FormatBytes(total)}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.White,
                Location = new Point(17, 100),
                AutoSize = true
            };

            Label freeLabel = new Label
            {
                Text = FormatBytes(free) + " free",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = statusColor,
                Location = new Point(17, 123),
                AutoSize = true
            };

            ProgressBar progress = new ProgressBar
            {
                Location = new Point(17, 150),
                Size = new Size(720, 13),
                Minimum = 0,
                Maximum = 100,
                Value = Math.Clamp((int)percentage, 0, 100),
                Style = ProgressBarStyle.Continuous
            };

            Label spaceStatus = new Label
            {
                Text = "SPACE: " + GetStatusText(free),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = statusColor,
                Location = new Point(17, 174),
                AutoSize = true
            };

            Label healthStatus = new Label
            {
                Text = "HEALTH: " + health.Value,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = GetDiagnosticColor(health.State),
                Location = new Point(180, 174),
                AutoSize = true
            };

            Label temperatureStatus = new Label
            {
                Text = "TEMPERATURE: " + temperature.Value,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = GetDiagnosticColor(temperature.State),
                Location = new Point(17, 204),
                AutoSize = true
            };

            Label diagnosticStatus = new Label
            {
                Text = "MEDIA: " + media.State +
                       "   HEALTH: " + health.State +
                       "   TEMPERATURE: " + temperature.State,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Silver,
                Location = new Point(17, 232),
                AutoSize = true
            };

            TextBox temperatureDebug = new TextBox
            {
                Text = "TEMP DEBUG: " + temperature.Detail,
                Font = new Font("Consolas", 8),
                ForeColor = Color.LightSkyBlue,
                BackColor = ColorTranslator.FromHtml("#0B1020"),
                Location = new Point(17, 257),
                Size = new Size(730, 34),
                ReadOnly = true,
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Horizontal,
                WordWrap = false,
                TabStop = true,
                ShortcutsEnabled = true
            };

            card.Controls.Add(driveName);
            card.Controls.Add(volumeName);
            card.Controls.Add(filesystemLabel);
            card.Controls.Add(mediaLabel);
            card.Controls.Add(driveTypeLabel);
            card.Controls.Add(capacity);
            card.Controls.Add(freeLabel);
            card.Controls.Add(progress);
            card.Controls.Add(spaceStatus);
            card.Controls.Add(healthStatus);
            card.Controls.Add(temperatureStatus);
            card.Controls.Add(diagnosticStatus);
            card.Controls.Add(temperatureDebug);

            return card;
        }

        private class DiagnosticResult
        {
            public string Value { get; set; } = "UNKNOWN";
            public string State { get; set; } = "UNAVAILABLE";
            public string Detail { get; set; } = "";
        }

        private DiagnosticResult GetMediaType(string driveName)
        {
            int? index = GetPhysicalDiskIndex(driveName);

            if (index == null)
                return UnavailableResult("Unknown", "Physical disk mapping unavailable.");

            try
            {
                using var searcher = new ManagementObjectSearcher(
                    StorageNamespace,
                    "SELECT DeviceId, MediaType FROM MSFT_PhysicalDisk");

                foreach (ManagementObject disk in searcher.Get())
                {
                    using (disk)
                    {
                        if (Convert.ToInt32(disk["DeviceId"]) != index.Value)
                            continue;

                        if (disk["MediaType"] == null)
                            return UnavailableResult("Unknown", "MediaType is null.");

                        int media = Convert.ToInt32(disk["MediaType"]);

                        if (media == 3)
                            return AvailableResult("HDD");

                        if (media == 4)
                            return AvailableResult("SSD");

                        return UnsupportedResult("Unknown", "MediaType value: " + media);
                    }
                }

                return UnavailableResult("Unknown", "Physical disk not found.");
            }
            catch (Exception ex)
            {
                return ErrorResult("Unknown", ex.GetType().Name + ": " + ex.Message);
            }
        }

        private DiagnosticResult GetHealthStatus(string driveName)
        {
            int? index = GetPhysicalDiskIndex(driveName);

            if (index == null)
                return UnavailableResult("UNKNOWN", "Physical disk mapping unavailable.");

            try
            {
                using var searcher = new ManagementObjectSearcher(
                    StorageNamespace,
                    "SELECT DeviceId, HealthStatus FROM MSFT_PhysicalDisk");

                foreach (ManagementObject disk in searcher.Get())
                {
                    using (disk)
                    {
                        if (Convert.ToInt32(disk["DeviceId"]) != index.Value)
                            continue;

                        if (disk["HealthStatus"] == null)
                            return UnavailableResult("UNKNOWN", "HealthStatus is null.");

                        int health = Convert.ToInt32(disk["HealthStatus"]);

                        if (health > 2)
                            return UnsupportedResult("UNKNOWN", "HealthStatus value: " + health);

                        string value = health switch
                        {
                            0 => "HEALTHY",
                            1 => "WARNING",
                            2 => "UNHEALTHY",
                            _ => "UNKNOWN"
                        };

                        return AvailableResult(value);
                    }
                }

                return UnavailableResult("UNKNOWN", "Physical disk not found.");
            }
            catch (Exception ex)
            {
                return ErrorResult("UNKNOWN", ex.GetType().Name + ": " + ex.Message);
            }
        }

        private DiagnosticResult GetTemperature(string driveName)
        {
            int? index = GetPhysicalDiskIndex(driveName, out string mappingDetail);

            if (index == null)
                return UnavailableResult("N/A", "MAPPING FAILED: " + mappingDetail);

            try
            {
                // Use the same Windows Storage PowerShell pipeline that was
                // confirmed to return temperatures on this computer.
                const string script =
                    "$ErrorActionPreference = 'Stop'; " +
                    "$WarningPreference = 'SilentlyContinue'; " +
                    "Import-Module Storage -ErrorAction Stop; " +
                    "Get-PhysicalDisk | Get-StorageReliabilityCounter | " +
                    "ForEach-Object { " +
                    "if ($null -ne $_.Temperature) { " +
                    "Write-Output ('{0}|{1}' -f $_.DeviceId, $_.Temperature) " +
                    "} }";

                using Process process = new Process();
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                process.StartInfo.ArgumentList.Add("-NoLogo");
                process.StartInfo.ArgumentList.Add("-NoProfile");
                process.StartInfo.ArgumentList.Add("-NonInteractive");
                process.StartInfo.ArgumentList.Add("-ExecutionPolicy");
                process.StartInfo.ArgumentList.Add("Bypass");
                process.StartInfo.ArgumentList.Add("-Command");
                process.StartInfo.ArgumentList.Add(script);

                process.Start();

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                if (!process.WaitForExit(15000))
                {
                    process.Kill(true);
                    process.WaitForExit();
                    return ErrorResult(
                        "N/A",
                        mappingDetail + "; PowerShell timed out after 15 seconds.");
                }

                string output = outputTask.GetAwaiter().GetResult().Trim();
                string error = errorTask.GetAwaiter().GetResult().Trim();

                if (process.ExitCode != 0)
                {
                    string reason = string.IsNullOrWhiteSpace(error)
                        ? "PowerShell exited with code " + process.ExitCode + "."
                        : error;

                    return ErrorResult("N/A", mappingDetail + "; " + reason);
                }

                foreach (string line in output.Split(
                    new[] { '\r', '\n' },
                    StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] values = line.Trim().Split('|');

                    if (values.Length != 2 ||
                        !int.TryParse(values[0].Trim(), out int deviceId) ||
                        deviceId != index.Value)
                        continue;

                    if (!int.TryParse(values[1].Trim(), out int degrees))
                    {
                        return UnsupportedResult(
                            "N/A",
                            mappingDetail + "; PowerShell returned an unreadable temperature: " + line);
                    }

                    if (degrees <= 0 || degrees > 150)
                    {
                        return UnsupportedResult(
                            "N/A",
                            mappingDetail + "; PowerShell returned an invalid temperature: " + degrees);
                    }

                    return AvailableResult(
                        degrees + " °C",
                        mappingDetail + "; temperature obtained through Get-StorageReliabilityCounter.");
                }

                string detail = mappingDetail + "; PowerShell ran successfully, but returned no temperature for DeviceId " + index.Value + ".";
                if (!string.IsNullOrWhiteSpace(error))
                    detail += " PowerShell: " + error;
                if (!string.IsNullOrWhiteSpace(output))
                    detail += " Output: " + output.Replace(Environment.NewLine, " | ");

                return UnavailableResult("N/A", detail);
            }
            catch (Exception ex)
            {
                return ErrorResult(
                    "N/A",
                    mappingDetail + "; PowerShell temperature query failed: " +
                    ex.GetType().Name + ": " + ex.Message);
            }
        }

        private int? GetPhysicalDiskIndex(string driveName)
        {
            return GetPhysicalDiskIndex(driveName, out _);
        }

        private int? GetPhysicalDiskIndex(
            string driveName,
            out string detail)
        {
            string letter = driveName.Trim()
                .TrimEnd('\\')
                .ToUpperInvariant();

            bool logicalDiskMatched = false;
            bool partitionMatched = false;
            bool physicalDiskReferenceFound = false;

            try
            {
                using var logicalSearcher = new ManagementObjectSearcher(
                    "SELECT Antecedent, Dependent FROM Win32_LogicalDiskToPartition");

                foreach (ManagementObject association in logicalSearcher.Get())
                {
                    using (association)
                    {
                        string dependent =
                            association["Dependent"]?.ToString() ?? "";

                        string logicalDeviceId = ExtractWmiDeviceId(dependent);

                        if (!string.Equals(
                            logicalDeviceId,
                            letter,
                            StringComparison.OrdinalIgnoreCase))
                            continue;

                        logicalDiskMatched = true;

                        string antecedent =
                            association["Antecedent"]?.ToString() ?? "";

                        string partitionId = ExtractWmiDeviceId(antecedent);

                        if (string.IsNullOrWhiteSpace(partitionId))
                        {
                            detail = "Logical disk matched, but partition reference could not be read.";
                            return null;
                        }

                        using var diskSearcher = new ManagementObjectSearcher(
                            "SELECT Antecedent, Dependent FROM Win32_DiskDriveToDiskPartition");

                        foreach (ManagementObject diskAssociation in diskSearcher.Get())
                        {
                            using (diskAssociation)
                            {
                                string dependentPartition =
                                    diskAssociation["Dependent"]?.ToString() ?? "";

                                string dependentPartitionId =
                                    ExtractWmiDeviceId(dependentPartition);

                                if (!string.Equals(
                                    dependentPartitionId,
                                    partitionId,
                                    StringComparison.OrdinalIgnoreCase))
                                    continue;

                                partitionMatched = true;

                                string physicalReference =
                                    diskAssociation["Antecedent"]?.ToString() ?? "";

                                Match physicalMatch = Regex.Match(
                                    physicalReference,
                                    @"PHYSICALDRIVE\s*(\d+)",
                                    RegexOptions.IgnoreCase);

                                if (!physicalMatch.Success)
                                    continue;

                                physicalDiskReferenceFound = true;

                                if (int.TryParse(
                                    physicalMatch.Groups[1].Value,
                                    out int diskIndex))
                                {
                                    detail = letter + " -> " +
                                             partitionId + " -> PhysicalDrive" +
                                             diskIndex;

                                    return diskIndex;
                                }
                            }
                        }
                    }
                }

                if (!logicalDiskMatched)
                    detail = "No logical-disk association found for " + letter + ".";
                else if (!partitionMatched)
                    detail = "Logical disk matched; no matching partition-to-disk association.";
                else if (!physicalDiskReferenceFound)
                    detail = "Partition matched; PHYSICALDRIVE index could not be extracted.";
                else
                    detail = "Physical disk index could not be parsed.";

                return null;
            }
            catch (Exception ex)
            {
                detail = "Mapping exception: " +
                         ex.GetType().Name + ": " + ex.Message;
                return null;
            }
        }

        private string ExtractWmiDeviceId(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
                return "";

            Match match = Regex.Match(
                reference,
                @"DeviceID\s*=\s*""(?<value>[^""]+)""",
                RegexOptions.IgnoreCase);

            return match.Success ? match.Groups["value"].Value : "";
        }

        private DiagnosticResult AvailableResult(string value, string detail = "")
        {
            return new DiagnosticResult
            {
                Value = value,
                State = "AVAILABLE",
                Detail = detail
            };
        }

        private DiagnosticResult UnavailableResult(string value, string detail = "")
        {
            return new DiagnosticResult
            {
                Value = value,
                State = "UNAVAILABLE",
                Detail = detail
            };
        }

        private DiagnosticResult UnsupportedResult(string value, string detail = "")
        {
            return new DiagnosticResult
            {
                Value = value,
                State = "UNSUPPORTED",
                Detail = detail
            };
        }

        private DiagnosticResult ErrorResult(string value, string detail = "")
        {
            return new DiagnosticResult
            {
                Value = value,
                State = "ERROR",
                Detail = detail
            };
        }

        private Color GetDiagnosticColor(string state)
        {
            return state switch
            {
                "AVAILABLE" => Color.LimeGreen,
                "UNSUPPORTED" => Color.Gold,
                "UNAVAILABLE" => Color.Orange,
                "ERROR" => Color.Crimson,
                _ => Color.Gray
            };
        }

        private Color GetStatusColor(long free)
        {
            double gb = free / 1073741824d;

            if (gb >= 20) return Color.LimeGreen;
            if (gb >= 10) return Color.Gold;
            if (gb >= 5) return Color.OrangeRed;
            if (gb >= 1) return Color.Crimson;

            return Color.White;
        }

        private string GetStatusText(long free)
        {
            double gb = free / 1073741824d;

            if (gb >= 20) return "GOOD";
            if (gb >= 10) return "LOW";
            if (gb >= 5) return "VERY LOW";
            if (gb >= 1) return "CRITICAL";

            return "FULL";
        }

        private string FormatBytes(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int unit = 0;

            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }

            return $"{size:0.##} {units[unit]}";
        }

        private string SafeGet(Func<string> getter, string fallback)
        {
            try
            {
                return getter();
            }
            catch
            {
                return fallback;
            }
        }
    }
}
