using System.Security.Authentication.ExtendedProtection;
using System.Windows.Forms;

namespace Kalkulatorv2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string WybranaOpcja = comboBox1.SelectedItem.ToString();

            if (WybranaOpcja == "Kwadrat")
            {
                label1.Visible = false;
                textBox2.Visible = false;
                label2.Visible = true;
                label3.Visible = true;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Image = Image.FromFile(".\\matematyka-122.png");
            }

            if (WybranaOpcja == "Prostok¹t")
            {
                l1.Text = "Bok 1:";
                label1.Text = "Bok2:";
                label1.Visible = true;
                textBox2.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Image = Image.FromFile(".\\images.png");
            }

            if (WybranaOpcja == "Trójk¹t")
            {
                l1.Text = "Podstawa:";
                label1.Text = "Wysokoœæ:";
                label1.Visible = true;
                textBox2.Visible = true;
                label2.Visible = false;
                label3.Visible = false;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Image = Image.FromFile(".\\right-triangle-trigonometry-internal-angle-coseno-png-favpng-XdH5jS1kbjkAUc4UaL0WA9U3B.jpg");
            }

            if (WybranaOpcja == "Ko³o")
            {
                l1.Text = "Promieñ:";
                label1.Visible = false;
                textBox2.Visible = false;
                label2.Visible = true;
                label3.Visible = true;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Image = Image.FromFile(".\\circle.png");
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string WybranaOpcja = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(WybranaOpcja))
            {
                MessageBox.Show("Wybierz figurê!", "Error");
                return;
            }

            double Pole = 0;
            double Obwód = 0;

            bool parsed1 = double.TryParse(textBox1.Text, out double num1);
            bool parsed2 = double.TryParse(textBox2.Text, out double num2);

            switch (WybranaOpcja)
            {
                case "Kwadrat":
                    if (!parsed1)
                    {
                        MessageBox.Show("WprowadŸ poprawn¹ liczbê w pierwszym polu!", "Error");
                        return;
                    }
                    Pole = num1 * num1;
                    Obwód = 4 * num1;
                    break;

                case "Prostok¹t":
                    if (!parsed1 || !parsed2)
                    {
                        MessageBox.Show("WprowadŸ poprawne liczby w obu polach!", "Error");
                        return;
                    }
                    Pole = num1 * num2;
                    Obwód = 2 * num1 + 2 * num2;
                    break;

                case "Trójk¹t":
                    if (!parsed1 || !parsed2)
                    {
                        MessageBox.Show("WprowadŸ poprawne liczby w obu polach!", "Error");
                        return;
                    }
                    Pole = (num1 * num2) / 2;
                    break;

                case "Ko³o":
                    if (!parsed1)
                    {
                        MessageBox.Show("WprowadŸ poprawn¹ liczbê w pierwszym polu!", "Error");
                        return;
                    }
                    Pole = Math.PI * num1 * num1;
                    Obwód = 2 * Math.PI * num1;
                    break;
            }
            l4.Text = $"{Pole}";
            label3.Text = $"{Obwód}";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void l4_Click(object sender, EventArgs e)
        {
            
        }
    }
}

