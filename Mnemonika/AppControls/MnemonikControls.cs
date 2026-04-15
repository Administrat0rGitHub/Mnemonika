using Mnemonika.AppModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mnemonika.AppControls
{
    public partial class MnemonikControls : UserControl
    {
        Words _word;
        Users _user = Program.currentUser;
        Auxs _uxs;
        
        public MnemonikControls(Words word)
        {

            InitializeComponent();
            _word = word;
            _uxs = Program.context.Auxs.FirstOrDefault(a => a.IdAux == _word.AuxId);
            ShowMnemonik();
        }


        private void ShowMnemonik()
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
        }
    }
}
