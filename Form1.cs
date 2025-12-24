namespace WinFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            const double RATE = 32.1;
            double result, amount;
            string str = "传Θ刽 =";
            amount = Convert.ToDouble(textBox1.Text);

            result = amount * RATE;
            str += result;

            MessageBox.Show(str, "传肂:" + amount, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            const double RATE = 0.22;
            double result, amount;
            string str = "传Θ刽 =";
            amount = Convert.ToDouble(textBox1.Text);result = amount * RATE;

            result = amount * RATE;
            str += result;

            MessageBox.Show(str, "ら刽传肂:" + amount, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
