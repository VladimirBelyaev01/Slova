using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Slova
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private List<string> words = new List<string>
        {
            "программирование", "компьютер", "алгоритм", "переменная",
            "функция", "цикл", "условие", "список", "строка", "число"
        };

        private int verniy = 0;
        private int nevern = 0;

        public Form1()
        {
            InitializeComponent();
            label2.Text = words[random.Next(words.Count)];
            textBox.KeyDown += textBox_KeyDown;
        }

        private void textBox_KeyDown(object otpravitel, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox.Text.ToLower() == label2.Text.ToLower())
                    verniy++;
                else
                    nevern++;

                labelPr.Text = $"Правильных слов: {verniy}";
                labelNepr.Text = $"Неправильных слов: {nevern}";

                label2.Text = words[random.Next(words.Count)];
                textBox.Clear();
            }
        }

        private void button1_Click(object otpravitel, EventArgs e)
        {
            verniy = 0;
            nevern = 0;
            label2.Text = words[random.Next(words.Count)];
            textBox.Clear();
            labelPr.Text = "Правильных слов: 0";
            labelNepr.Text = "Неправильных слов: 0";
        }

        private void labelinst_Click(object otpravitel, EventArgs e) { }
        private void textBox_TextChanged(object otpravitel, EventArgs e) { }
        private void labelPr_Click(object otpravitel, EventArgs e) { }
        private void labelNepr_Click(object otpravitel, EventArgs e) { }
        private void label2_Click(object otpravitel, EventArgs e) { }
    }
}