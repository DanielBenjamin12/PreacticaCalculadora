namespace PreacticaCalculadora
{
    public partial class Form1 : Form
    {

        double primero;
        double segundo;
        string operador;

        public Form1()
        {
            InitializeComponent();
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button24_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button20_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "1";
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "0";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "9";
        }

        private void BTNpunto_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + ".";
        }

        private void BTNnum7_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "7";
        }

        private void BTNnum8_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "8";
        }

        private void BTNnum4_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "4";
        }

        private void BTNnum5_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "5";
        }

        private void BTNnum6_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "6";
        }

        private void BTNnum2_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "2";
        }

        private void BTNnum3_Click(object sender, EventArgs e)
        {
            TBX.Text = TBX.Text + "3";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BTNsuma_Click(object sender, EventArgs e)
        {
            operador = "+";
            primero = Convert.ToDouble(TBX.Text);
            TBX.Clear();
        }

        private void BTNresta_Click(object sender, EventArgs e)
        {
            operador = "-";
            primero = Convert.ToDouble(TBX.Text);
            TBX.Clear();
        }

        private void BTNMultiplicar_Click(object sender, EventArgs e)
        {
            operador = "*";
            primero = Convert.ToDouble(TBX.Text);
            TBX.Clear();
        }

        private void BTNdividir_Click(object sender, EventArgs e)
        {
            operador = "/";
            primero = Convert.ToDouble(TBX.Text);
            TBX.Clear();
        }
    }
}
