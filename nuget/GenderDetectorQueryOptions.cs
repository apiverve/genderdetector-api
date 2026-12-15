using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.GenderDetector
{
    /// <summary>
    /// Query options for the Gender Detector API
    /// </summary>
    public class GenderDetectorQueryOptions
    {
        /// <summary>
        /// The name for which you want to detect the gender
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Optional ISO 3166-1 alpha-2 country code (e.g., IT). When sent, the name is first looked up in that country's list from the WIPO World Gender-Name Dictionary 2.0, so Andrea returns male for IT. Names missing from that country's list, or no code at all, use the global prediction. UK is read as GB
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }
    }
}
