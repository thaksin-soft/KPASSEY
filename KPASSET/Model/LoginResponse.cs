using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetAPI_Client.Models
{
    // ເຮົາປະກາດເປັນ public class ເພື່ອໃຫ້ Form ອື່ນໆເອີ້ນໃຊ້ໄດ້
    public class LoginResponse
    {
        // ໝາຍເຫດ: ຊື່ Property ຕ້ອງກົງກັບ Key ໃນ JSON ທີ່ NodeJS ສົ່ງມາ (Case Sensitive)
        public string resultCode { get; set; }
        public string depart_id { get; set; }
        public string full_name { get; set; }
        public string role_id { get; set; }
        public string accessToken { get; set; }
    }
}

