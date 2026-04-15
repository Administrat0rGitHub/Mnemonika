namespace Mnemonika.AppForms
{
    partial class CreateOrUpdateCardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label photoLabel;
            System.Windows.Forms.Label partOfSpeechIdLabel;
            System.Windows.Forms.Label themeIdLabel;
            System.Windows.Forms.Label difficultyIdLabel;
            System.Windows.Forms.Label exampleLabel;
            System.Windows.Forms.Label hintLabel;
            System.Windows.Forms.Label rusWordLabel;
            System.Windows.Forms.Label engWordLabel;
            System.Windows.Forms.Label tipicalMistakeLabel;
            System.Windows.Forms.Label britishTransLabel;
            System.Windows.Forms.Label northAmericanTransLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label generalCardMarkLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateOrUpdateCardForm));
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.backButton = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.generalCardMarkCheckBox = new System.Windows.Forms.CheckBox();
            this.mnemonicDeviceTextBox = new System.Windows.Forms.TextBox();
            this.rusWordTextBox = new System.Windows.Forms.TextBox();
            this.engWordTextBox = new System.Windows.Forms.TextBox();
            this.tipicalMistakeTextBox = new System.Windows.Forms.TextBox();
            this.britishTransTextBox = new System.Windows.Forms.TextBox();
            this.northAmericanTransTextBox = new System.Windows.Forms.TextBox();
            this.partOfSpeechIdComboBox = new System.Windows.Forms.ComboBox();
            this.themeIdComboBox = new System.Windows.Forms.ComboBox();
            this.difficultyIdComboBox = new System.Windows.Forms.ComboBox();
            this.exampleTextBox = new System.Windows.Forms.TextBox();
            this.hintTextBox = new System.Windows.Forms.TextBox();
            this.wordPictureBox = new System.Windows.Forms.PictureBox();
            this.deleteButton = new System.Windows.Forms.Button();
            this.saveChangesButton = new System.Windows.Forms.Button();
            photoLabel = new System.Windows.Forms.Label();
            partOfSpeechIdLabel = new System.Windows.Forms.Label();
            themeIdLabel = new System.Windows.Forms.Label();
            difficultyIdLabel = new System.Windows.Forms.Label();
            exampleLabel = new System.Windows.Forms.Label();
            hintLabel = new System.Windows.Forms.Label();
            rusWordLabel = new System.Windows.Forms.Label();
            engWordLabel = new System.Windows.Forms.Label();
            tipicalMistakeLabel = new System.Windows.Forms.Label();
            britishTransLabel = new System.Windows.Forms.Label();
            northAmericanTransLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            generalCardMarkLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wordPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // photoLabel
            // 
            photoLabel.AutoSize = true;
            photoLabel.Location = new System.Drawing.Point(334, 150);
            photoLabel.Name = "photoLabel";
            photoLabel.Size = new System.Drawing.Size(118, 13);
            photoLabel.TabIndex = 91;
            photoLabel.Text = "Изображение товара:";
            // 
            // partOfSpeechIdLabel
            // 
            partOfSpeechIdLabel.AutoSize = true;
            partOfSpeechIdLabel.Location = new System.Drawing.Point(14, 15);
            partOfSpeechIdLabel.Name = "partOfSpeechIdLabel";
            partOfSpeechIdLabel.Size = new System.Drawing.Size(67, 13);
            partOfSpeechIdLabel.TabIndex = 92;
            partOfSpeechIdLabel.Text = "Часть речи:";
            // 
            // themeIdLabel
            // 
            themeIdLabel.AutoSize = true;
            themeIdLabel.Location = new System.Drawing.Point(14, 42);
            themeIdLabel.Name = "themeIdLabel";
            themeIdLabel.Size = new System.Drawing.Size(37, 13);
            themeIdLabel.TabIndex = 94;
            themeIdLabel.Text = "Тема:";
            // 
            // difficultyIdLabel
            // 
            difficultyIdLabel.AutoSize = true;
            difficultyIdLabel.Location = new System.Drawing.Point(14, 69);
            difficultyIdLabel.Name = "difficultyIdLabel";
            difficultyIdLabel.Size = new System.Drawing.Size(66, 13);
            difficultyIdLabel.TabIndex = 96;
            difficultyIdLabel.Text = "Сложность:";
            // 
            // exampleLabel
            // 
            exampleLabel.AutoSize = true;
            exampleLabel.Location = new System.Drawing.Point(14, 96);
            exampleLabel.Name = "exampleLabel";
            exampleLabel.Size = new System.Drawing.Size(50, 13);
            exampleLabel.TabIndex = 98;
            exampleLabel.Text = "Пример:";
            // 
            // hintLabel
            // 
            hintLabel.AutoSize = true;
            hintLabel.Location = new System.Drawing.Point(14, 122);
            hintLabel.Name = "hintLabel";
            hintLabel.Size = new System.Drawing.Size(66, 13);
            hintLabel.TabIndex = 100;
            hintLabel.Text = "Подсказка:";
            // 
            // rusWordLabel
            // 
            rusWordLabel.AutoSize = true;
            rusWordLabel.Location = new System.Drawing.Point(334, 18);
            rusWordLabel.Name = "rusWordLabel";
            rusWordLabel.Size = new System.Drawing.Size(99, 13);
            rusWordLabel.TabIndex = 103;
            rusWordLabel.Text = "Слово на русском";
            // 
            // engWordLabel
            // 
            engWordLabel.AutoSize = true;
            engWordLabel.Location = new System.Drawing.Point(334, 44);
            engWordLabel.Name = "engWordLabel";
            engWordLabel.Size = new System.Drawing.Size(120, 13);
            engWordLabel.TabIndex = 105;
            engWordLabel.Text = "Слово на английском:";
            // 
            // tipicalMistakeLabel
            // 
            tipicalMistakeLabel.AutoSize = true;
            tipicalMistakeLabel.Location = new System.Drawing.Point(334, 70);
            tipicalMistakeLabel.Name = "tipicalMistakeLabel";
            tipicalMistakeLabel.Size = new System.Drawing.Size(99, 13);
            tipicalMistakeLabel.TabIndex = 107;
            tipicalMistakeLabel.Text = "Типичная ошибка:";
            // 
            // britishTransLabel
            // 
            britishTransLabel.AutoSize = true;
            britishTransLabel.Location = new System.Drawing.Point(334, 96);
            britishTransLabel.Name = "britishTransLabel";
            britishTransLabel.Size = new System.Drawing.Size(144, 13);
            britishTransLabel.TabIndex = 109;
            britishTransLabel.Text = "Британская транскрипция:";
            // 
            // northAmericanTransLabel
            // 
            northAmericanTransLabel.AutoSize = true;
            northAmericanTransLabel.Location = new System.Drawing.Point(334, 122);
            northAmericanTransLabel.Name = "northAmericanTransLabel";
            northAmericanTransLabel.Size = new System.Drawing.Size(159, 13);
            northAmericanTransLabel.TabIndex = 111;
            northAmericanTransLabel.Text = "Американская транскрипция:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(14, 148);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(127, 13);
            label1.TabIndex = 113;
            label1.Text = "Мнемонический прием:";
            // 
            // generalCardMarkLabel
            // 
            generalCardMarkLabel.AutoSize = true;
            generalCardMarkLabel.Location = new System.Drawing.Point(14, 176);
            generalCardMarkLabel.Name = "generalCardMarkLabel";
            generalCardMarkLabel.Size = new System.Drawing.Size(94, 13);
            generalCardMarkLabel.TabIndex = 115;
            generalCardMarkLabel.Text = "Общая карточка:";
            // 
            // splitContainer
            // 
            this.splitContainer.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.BackColor = System.Drawing.Color.White;
            this.splitContainer.Panel1.Controls.Add(this.backButton);
            this.splitContainer.Panel1.Controls.Add(this.titleLabel);
            this.splitContainer.Panel1.Controls.Add(this.pictureBox1);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.AutoScroll = true;
            this.splitContainer.Panel2.Controls.Add(generalCardMarkLabel);
            this.splitContainer.Panel2.Controls.Add(this.generalCardMarkCheckBox);
            this.splitContainer.Panel2.Controls.Add(label1);
            this.splitContainer.Panel2.Controls.Add(this.mnemonicDeviceTextBox);
            this.splitContainer.Panel2.Controls.Add(rusWordLabel);
            this.splitContainer.Panel2.Controls.Add(this.rusWordTextBox);
            this.splitContainer.Panel2.Controls.Add(engWordLabel);
            this.splitContainer.Panel2.Controls.Add(this.engWordTextBox);
            this.splitContainer.Panel2.Controls.Add(tipicalMistakeLabel);
            this.splitContainer.Panel2.Controls.Add(this.tipicalMistakeTextBox);
            this.splitContainer.Panel2.Controls.Add(britishTransLabel);
            this.splitContainer.Panel2.Controls.Add(this.britishTransTextBox);
            this.splitContainer.Panel2.Controls.Add(northAmericanTransLabel);
            this.splitContainer.Panel2.Controls.Add(this.northAmericanTransTextBox);
            this.splitContainer.Panel2.Controls.Add(partOfSpeechIdLabel);
            this.splitContainer.Panel2.Controls.Add(this.partOfSpeechIdComboBox);
            this.splitContainer.Panel2.Controls.Add(themeIdLabel);
            this.splitContainer.Panel2.Controls.Add(this.themeIdComboBox);
            this.splitContainer.Panel2.Controls.Add(difficultyIdLabel);
            this.splitContainer.Panel2.Controls.Add(this.difficultyIdComboBox);
            this.splitContainer.Panel2.Controls.Add(exampleLabel);
            this.splitContainer.Panel2.Controls.Add(this.exampleTextBox);
            this.splitContainer.Panel2.Controls.Add(hintLabel);
            this.splitContainer.Panel2.Controls.Add(this.hintTextBox);
            this.splitContainer.Panel2.Controls.Add(this.wordPictureBox);
            this.splitContainer.Panel2.Controls.Add(photoLabel);
            this.splitContainer.Panel2.Controls.Add(this.deleteButton);
            this.splitContainer.Panel2.Controls.Add(this.saveChangesButton);
            this.splitContainer.Size = new System.Drawing.Size(635, 446);
            this.splitContainer.SplitterDistance = 100;
            this.splitContainer.SplitterWidth = 5;
            this.splitContainer.TabIndex = 6;
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.backButton.Location = new System.Drawing.Point(94, 49);
            this.backButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(135, 28);
            this.backButton.TabIndex = 2;
            this.backButton.Text = "Вернуться назад";
            this.backButton.UseVisualStyleBackColor = false;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.titleLabel.Location = new System.Drawing.Point(96, 25);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(138, 15);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "ДОБАВИТЬ КАРТОЧКУ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Mnemonika.Properties.Resources.logo1;
            this.pictureBox1.Location = new System.Drawing.Point(15, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(70, 70);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // generalCardMarkCheckBox
            // 
            this.generalCardMarkCheckBox.Location = new System.Drawing.Point(148, 171);
            this.generalCardMarkCheckBox.Name = "generalCardMarkCheckBox";
            this.generalCardMarkCheckBox.Size = new System.Drawing.Size(163, 24);
            this.generalCardMarkCheckBox.TabIndex = 116;
            this.generalCardMarkCheckBox.UseVisualStyleBackColor = true;
            // 
            // mnemonicDeviceTextBox
            // 
            this.mnemonicDeviceTextBox.Location = new System.Drawing.Point(148, 145);
            this.mnemonicDeviceTextBox.Name = "mnemonicDeviceTextBox";
            this.mnemonicDeviceTextBox.Size = new System.Drawing.Size(163, 20);
            this.mnemonicDeviceTextBox.TabIndex = 114;
            // 
            // rusWordTextBox
            // 
            this.rusWordTextBox.Location = new System.Drawing.Point(501, 13);
            this.rusWordTextBox.Name = "rusWordTextBox";
            this.rusWordTextBox.Size = new System.Drawing.Size(121, 20);
            this.rusWordTextBox.TabIndex = 104;
            // 
            // engWordTextBox
            // 
            this.engWordTextBox.Location = new System.Drawing.Point(501, 39);
            this.engWordTextBox.Name = "engWordTextBox";
            this.engWordTextBox.Size = new System.Drawing.Size(121, 20);
            this.engWordTextBox.TabIndex = 106;
            // 
            // tipicalMistakeTextBox
            // 
            this.tipicalMistakeTextBox.Location = new System.Drawing.Point(501, 65);
            this.tipicalMistakeTextBox.Name = "tipicalMistakeTextBox";
            this.tipicalMistakeTextBox.Size = new System.Drawing.Size(121, 20);
            this.tipicalMistakeTextBox.TabIndex = 108;
            // 
            // britishTransTextBox
            // 
            this.britishTransTextBox.Location = new System.Drawing.Point(501, 91);
            this.britishTransTextBox.Name = "britishTransTextBox";
            this.britishTransTextBox.Size = new System.Drawing.Size(121, 20);
            this.britishTransTextBox.TabIndex = 110;
            // 
            // northAmericanTransTextBox
            // 
            this.northAmericanTransTextBox.Location = new System.Drawing.Point(501, 117);
            this.northAmericanTransTextBox.Name = "northAmericanTransTextBox";
            this.northAmericanTransTextBox.Size = new System.Drawing.Size(121, 20);
            this.northAmericanTransTextBox.TabIndex = 112;
            // 
            // partOfSpeechIdComboBox
            // 
            this.partOfSpeechIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.partOfSpeechIdComboBox.FormattingEnabled = true;
            this.partOfSpeechIdComboBox.Location = new System.Drawing.Point(148, 12);
            this.partOfSpeechIdComboBox.Name = "partOfSpeechIdComboBox";
            this.partOfSpeechIdComboBox.Size = new System.Drawing.Size(163, 21);
            this.partOfSpeechIdComboBox.TabIndex = 93;
            // 
            // themeIdComboBox
            // 
            this.themeIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.themeIdComboBox.FormattingEnabled = true;
            this.themeIdComboBox.Location = new System.Drawing.Point(148, 39);
            this.themeIdComboBox.Name = "themeIdComboBox";
            this.themeIdComboBox.Size = new System.Drawing.Size(163, 21);
            this.themeIdComboBox.TabIndex = 95;
            // 
            // difficultyIdComboBox
            // 
            this.difficultyIdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.difficultyIdComboBox.FormattingEnabled = true;
            this.difficultyIdComboBox.Location = new System.Drawing.Point(148, 66);
            this.difficultyIdComboBox.Name = "difficultyIdComboBox";
            this.difficultyIdComboBox.Size = new System.Drawing.Size(163, 21);
            this.difficultyIdComboBox.TabIndex = 97;
            // 
            // exampleTextBox
            // 
            this.exampleTextBox.Location = new System.Drawing.Point(148, 93);
            this.exampleTextBox.Name = "exampleTextBox";
            this.exampleTextBox.Size = new System.Drawing.Size(163, 20);
            this.exampleTextBox.TabIndex = 99;
            // 
            // hintTextBox
            // 
            this.hintTextBox.Location = new System.Drawing.Point(148, 119);
            this.hintTextBox.Name = "hintTextBox";
            this.hintTextBox.Size = new System.Drawing.Size(163, 20);
            this.hintTextBox.TabIndex = 101;
            // 
            // wordPictureBox
            // 
            this.wordPictureBox.BackColor = System.Drawing.Color.Silver;
            this.wordPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.wordPictureBox.Location = new System.Drawing.Point(501, 148);
            this.wordPictureBox.Name = "wordPictureBox";
            this.wordPictureBox.Size = new System.Drawing.Size(121, 83);
            this.wordPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.wordPictureBox.TabIndex = 92;
            this.wordPictureBox.TabStop = false;
            this.wordPictureBox.Click += new System.EventHandler(this.wordPictureBox_Click);
            // 
            // deleteButton
            // 
            this.deleteButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.deleteButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.deleteButton.Location = new System.Drawing.Point(209, 291);
            this.deleteButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(203, 28);
            this.deleteButton.TabIndex = 90;
            this.deleteButton.Text = "Удалить карточку";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // saveChangesButton
            // 
            this.saveChangesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.saveChangesButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.saveChangesButton.Location = new System.Drawing.Point(209, 255);
            this.saveChangesButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.saveChangesButton.Name = "saveChangesButton";
            this.saveChangesButton.Size = new System.Drawing.Size(203, 28);
            this.saveChangesButton.TabIndex = 89;
            this.saveChangesButton.Text = "Сохранить изменения";
            this.saveChangesButton.UseVisualStyleBackColor = false;
            this.saveChangesButton.Click += new System.EventHandler(this.saveChangesButton_Click);
            // 
            // CreateOrUpdateCardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(635, 446);
            this.Controls.Add(this.splitContainer);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CreateOrUpdateCardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Взаимодействие с карточками";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CreateOrUpdateOrderForm_FormClosed);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wordPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button saveChangesButton;
        private System.Windows.Forms.PictureBox wordPictureBox;
        private System.Windows.Forms.ComboBox partOfSpeechIdComboBox;
        private System.Windows.Forms.ComboBox themeIdComboBox;
        private System.Windows.Forms.ComboBox difficultyIdComboBox;
        private System.Windows.Forms.TextBox exampleTextBox;
        private System.Windows.Forms.TextBox hintTextBox;
        private System.Windows.Forms.TextBox rusWordTextBox;
        private System.Windows.Forms.TextBox engWordTextBox;
        private System.Windows.Forms.TextBox tipicalMistakeTextBox;
        private System.Windows.Forms.TextBox britishTransTextBox;
        private System.Windows.Forms.TextBox northAmericanTransTextBox;
        private System.Windows.Forms.CheckBox generalCardMarkCheckBox;
        private System.Windows.Forms.TextBox mnemonicDeviceTextBox;
    }
}