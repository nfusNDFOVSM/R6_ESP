namespace EmptyProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadApp();
        }

        private async void LoadApp()
        {
            await Task.Delay(5000);

            lblLoading.Text = "Loaded";
            progressBar1.Visible = false;
        }
    }
}