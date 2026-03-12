namespace Dolar_para_Real
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Double R, D, r, d;

            D = Double.Parse(textBox1.Text);
            d = Double.Parse(textBox2.Text);
            R = D * d;
            lbld.Text = R.ToString();
        }
    }
}
