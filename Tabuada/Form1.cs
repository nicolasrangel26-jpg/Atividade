namespace Tabuada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btngerar_Click(object sender, EventArgs e)
        {
            Double A, B, R;
            A = 0;
            B = Convert.ToDouble(txtnumero.Text);
            while (A < 10)
            {
               
                A = A + 1;
                R = A * B;
                lsttabuada.Items.Add(B + "X" + A + "=" + R.ToString()  );
            }

        }
    }
}
