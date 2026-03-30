using System;
using System.Windows.Forms;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[] arr = textBox1.Text
                .Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            int sameStringsCount = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                        sameStringsCount++;
                }
            }

            int n;
            if (!int.TryParse(textBox2.Text, out n) || n <= 0)
            {
                MessageBox.Show("Введи правильне число n");
                return;
            }

            int sameStartCount = 0;

            foreach (string s in arr)
            {
                if (s.Length >= n)
                {
                    bool ok = true;

                    for (int i = 1; i < n; i++)
                    {
                        if (s[i] != s[0])
                        {
                            ok = false;
                            break;
                        }
                    }

                    if (ok)
                        sameStartCount++;
                }
            }

            label1.Text = "Однакових рядків: " + sameStringsCount +
                          "\nПочинаються з n однакових символів: " + sameStartCount;
        }
    }
}