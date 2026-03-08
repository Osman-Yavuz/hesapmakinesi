namespace hesapmakinesi
{
    public partial class Form1 : Form
    {

        private char _islem;
        private bool _ekrantemizlenecekmi;
        private int _ilksayi;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }

            if (label1.Text == "0") label1.Text = "";
            label1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            if (_ekrantemizlenecekmi)
            {
                label1.Text = "";
                _ekrantemizlenecekmi = false;
            }
            if (label1.Text == "0") label1.Text = "";
            label1.Text += "0";
        }

        private void toplama_Click(object sender, EventArgs e)
        {
            _islem = '+';
            _ekrantemizlenecekmi = true;
            _ilksayi = Convert.ToInt32(label1.Text);
        }

        private void esittir_Click(object sender, EventArgs e)
        {

        }
    }
}
