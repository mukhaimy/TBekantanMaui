using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TBekantanMaui.WApiModels.nominatim
{
    // https://nominatim.openstreetmap.org/reverse?format=json&lat=-3.3128673112679334&lon=114.59699816816611

    public class ObjGeolocationNominatim
    {
        public long place_id { get; set; }
        public string licence { get; set; }
        public string osm_type { get; set; }
        public long osm_id { get; set; }
        public double lat { get; set; }
        public double lon { get; set; }
        public string display_name { get; set; }
        public NominatimAddress address { get; set; }
        public string[] boundingbox { get; set; }
    }

    public class NominatimAddress
    {
        public string road { get; set; }
        public string village { get; set; }
        public string city_district { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string ISO31662lvl4 { get; set; }
        public string postcode { get; set; }
        public string country { get; set; }
        public string country_code { get; set; }
    }

}
