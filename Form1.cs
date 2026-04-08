namespace CalculadoraIMC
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

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            try
            {
                //coletar dos dados dods camapos de texto
                double peso = double.Parse(txtPeso.Text);
                double altura = double.Parse(txtAltura.Text);

                //calcular o imc
                double imc = peso / Math.Pow(altura / 100.0, 2);

                //classificação
                string classificacao = "";

                MessageBox.Show($"{imc}");

                if (imc < 18.5)
                {
                    classificacao = "Abaixo do peso";
                }
                else if (imc >= 18.5 && imc < 25)
                {
                    classificacao = "Peso normal";
                }
                else if (imc >= 25 && imc < 30)
                {
                    classificacao = "Sobrepeso";
                }
                else
                {
                    classificacao = "Obesidade";
                }

                //exibir o resultado
                lblResultado.Text = $"IMC: {imc:F2} - {classificacao}";
            }
            catch (Exception)
            {
                MessageBox.Show("Por favor, insira valores válidos para peso e altura.", "Erro de F");
            }
        }
    }
}
