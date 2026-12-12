using System;
using System.Collections.Generic;
using System.IO;

public class AppConfig
{
    public string GameFolderPath { get; set; } = "";
    public string CSDKFolderPath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reduced_CSDK_12");
    public string VPKEditPath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vpkeditcli.exe");
    public string Source2ViewerPath { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Source2Viewer-CLI.exe");
    public float Gain { get; set; } = 0f;
    public int MicrophoneDeviceIndex { get; set; } = 0;

    public bool AutoPlayAudio { get; set; } = true;
    public Dictionary<string, string> VpkMapping { get; set; }
        = new Dictionary<string, string>();
}