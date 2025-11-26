namespace ATM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int starting = 0;
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 10;   
            MyProgress.Minimum = 0;
            MyProgress.Maximum = 100;  
            MyProgress.Value = 1;      
            PercentageLbl.Text = "1%";
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (MyProgress.Value < MyProgress.Maximum)
            {
                MyProgress.Value += 1;      
                PercentageLbl.Text = MyProgress.Value + "%";
            }
            else
            {
                timer1.Stop();
                Login log = new Login();
                log.Show();
                this.Hide();
            }
        }

    }
}
