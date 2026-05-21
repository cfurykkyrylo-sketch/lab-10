using System;
using System.Drawing;
using System.Windows.Forms;

namespace labka_10_opam
{
    public partial class Form1 : Form
    {
        private Random _random = new Random();

        public Form1()
        {
            InitializeComponent();

            this.Text = "Лабораторна 10 - Кирило Фурик, КН-21";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();

            int count = _random.Next(5, 21);

            int x = 10;
            int y = 10;

            for (int i = 0; i < count; i++)
            {
                int type = _random.Next(4);

                Control newControl = null;

                if (type == 0)
                {
                    newControl = new Button();
                    (newControl as Button).Text = "Кнопка";
                }
                else if (type == 1)
                {
                    newControl = new TextBox();
                    (newControl as TextBox).Text = "Текст";
                }
                else if (type == 2)
                {
                    newControl = new CheckBox();
                    (newControl as CheckBox).Text = "Прапорець";
                }
                else if (type == 3)
                {
                    newControl = new Label();
                    (newControl as Label).Text = "Мітка";
                }

                newControl.Location = new Point(x, y);
                newControl.Size = new Size(90, 25);

                x += 100;
                if (x > panel1.Width - 100)
                {
                    x = 10;
                    y += 35;
                }

                newControl.Parent = panel1;
            }

            int btnCount = 0, txtCount = 0, chkCount = 0, lblCount = 0;

            foreach (Control c in panel1.Controls)
            {
                if (c is Button) btnCount++;
                else if (c is TextBox) txtCount++;
                else if (c is CheckBox) chkCount++;
                else if (c is Label) lblCount++;
            }

            lblStats.Text = $"Всього елементів: {count}\n" +
                            $"Кнопок: {btnCount} | Полів вводу: {txtCount} | Прапорців: {chkCount} | Міток: {lblCount}";
        }
    }
}