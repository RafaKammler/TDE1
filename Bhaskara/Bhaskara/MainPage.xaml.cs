namespace Bhaskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnCalcular_Clicked(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(EntryA.Text);
            double b = Convert.ToDouble(EntryB.Text);
            double c = Convert.ToDouble(EntryC.Text);

            if (a == 0)
            {
                lbResultado.Text = "Não é equação do 2º grau";
                return;
            }

            double delta = Math.Pow(b, 2) - (4 * a * c);

            if (delta < 0)
            {
                lbResultado.Text = "A equação não possui raízes reais";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                lbResultado.Text = $"x = {x:F2}";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                lbResultado.Text = $"x1 = {x1:F2}\nx2 = {x2:F2}";
            }
        }
    }
}