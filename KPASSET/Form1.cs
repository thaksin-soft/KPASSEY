using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KPASSET.Services; // ປ່ຽນຕາມ Namespace ຂອງເຈົ້າ
using KPASSET.Model;

namespace KPASSET
{
    public partial class FrmLogin : Form
    {
        // ສ້າງ Instance ຂອງ ApiService ໄວ້ໃຊ້ງານ
        private readonly ApiService _apiService = new ApiService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private async void cmdlogin_Click(object sender, EventArgs e)
        {
            // 1. Validation: ກວດສອບວ່າປ້ອນຂໍ້ມູນຄົບຫຼືບໍ່
            if (string.IsNullOrEmpty(txtusername.Text) || string.IsNullOrEmpty(txtpassword.Text))
            {
                MessageBox.Show("ກະລຸນາປ້ອນຊື່ຜູ້ໃຊ້ ແລະ ລະຫັດຜ່ານໃຫ້ຄົບຖ້ວນ!", "ແຈ້ງເຕືອນ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ສະແດງສະຖານະການກຳລັງເຮັດວຽກ (Option)
                cmdlogin.Enabled = false;
                cmdlogin.Text = "ກຳລັງກວດສອບ...";

                // 2. ເອີ້ນໃຊ້ ApiService ທີ່ເຮົາຂຽນໄວ້
                var result = await _apiService.LoginAsync(txtusername.Text.Trim(), txtpassword.Text.Trim());


                if (result != null && result.resultCode == "OK")
                {
                    // 3. ເກັບຂໍ້ມູນລົງໃນ GlobalData ເພື່ອໃຊ້ທັງ Project
                    GlobalData.AccessToken = result.accessToken;
                    GlobalData.FullName = result.full_name;
                    GlobalData.RoleID = result.role_id;

                    MessageBox.Show($"ຍິນດີຕ້ອນຮັບທ່ານ: {result.full_name}", "ເຂົ້າສູ່ລະບົບສຳເລັດ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. ເປີດໜ້າ MainForm ແລະ ປິດໜ້າ Login
                    FrmMain mainForm = new FrmMain();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("ຊື່ຜູ້ໃຊ້ ຫຼື ລະຫັດຜ່ານບໍ່ຖືກຕ້ອງ!", "ຜິດພາດ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtpassword.Clear();
                    txtpassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ບໍ່ສາມາດເຊື່ອມຕໍ່ຫາ Server ໄດ້: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // ຄືນສະຖານະປຸ່ມ
                cmdlogin.Enabled = true;
                cmdlogin.Text = "ເຂົ້າສູ່ລະບົບ";
            }
        }
    }
}
