using System;
using System.Text;
namespace WordGuessApplication
{
    public partial class frmGuessWord : Form
    {
        StringBuilder wordA = new StringBuilder();
       private String word = "string";
        public frmGuessWord()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            wordA.Append(textBox1.Text.ToLower().Trim());
            if (wordA.Equals(word))
            {
                label1.Text = word;
                MessageBox.Show("Correct Guess");
            }
            else
            {
                MessageBox.Show("Wrong Guess");
                listBox1.Items.Add(wordA.ToString());                
                wordA.Clear();
            }
            
        }
    }
}
