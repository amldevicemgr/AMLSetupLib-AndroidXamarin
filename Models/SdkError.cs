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
    public class SdkError
    {
        [JsonProperty("PackageName")]
        public string PackageName { get; set; }

        [JsonProperty("Type")]
        public int Type { get; set; }

        [JsonProperty("Reason")]
        public string Reason { get; set; }        
    }
}