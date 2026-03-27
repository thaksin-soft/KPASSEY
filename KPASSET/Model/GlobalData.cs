using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KPASSET.Model
{
    class GlobalData
    {
        // ເກັບ Token ທີ່ໄດ້ຈາກ NodeJS ໄວ້ບ່ອນນີ້ເພື່ອໃຊ້ທັງໂປຣແກຣມ
        public static string AccessToken { get; set; }
        public static string FullName { get; set; }
        public static string RoleID { get; set; }
    }
}
