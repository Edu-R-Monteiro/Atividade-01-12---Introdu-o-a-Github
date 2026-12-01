namespace SistemaMecanica_ERM
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // Verificação se o campo txtNome está vazio
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                // Mensagem de aviso ao usuário
                MessageBox.Show("Preencha o Nome!", "Alerta");

                // Limpar os campos
                txtLogin.Clear();

                // Focar no erro
                txtLogin.Focus();

                // Parar a execução do código
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                // Mensagem de aviso ao usuário
                MessageBox.Show("Preencha a Senha", "Alerta");

                // Limpar os campos
                txtSenha.Clear();

                // Focar no erro
                txtSenha.Focus();

                // Parar a execução do código
                return;
            }

            else
            {
                //Compara o conteúdo dos campos
                if (txtLogin.Text == "Jailson" && txtSenha.Text == "Mendes")
                {
                    // Esconder a tela de login
                    this.Hide();

                    // Instanciar a tela principal passando o nome
                    telainicial dashboard = new telainicial();
                    dashboard.Show();
                }

                else
                {
                    MessageBox.Show("Login ou Senha Inválidos", "Alerta");
                }
            }
        }
    }
}
