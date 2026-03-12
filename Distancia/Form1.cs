namespace Distancia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Double D, V;
            D=Convert.ToDouble(txtdistancia.Text);
            if (D = 200)
            {
                V = D * 0.50;
                txtdistancia.Text = V.ToString();
                
            }
            else
            {
                V = D * 0.45;
                txtdistancia.Text = V.ToString();
            }
        }
    }
}
