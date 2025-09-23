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
    public class CurrentNetwork
    {
        [JsonProperty("SSID")]
        public string SSID { get; set; }

        [JsonProperty("RSSI")]
        public string RSSI { get; set; } 

        [JsonProperty("BSSID")]
        public string BSSID { get; set; }

        [JsonProperty("Connected")]
        public bool Connected { get; set; }

        [JsonProperty("LinkSpeed")]
        public string LinkSpeed { get; set; }        
    }
}