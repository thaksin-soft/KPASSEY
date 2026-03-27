using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPASSET.Model
{
   public class RegisterModel
    {
        public string full_name { get; set; }
        public string user_name { get; set; }
        public string user_password { get; set; }
        public string role { get; set; }
        public string depart { get; set; }
        public string add_by { get; set; }
    }

}
