namespace Mnemonika.AppControls
{
    partial class MnemonikControls
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.answerPanel = new System.Windows.Forms.Panel();
            this.enLabel = new System.Windows.Forms.Label();
            this.brLabel = new System.Windows.Forms.Label();
            this.mistakeLabel = new System.Windows.Forms.Label();
            this.engWordLabel = new System.Windows.Forms.Label();
            this.exampleLabel = new System.Windows.Forms.Label();
            this.updateButton = new System.Windows.Forms.Button();
            this.hardRadioButton = new System.Windows.Forms.RadioButton();
            this.normalRadioButton = new System.Windows.Forms.RadioButton();
            this.easyRadioButton = new System.Windows.Forms.RadioButton();
            this.mnemonikLabel = new System.Windows.Forms.Label();
            this.hintButton = new System.Windows.Forms.Button();
            this.hintLabel = new System.Windows.Forms.Label();
            this.lastReviewedDateLabel = new System.Windows.Forms.Label();
            this.rusWordLabel = new System.Windows.Forms.Label();
            this.difficultLabel = new System.Windows.Forms.Label();
            this.themeLabel = new System.Windows.Forms.Label();
            this.partOfSpeechLabel = new System.Windows.Forms.Label();
            this.wordPictureBox = new System.Windows.Forms.PictureBox();
            this.answerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.wordPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // answerPanel
            // 
            this.answerPanel.Controls.Add(this.enLabel);
            this.answerPanel.Controls.Add(this.brLabel);
            this.answerPanel.Controls.Add(this.mistakeLabel);
            this.answerPanel.Controls.Add(this.engWordLabel);
            this.answerPanel.Controls.Add(this.exampleLabel);
            this.answerPanel.Controls.Add(this.wordPictureBox);
            this.answerPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.answerPanel.Location = new System.Drawing.Point(0, 0);
            this.answerPanel.Name = "answerPanel";
            this.answerPanel.Size = new System.Drawing.Size(600, 177);
            this.answerPanel.TabIndex = 46;
            this.answerPanel.Visible = false;
            // 
            // enLabel
            // 
            this.enLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.enLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.enLabel.Location = new System.Drawing.Point(247, 88);
            this.enLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.enLabel.Name = "enLabel";
            this.enLabel.Size = new System.Drawing.Size(339, 18);
            this.enLabel.TabIndex = 24;
            this.enLabel.Text = "Английское произношение";
            // 
            // brLabel
            // 
            this.brLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.brLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.brLabel.Location = new System.Drawing.Point(247, 52);
            this.brLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.brLabel.Name = "brLabel";
            this.brLabel.Size = new System.Drawing.Size(339, 18);
            this.brLabel.TabIndex = 23;
            this.brLabel.Text = "Британское произношение";
            // 
            // mistakeLabel
            // 
            this.mistakeLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.mistakeLabel.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mistakeLabel.Location = new System.Drawing.Point(429, 14);
            this.mistakeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.mistakeLabel.Name = "mistakeLabel";
            this.mistakeLabel.Size = new System.Drawing.Size(157, 18);
            this.mistakeLabel.TabIndex = 22;
            this.mistakeLabel.Text = "Ошибка";
            // 
            // engWordLabel
            // 
            this.engWordLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.engWordLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.engWordLabel.Location = new System.Drawing.Point(247, 14);
            this.engWordLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.engWordLabel.Name = "engWordLabel";
            this.engWordLabel.Size = new System.Drawing.Size(168, 18);
            this.engWordLabel.TabIndex = 21;
            this.engWordLabel.Text = "Слово на англ.";
            // 
            // exampleLabel
            // 
            this.exampleLabel.AutoEllipsis = true;
            this.exampleLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exampleLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exampleLabel.Location = new System.Drawing.Point(247, 113);
            this.exampleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.exampleLabel.Name = "exampleLabel";
            this.exampleLabel.Size = new System.Drawing.Size(339, 40);
            this.exampleLabel.TabIndex = 19;
            this.exampleLabel.Text = "Пример";
            // 
            // updateButton
            // 
            this.updateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.updateButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.updateButton.Location = new System.Drawing.Point(606, 126);
            this.updateButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(116, 28);
            this.updateButton.TabIndex = 45;
            this.updateButton.Text = "Редактировать";
            this.updateButton.UseVisualStyleBackColor = false;
            this.updateButton.Visible = false;
            // 
            // hardRadioButton
            // 
            this.hardRadioButton.AutoSize = true;
            this.hardRadioButton.Location = new System.Drawing.Point(624, 69);
            this.hardRadioButton.Name = "hardRadioButton";
            this.hardRadioButton.Size = new System.Drawing.Size(64, 17);
            this.hardRadioButton.TabIndex = 44;
            this.hardRadioButton.TabStop = true;
            this.hardRadioButton.Text = "Сложно";
            this.hardRadioButton.UseVisualStyleBackColor = true;
            this.hardRadioButton.Visible = false;
            // 
            // normalRadioButton
            // 
            this.normalRadioButton.AutoSize = true;
            this.normalRadioButton.Location = new System.Drawing.Point(624, 46);
            this.normalRadioButton.Name = "normalRadioButton";
            this.normalRadioButton.Size = new System.Drawing.Size(62, 17);
            this.normalRadioButton.TabIndex = 43;
            this.normalRadioButton.TabStop = true;
            this.normalRadioButton.Text = "Средне";
            this.normalRadioButton.UseVisualStyleBackColor = true;
            this.normalRadioButton.Visible = false;
            // 
            // easyRadioButton
            // 
            this.easyRadioButton.AutoSize = true;
            this.easyRadioButton.Location = new System.Drawing.Point(624, 23);
            this.easyRadioButton.Name = "easyRadioButton";
            this.easyRadioButton.Size = new System.Drawing.Size(56, 17);
            this.easyRadioButton.TabIndex = 42;
            this.easyRadioButton.TabStop = true;
            this.easyRadioButton.Text = "Легко";
            this.easyRadioButton.UseVisualStyleBackColor = true;
            this.easyRadioButton.Visible = false;
            // 
            // mnemonikLabel
            // 
            this.mnemonikLabel.AutoEllipsis = true;
            this.mnemonikLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.mnemonikLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mnemonikLabel.Location = new System.Drawing.Point(345, 130);
            this.mnemonikLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.mnemonikLabel.Name = "mnemonikLabel";
            this.mnemonikLabel.Size = new System.Drawing.Size(243, 18);
            this.mnemonikLabel.TabIndex = 41;
            this.mnemonikLabel.Text = "Мнемоника";
            this.mnemonikLabel.Visible = false;
            // 
            // hintButton
            // 
            this.hintButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.hintButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.hintButton.Location = new System.Drawing.Point(253, 125);
            this.hintButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.hintButton.Name = "hintButton";
            this.hintButton.Size = new System.Drawing.Size(87, 28);
            this.hintButton.TabIndex = 40;
            this.hintButton.Text = "Подсказка";
            this.hintButton.UseVisualStyleBackColor = false;
            // 
            // hintLabel
            // 
            this.hintLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.hintLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.hintLabel.Location = new System.Drawing.Point(253, 154);
            this.hintLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(335, 18);
            this.hintLabel.TabIndex = 39;
            this.hintLabel.Text = "Транспортное средство";
            this.hintLabel.Visible = false;
            // 
            // lastReviewedDateLabel
            // 
            this.lastReviewedDateLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lastReviewedDateLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lastReviewedDateLabel.Location = new System.Drawing.Point(249, 23);
            this.lastReviewedDateLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lastReviewedDateLabel.Name = "lastReviewedDateLabel";
            this.lastReviewedDateLabel.Size = new System.Drawing.Size(339, 18);
            this.lastReviewedDateLabel.TabIndex = 38;
            this.lastReviewedDateLabel.Text = "Не изучено";
            // 
            // rusWordLabel
            // 
            this.rusWordLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rusWordLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rusWordLabel.Location = new System.Drawing.Point(253, 81);
            this.rusWordLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.rusWordLabel.Name = "rusWordLabel";
            this.rusWordLabel.Size = new System.Drawing.Size(335, 18);
            this.rusWordLabel.TabIndex = 37;
            this.rusWordLabel.Text = "Транспортное средство";
            // 
            // difficultLabel
            // 
            this.difficultLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.difficultLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.difficultLabel.Location = new System.Drawing.Point(21, 136);
            this.difficultLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.difficultLabel.Name = "difficultLabel";
            this.difficultLabel.Size = new System.Drawing.Size(202, 18);
            this.difficultLabel.TabIndex = 36;
            this.difficultLabel.Text = "Сложность";
            // 
            // themeLabel
            // 
            this.themeLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.themeLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.themeLabel.Location = new System.Drawing.Point(21, 81);
            this.themeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.themeLabel.Name = "themeLabel";
            this.themeLabel.Size = new System.Drawing.Size(202, 18);
            this.themeLabel.TabIndex = 35;
            this.themeLabel.Text = "Прилагательные";
            // 
            // partOfSpeechLabel
            // 
            this.partOfSpeechLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.partOfSpeechLabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.partOfSpeechLabel.Location = new System.Drawing.Point(21, 23);
            this.partOfSpeechLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.partOfSpeechLabel.Name = "partOfSpeechLabel";
            this.partOfSpeechLabel.Size = new System.Drawing.Size(202, 18);
            this.partOfSpeechLabel.TabIndex = 34;
            this.partOfSpeechLabel.Text = "Существительное";
            // 
            // wordPictureBox
            // 
            this.wordPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.wordPictureBox.Image = global::Mnemonika1.Properties.Resources.person;
            this.wordPictureBox.Location = new System.Drawing.Point(14, 14);
            this.wordPictureBox.Name = "wordPictureBox";
            this.wordPictureBox.Size = new System.Drawing.Size(209, 150);
            this.wordPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.wordPictureBox.TabIndex = 16;
            this.wordPictureBox.TabStop = false;
            // 
            // MnemonikControls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.answerPanel);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.hardRadioButton);
            this.Controls.Add(this.normalRadioButton);
            this.Controls.Add(this.easyRadioButton);
            this.Controls.Add(this.mnemonikLabel);
            this.Controls.Add(this.hintButton);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.lastReviewedDateLabel);
            this.Controls.Add(this.rusWordLabel);
            this.Controls.Add(this.difficultLabel);
            this.Controls.Add(this.themeLabel);
            this.Controls.Add(this.partOfSpeechLabel);
            this.Name = "MnemonikControls";
            this.Size = new System.Drawing.Size(738, 177);
            this.answerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.wordPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel answerPanel;
        private System.Windows.Forms.Label enLabel;
        private System.Windows.Forms.Label brLabel;
        private System.Windows.Forms.Label mistakeLabel;
        private System.Windows.Forms.Label engWordLabel;
        private System.Windows.Forms.Label exampleLabel;
        private System.Windows.Forms.PictureBox wordPictureBox;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.RadioButton hardRadioButton;
        private System.Windows.Forms.RadioButton normalRadioButton;
        private System.Windows.Forms.RadioButton easyRadioButton;
        private System.Windows.Forms.Label mnemonikLabel;
        private System.Windows.Forms.Button hintButton;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Label lastReviewedDateLabel;
        private System.Windows.Forms.Label rusWordLabel;
        private System.Windows.Forms.Label difficultLabel;
        private System.Windows.Forms.Label themeLabel;
        private System.Windows.Forms.Label partOfSpeechLabel;
    }
}
