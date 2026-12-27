using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Final_Project
{
    public partial class LogForm : Form
    {
        private const string CorrectUsername = "Admin";
        private const string CorrectPassword = "123";
        public bool IsAuthenticated { get; private set; } = false;
        public LogForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLog;
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            string Username = txtUser.Text.Trim();
            string Password = txtPass.Text;
            if (string.IsNullOrWhiteSpace(Username))
            {
                MessageBox.Show("يرجى ادخال اسم المستخدم ","الحقل اجباري", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtUser.Focus();
                return;
            }

             if(string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("يرجى ادخال كلمة المرور ", "الحقل اجباري", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtPass.Focus();
                return;
            }

            if (Username == CorrectUsername && Password == CorrectPassword)
            {
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                IsAuthenticated = false;
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة","فشل تسجيل الدخول ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Clear();
                txtPass.Focus();

            }
        }
    }
}
    

