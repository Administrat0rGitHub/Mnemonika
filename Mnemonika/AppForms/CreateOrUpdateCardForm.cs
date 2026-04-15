using Mnemonika.Classes;
using Mnemonika.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mnemonika.AppForms
{
    public partial class CreateOrUpdateCardForm : Form
    {
        Words _word;
        Auxs _aux;
        private string _selectedImagePath = null;
        private List<int> _partOfSpeechIds = new List<int>();
        private List<int> _themeIds = new List<int>();
        private List<int> _difficultyIds = new List<int>();

        public CreateOrUpdateCardForm(Words word = null)
        {
            InitializeComponent();

            _word = word;
            _aux = _word?.Auxs;

            SetFormStyle();
        }

        private void SetFormStyle()
        {
            titleLabel.Text = _word == null ? "ДОБАВЛЕНИЕ КАРТОЧКИ" : "РЕДАКТИРОВАНИЕ КАРТОЧКИ";

            LoadComboBoxes();

            partOfSpeechIdComboBox.SelectedIndex = 0;
            themeIdComboBox.SelectedIndex = 0;
            difficultyIdComboBox.SelectedIndex = 0;

            if (_word != null) FillWordInfo(_word);
        }

        private void LoadComboBoxes()
        {
            partOfSpeechIdComboBox.Items.Clear();
            themeIdComboBox.Items.Clear();
            difficultyIdComboBox.Items.Clear();
            _partOfSpeechIds.Clear();
            _themeIds.Clear();
            _difficultyIds.Clear();

            var partOfSpeeches = Program.context.PartOfSpeech.OrderBy(p => p.PartOfSpeech1).ToList();
            foreach (var partOfSpeech in partOfSpeeches)
            {
                partOfSpeechIdComboBox.Items.Add(partOfSpeech.PartOfSpeech1);
                _partOfSpeechIds.Add(partOfSpeech.IdPartOfSpeech);
            }

            var themes = Program.context.Theme.OrderBy(t => t.Theme1).ToList();
            foreach (var theme in themes)
            {
                themeIdComboBox.Items.Add(theme.Theme1);
                _themeIds.Add(theme.IdTheme);
            }

            var difficultys = Program.context.Difficulty.OrderBy(d => d.Difficulty1).ToList();
            foreach (var difficulty in difficultys)
            {
                difficultyIdComboBox.Items.Add(difficulty.Difficulty1);
                _difficultyIds.Add(difficulty.IdDifficulty);
            }
        }

        private void FillWordInfo(Words w)
        {
            int partOfSpeecheIndex = _partOfSpeechIds.IndexOf(w.PartOfSpeechId);
            int themeIndex = _themeIds.IndexOf(w.ThemeId);
            int difficultyIndex = _difficultyIds.IndexOf((int)w.DifficultyId);

            partOfSpeechIdComboBox.SelectedIndex = partOfSpeecheIndex;
            themeIdComboBox.SelectedIndex = themeIndex;
            difficultyIdComboBox.SelectedIndex = w.DifficultyId.HasValue ? difficultyIndex : 0;
            exampleTextBox.Text = w.Example;
            hintTextBox.Text = w.Hint;
            generalCardMarkCheckBox.Checked = w.GeneralCardMark;

            mnemonicDeviceTextBox.Text = w.Auxs.Mnemonic.FirstOrDefault(a => a.AuxId == _aux.IdAux)?.MnemonicDevice;

            rusWordTextBox.Text = w.Auxs.RusWord;
            engWordTextBox.Text = w.Auxs.EngWord;
            tipicalMistakeTextBox.Text = w.Auxs?.TipicalMistake;
            britishTransTextBox.Text = w.Auxs?.BritishTrans;
            northAmericanTransTextBox.Text = w.Auxs?.NorthAmericanTrans;
            ImageHelper.SetControlImage(wordPictureBox, w.Auxs.Photo);
        }

        private void SaveChangesLogic()
        {
            if (ValidationManager.ValidationHelper(rusWordTextBox.Text, engWordTextBox.Text)) return;

            if (MessageManager.ShowChoiceMessage("Сохранить изменения?", "Подтвердите действие") == DialogResult.No) return;

            try
            {
                if (_aux == null)
                {
                    _aux = new Auxs();
                    Program.context.Auxs.Add(_aux);
                }

                SaveAux(_aux);

                if (_word == null)
                {
                    _word = new Words();
                    Program.context.Words.Add(_word);
                }

                _word.AuxId = _aux.IdAux;

                SaveWord(_word);

                var existingMnemonic = Program.context.Mnemonic.FirstOrDefault(m => m.AuxId == _aux.IdAux);

                if (!string.IsNullOrWhiteSpace(mnemonicDeviceTextBox.Text))
                {
                    if (existingMnemonic == null)
                    {
                        existingMnemonic = new Mnemonic
                        {
                            AuxId = _aux.IdAux,
                            MnemonicDevice = mnemonicDeviceTextBox.Text
                        };
                        Program.context.Mnemonic.Add(existingMnemonic);
                    }
                    else
                    {
                        existingMnemonic.MnemonicDevice = mnemonicDeviceTextBox.Text.Trim();
                    }
                }
                else
                {
                    if (existingMnemonic != null)
                    {
                        Program.context.Mnemonic.Remove(existingMnemonic);
                    }
                }

                Program.context.SaveChanges();
                MessageManager.ShowInfoMessage("Данные сохранены", "Успех");
                backButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Не удалось сохранить изменения: {ex.Message}");
            }
        }

        private void SaveWord(Words w)
        {
            if (_word.IdWord == 0)
            {
                w.UserId = Program.currentUser.IdUser;
            }

            w.PartOfSpeechId = _partOfSpeechIds[partOfSpeechIdComboBox.SelectedIndex];
            w.ThemeId = _themeIds[themeIdComboBox.SelectedIndex];
            w.DifficultyId = _difficultyIds[difficultyIdComboBox.SelectedIndex];

            w.Example = exampleTextBox.Text;
            w.Hint = hintTextBox.Text;
            w.GeneralCardMark = generalCardMarkCheckBox.Checked;
        }

        private void SaveAux(Auxs a)
        {
            a.RusWord = rusWordTextBox.Text;
            a.EngWord = engWordTextBox.Text;
            a.TipicalMistake = tipicalMistakeTextBox.Text;
            a.BritishTrans = britishTransTextBox.Text;
            a.NorthAmericanTrans = northAmericanTransTextBox.Text;

            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            if (!string.IsNullOrEmpty(_selectedImagePath) && File.Exists(_selectedImagePath))
            {
                if (!string.IsNullOrEmpty(a.Photo))
                {
                    string oldFilePath = Path.Combine(imagesFolder, a.Photo);
                    if (File.Exists(oldFilePath))
                    {
                        try { File.Delete(oldFilePath); } catch { }
                    }
                }

                using (var originalImage = Image.FromFile(_selectedImagePath))
                {
                    var resizedImage = ResizeImage(originalImage, 300, 200);

                    string fileName = Path.GetFileName(_selectedImagePath);
                    string fullPath = Path.Combine(imagesFolder, fileName);

                    resizedImage.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);

                    a.Photo = fileName;
                }
            }
        }

        private Image ResizeImage(Image img, int maxWidth, int maxHeight)
        {
            // Сохраняем пропорции
            double ratioX = (double)maxWidth / img.Width;
            double ratioY = (double)maxHeight / img.Height;
            double ratio = Math.Min(ratioX, ratioY);

            int newWidth = (int)(img.Width * ratio);
            int newHeight = (int)(img.Height * ratio);

            var resized = new Bitmap(newWidth, newHeight);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, newWidth, newHeight);
            }
            return resized;
        }

        private void DeleteCardLogic()
        {
            if (MessageManager.ShowChoiceMessage("Удалить эту карточку? Это действие нельзя отменить."
                , "Подтвердите удаление") == DialogResult.No) return;

            try
            {
                // Удаляем изображение
                if (!string.IsNullOrEmpty(_word.Auxs.Photo))
                {
                    string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                    string filePath = Path.Combine(imagesFolder, _word.Auxs.Photo);
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                }

                // Удаляем пользовательскую оценку сложности
                var difficulties = Program.context.UserWordDifficulty.Where(d => d.WordId == _word.IdWord).ToList();
                Program.context.UserWordDifficulty.RemoveRange(difficulties);

                // Удаляем даты последнего просмотра
                var reviewDates = Program.context.UserWordLastReviewedDate.Where(r => r.WordId == _word.IdWord).ToList();
                Program.context.UserWordLastReviewedDate.RemoveRange(reviewDates);

                // Удаляем Mnemonic
                var mnemonics = Program.context.Mnemonic.Where(m => m.AuxId == _word.AuxId).ToList();
                Program.context.Mnemonic.RemoveRange(mnemonics);

                // Удаляем Aux
                var auxToDelete = Program.context.Auxs.FirstOrDefault(a => a.IdAux == _word.AuxId);
                if (auxToDelete != null)
                    Program.context.Auxs.Remove(auxToDelete);

                // Удаляем Word
                Program.context.Words.Remove(_word);

                Program.context.SaveChanges();

                MessageManager.ShowInfoMessage("Карточка успешно удалёна.", "Успех");
                backButton_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageManager.ShowErrorMessage($"Не удалось удалить карточку: {ex.Message}");
            }
        }

        private void wordPictureBox_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Выберите изображение для карточки";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Проверяем, что файл — изображение
                        using (var img = Image.FromFile(ofd.FileName))
                        {
                            _selectedImagePath = ofd.FileName;
                            wordPictureBox.Image = new Bitmap(img);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageManager.ShowErrorMessage($"Невозможно загрузить изображение: {ex.Message}");
                        _selectedImagePath = null;
                    }
                }
            }
        }

        private void saveChangesButton_Click(object sender, EventArgs e)
        {
            SaveChangesLogic();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            Form form = new MainForm();
            form.Show();
            this.Hide();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteCardLogic();
        }

        private void CreateOrUpdateOrderForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
