namespace Kosty
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        bool isConnected = false;
        bool isWithPerson = false;
        bool isAnimating = false;
        List<string> cubes = new()
        {
            "⚀", "⚁", "⚂", "⚃", "⚄", "⚅"
        };
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                try
                {
                    isWithPerson = textBox1.Text == "1" ? false : true;
                    isConnected = true;
                }
                catch
                {
                    MessageBox.Show("No internet connection available.");
                }
            }
            else
            {
                int num = Convert.ToInt32(textBox1.Text);
                Animte();

                string response = await client.GetStringAsync($"http://localhost:5000/{num}/{isWithPerson}");
                string[] parts = response.Split(":");

                if (!isWithPerson)
                {
                    int winNum = Convert.ToInt32(parts[0]);
                    isAnimating = false;
                    CubeLab.Text = cubes[winNum - 1];
                    MessageBox.Show(parts[1]);
                }
                else
                {
                    int winNum = Convert.ToInt32(parts[0]);
                    int personNum = Convert.ToInt32(parts[1]);
                    isAnimating = false;
                    CubeLab.Text = cubes[winNum - 1];
                    MessageBox.Show($"{parts[2]}, Person num: {personNum}");
                }
            }
        }

        private async void Animte()
        {
            isAnimating = true;
            Random rand = new Random();
            while (isAnimating)
            {
                int index = rand.Next(cubes.Count);
                CubeLab.Text = cubes[index];
                await Task.Delay(100);
            }
        }
    }
}
