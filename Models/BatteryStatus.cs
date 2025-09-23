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
    public class BatteryStatus
    {
        [JsonProperty("IsCharging")]
        public bool IsCharging { get; set; }

        [JsonProperty("BatteryPercent")]
        public int BatteryPercent { get; set; }        
    }
}