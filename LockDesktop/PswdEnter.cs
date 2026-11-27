using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LockDesktop
{
    public partial class PswdEnter : Form
    {
        private const string SecretWord = "iop";
        private Timer _timer=new Timer();

        public PswdEnter()
        {
            InitializeComponent();

            Load += new EventHandler(PswdEnter_Load);
        }

        void PswdEnter_Load(object sender, EventArgs e)
        {
            ActiveControl = textBox1;
            textBox1.Text = string.Empty;
            label1.Text = SecretWord;

            _timer.Enabled = true;
            _timer.Interval = 12000;
            _timer.Start();
            _timer.Tick += new EventHandler(_timer_Tick);
        }

        void _timer_Tick(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if(SecretWordOk())
                this.Close();
            else 
                this.DialogResult=DialogResult.Cancel;
        }

        private bool SecretWordOk()
        {
            return (textBox1.Text == SecretWord);

        }
    }
}
