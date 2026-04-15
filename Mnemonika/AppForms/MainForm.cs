using Mnemonika.CustomControls;
using Mnemonika.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Mnemonika.AppForms
{
    public partial class MainForm : Form
    {
        Users _user = Program.currentUser;

        public MainForm()
        {
            InitializeComponent();

            SetFormFunctions();
        }

        private void SetFormFunctions()
        {
            SetUserName();
            if (_user == null) return;
            AddUserFunctional(_user.Role.IdRole);
            RefreshWords();
        }

        private void SetUserName()
        {
            if (_user == null) 
            { 
                fioLable.Text = null; 
                return; 
            }
            fioLable.Text = _user.FullName;
        }

        private void AddUserFunctional(int r)
        {
            addCardButton.Visible = true;

            findWordTextBox.Visible = true;
            filterComboBox.Visible = true;
            sortComboBox.Visible = true;
            findLabel.Visible = true;
            filterLabel.Visible = true;
            sortLabel.Visible = true;
            filterComboBox.SelectedIndex = 0;
            sortComboBox.SelectedIndex = 0;
        }

        private void RefreshWords()
        {
            flowLayoutPanel.Controls.Clear();

            IQueryable<Words> query = Program.context.Words;

            if (_user == null)
            {
                query = query.Where(w => w.GeneralCardMark == true);
            }

            else
            {
                if (_user.RoleId == 2 || _user.RoleId == 3)
                {
                    query = query.Where(w => w.GeneralCardMark == true || w.UserId == _user.IdUser);
                }

                if (!String.IsNullOrWhiteSpace(findWordTextBox.Text))
                    query = query.Where(w =>
                    w.Auxs.RusWord.ToLower().Contains(findWordTextBox.Text.ToLower())
                    || w.Hint.ToLower().Contains(findWordTextBox.Text.ToLower()));

                if (filterComboBox.SelectedIndex != 0)
                    query = query.Where(w => w.PartOfSpeechId == filterComboBox.SelectedIndex);

                if (sortComboBox.SelectedIndex == 0)
                    query = query.OrderBy(w => w.UserWordLastReviewedDate.FirstOrDefault(u => u.UserId == _user.IdUser).LastReviewedDate);

                else
                    query = query.OrderByDescending(w => w.UserWordLastReviewedDate.FirstOrDefault(u => u.UserId == _user.IdUser).LastReviewedDate);
            }


            var words = query.ToList();
            foreach (Words word in words)
            {
                WordControl wordControl = new WordControl(word);
                wordControl.Margin = new Padding(10, 10, 10, 0);
                flowLayoutPanel.Controls.Add(wordControl);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void addCardButton_Click(object sender, EventArgs e)
        {
            Form form = new CreateOrUpdateCardForm();
            form.Show();
            this.Hide();
        }

        private void logOutButton_Click(object sender, EventArgs e)
        {
            Form form = new AuthorizationForm();
            form.Show();
            this.Hide();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshWords();
        }

        private void findWordTextBox_TextChanged(object sender, EventArgs e)
        {
            RefreshWords();
        }

        private void filterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshWords();
        }

        private void sortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshWords();
        }
    }
}
