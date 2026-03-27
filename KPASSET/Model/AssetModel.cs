using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPASSET.Model
{
   public class AssetModel
    {
        public string asset_code { get; set; }
        public string asset_name { get; set; }
        public string category { get; set; }
        public string model { get; set; }
        public string color { get; set; }
        public string brand { get; set; }
        public string serialnumber { get; set; }
        public string vendor { get; set; }
        public string pur_date { get; set; }
        public string remark { get; set; }
        public string special { get; set; }
        public decimal price { get; set; }
        public string add_by { get; set; }
    }
}
