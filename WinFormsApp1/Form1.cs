namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Double F, C, R;
            C = Convert.ToDouble(txtcelcius.Text);
            F = (C * 9 / 5) + 32;
            lblresultado.Text = F.ToString();
        }
    }
}
