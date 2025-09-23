using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AMLSetupLib.Models
{
    public class DeviceInfo
    {
        [JsonProperty("ActiveNetwork")]
        public CurrentNetwork ActiveNetwork { get; set; }

        [JsonProperty("AvailableStorage")]
        public long AvailableStorage { get; set; }  // In bytes (e.g., ~23.5 GB)

        [JsonProperty("Battery")]
        public BatteryStatus Battery { get; set; }

        [JsonProperty("BtMacAddress")]
        public string BtMacAddress { get; set; }

        [JsonProperty("Build")]
        public string Build { get; set; }

        [JsonProperty("DeviceUpTime")]
        public string DeviceUpTime { get; set; }  // Format: "HH:MM:SS"

        [JsonProperty("EthernetMacAddress")]
        public string EthernetMacAddress { get; set; }

        [JsonProperty("IpAddress")]
        public string IpAddress { get; set; }

        [JsonProperty("Model")]
        public string Model { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("SerialNumber")]
        public string SerialNumber { get; set; }

        [JsonProperty("WifiMacAddress")]
        public string WifiMacAddress { get; set; }
    }
}