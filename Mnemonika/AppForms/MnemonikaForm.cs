using Mnemonika.AppService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mnemonika.AppForms
{
    public partial class MnemonikaForm : Form
    {
        public MnemonikaForm()
        {
            InitializeComponent();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            ContextManager.users = null;
            this.Hide();
            LoginForm loginForm = new LoginForm();
            ContextManager.loginForm = loginForm;

            loginForm.Show();
        }
    }
}
