using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mnemonika.AppForms;
using Mnemonika.AppModels;
using Mnemonika.AppService;

namespace Mnemonika.AppForms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            LogIn();
        }
        private void LogIn()
        {
            Program.currentUser = Program.context.Users.FirstOrDefault(u => u.Login == textBoxLogin.Text && u.Password == textBoxPassword.Text);

            if (Program.currentUser != null)
            {
                Form form = new MnemonikaForm();
                form.Show();
                this.Hide();
            }
          else  MessageBox.Show("Неверное имя или пароль!");
        }
    }
}
