using Mnemonika.AppForms;
using Mnemonika.Classes;
using Mnemonika.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mnemonika.CustomControls
{
    public partial class WordControl : UserControl
    {
        Words _word;
        Users _user = Program.currentUser;
        Auxs _uxs;
        int _difficultId;

        public WordControl(Words word)
        {
            InitializeComponent();

            _word = word;
            _uxs = Program.context.Auxs.FirstOrDefault(a => a.IdAux == _word.AuxId);

            ControlHelper();
        }

        private void ControlHelper()
        {
            FillCotrolText();
            SetControlColor();
        }

        private void FillCotrolText()
        {
            partOfSpeechLabel.Text = _word.PartOfSpeech.PartOfSpeech1;
            themeLabel.Text = _word.Theme.Theme1;
            difficultLabel.Text = _word.Difficulty?.Difficulty1;

            var progress = _word.UserWordLastReviewedDate.FirstOrDefault(u => u.UserId == _user?.IdUser);

            lastReviewedDateLabel.Text = progress?.LastReviewedDate.ToShortDateString() ?? "Не изучено";

            rusWordLabel.Text = _word.Auxs.RusWord;
            mnemonikLabel.Text = _word.Auxs.Mnemonic.FirstOrDefault(a => a.AuxId == _uxs.IdAux)?.MnemonicDevice;
            hintLabel.Text = _word.Hint;

            engWordLabel.Text = _word.Auxs.EngWord;
            mistakeLabel.Text = _word.Auxs.TipicalMistake;
            brLabel.Text = _word.Auxs.BritishTrans;
            enLabel.Text = _word.Auxs.NorthAmericanTrans;
            exampleLabel.Text = _word.Example;
            ImageHelper.SetControlImage(wordPictureBox, _word.Auxs.Photo);

            SetTextStyle();
            SetDifficultState();
            AddUserFunctional();
        }

        private void AddUserFunctional()
        {
            if (_user != null)
            {
                mnemonikLabel.Visible = true;
                easyRadioButton.Visible = true;
                normalRadioButton.Visible = true;
                hardRadioButton.Visible = true;

                if (_user.RoleId == 1)
                {
                    updateButton.Visible = true;
                }
                else
                {
                    updateButton.Visible = _word.UserId == _user.IdUser ? true : false;
                }
            }
        }

        private void SetTextStyle()
        {
            if (_word.Auxs.TipicalMistake != "")
            {
                mistakeLabel.Visible = true;
                engWordLabel.ForeColor = Color.Red;
            }
        }

        private void SetControlColor()
        {
            this.BackColor = _word.Difficulty?.IdDifficulty == 5 || _word.Difficulty?.IdDifficulty == 6 
                ? Color.FromArgb(0, 149, 255) : Color.White;

            if (_word.UserWordDifficulty.FirstOrDefault(u => u.UserId == _user?.IdUser)?.DifficultyId == 3)
            {
                this.BackColor = Color.FromArgb(255, 60, 0);
            }
        }

        private void SetDifficultState()
        {
            var progress = _word.UserWordDifficulty.FirstOrDefault(u => u.UserId == _user?.IdUser);

            easyRadioButton.Checked = progress?.DifficultyId == 1 ? true : false;
            normalRadioButton.Checked = progress?.DifficultyId == 2 ? true : false;
            hardRadioButton.Checked = progress?.DifficultyId == 3 ? true : false;
        }

        private void ChangeUserDifficult()
        {
            try
            {
                var existing = Program.context.UserWordDifficulty
                    .FirstOrDefault(uwd => uwd.UserId == _user.IdUser && uwd.WordId == _word.IdWord);

                if (existing != null)
                {
                    // Обновляем (если есть)
                    existing.DifficultyId = _difficultId;
                }
                else
                {
                    // Добавляем
                    var difficulty = new UserWordDifficulty()
                    {
                        UserId = _user.IdUser,
                        WordId = _word.IdWord,
                        DifficultyId = _difficultId
                    };
                    Program.context.UserWordDifficulty.Add(difficulty);
                }
                
                Program.context.SaveChanges();
                SetControlColor();
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage("Возникла ошибка при сохранении сложности карточки: " + ex.Message);
            }
        }

        private void UpdateLastReviewedDate()
        {
            try
            {
                if (_user == null) return;

                var existing = Program.context.UserWordLastReviewedDate
                    .FirstOrDefault(uwd => uwd.UserId == _user.IdUser && uwd.WordId == _word.IdWord);

                if (existing != null)
                {
                    // Обновляем (если есть)
                    existing.LastReviewedDate = DateTime.Today;
                }
                else
                {
                    // Добавляем
                    var reviewedDate = new UserWordLastReviewedDate()
                    {
                        UserId = _user.IdUser,
                        WordId = _word.IdWord,
                        LastReviewedDate = DateTime.Today
                    };
                    Program.context.UserWordLastReviewedDate.Add(reviewedDate);
                }

                Program.context.SaveChanges();
                SetControlColor();
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage("Возникла ошибка при сохранении результата изучения карточки: " + ex.Message);
            }
        }

        private void WordControl_Click(object sender, EventArgs e)
        {
            answerPanel.Visible = true;

            UpdateLastReviewedDate();
        }

        private void answerPanel_Click(object sender, EventArgs e)
        {
            answerPanel.Visible = false;

            var progress = _word.UserWordLastReviewedDate.FirstOrDefault(u => u.UserId == _user?.IdUser);

            lastReviewedDateLabel.Text = progress?.LastReviewedDate.ToShortDateString() ?? "Не изучено";
        }

        private void hintButton_Click(object sender, EventArgs e)
        {
            hintLabel.Visible = hintLabel.Visible == false ? true : false;
        }

        private void easyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            _difficultId = 1;
            ChangeUserDifficult();
        }

        private void normalRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            _difficultId = 2;
            ChangeUserDifficult();
        }

        private void hardRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            _difficultId = 3;
            ChangeUserDifficult();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            var form = new CreateOrUpdateCardForm(_word);
            form.Show();
            this.ParentForm.Hide();
        }
    }
}
