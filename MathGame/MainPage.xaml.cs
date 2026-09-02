namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iAcertouCount = 0;
        int iErrouCount = 0;
        int iPontos = 0;
        int iQuestao = 0;
        int iLimite = 10;
        int iPontosBase = 10;
        int iTempo = 30;

        bool bRespondido = false;

        CancellationTokenSource? timerToken;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btIniciar_Clicked(object? sender, EventArgs e)
        {
            if (!cbAdicao.IsChecked &&
                !cbSubtracao.IsChecked &&
                !cbMultiplicacao.IsChecked &&
                !cbDivisao.IsChecked)
            {
                await DisplayAlertAsync("ERRO", "Selecione pelo menos uma operação!", "OK");
                return;
            }

            switch (pkDificuldade.SelectedIndex)
            {
                case 0:
                    iLimite = 10;
                    iPontosBase = 10;
                    break;

                case 1:
                    iLimite = 50;
                    iPontosBase = 20;
                    break;

                case 2:
                    iLimite = 100;
                    iPontosBase = 30;
                    break;
            }

            iAcertouCount = 0;
            iErrouCount = 0;
            iPontos = 0;
            iQuestao = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontos.Text = "Pontos: 0";

            areaConfiguracao.IsVisible = false;
            areaJogo.IsVisible = true;

            GerarJogo();
        }

        private async void btOK_Clicked(object? sender, EventArgs e)
        {
            if (bRespondido)
                return;

            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch
            {
                await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            bRespondido = true;
            timerToken?.Cancel();

            if (fResult == fR)
            {
                iAcertouCount++;

                iPontos = iPontos + iPontosBase + iTempo;

                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                lbPontos.Text = $"Pontos: {iPontos}";

                imR.Source = "win.png";
            }
            else
            {
                iErrouCount++;

                lbErrou.Text = $"Erros: {iErrouCount}";

                imR.Source = "loose.png";
            }

            await Task.Delay(2000);

            imR.Source = "question.png";

            if (iQuestao == 10)
            {
                await FinalizarJogo();
            }
            else
            {
                GerarJogo();
            }
        }

        public void GerarJogo()
        {
            iQuestao++;

            lbQuestao.Text = $"Questão: {iQuestao}/10";
            pbProgresso.Progress = iQuestao / 10.0;

            List<int> operacoes = new List<int>();

            if (cbAdicao.IsChecked)
                operacoes.Add(1);

            if (cbSubtracao.IsChecked)
                operacoes.Add(2);

            if (cbMultiplicacao.IsChecked)
                operacoes.Add(3);

            if (cbDivisao.IsChecked)
                operacoes.Add(4);

            iLB2 = operacoes[rand.Next(operacoes.Count)];

            iLB1 = rand.Next(1, iLimite + 1);
            iLB3 = rand.Next(1, iLimite + 1);

            switch (iLB2)
            {
                case 1:
                    fR = iLB1 + iLB3;
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = iLB1 - iLB3;
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = iLB1 * iLB3;
                    lb2.Text = "*";
                    break;

                case 4:
                    do
                    {
                        iLB1 = rand.Next(1, iLimite + 1);
                        iLB3 = rand.Next(1, iLimite + 1);
                    }
                    while (iLB1 % iLB3 != 0);

                    fR = iLB1 / iLB3;
                    lb2.Text = "÷";
                    break;
            }

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";

            bRespondido = false;

            timerToken?.Cancel();
            timerToken = new CancellationTokenSource();

            IniciarTimer(timerToken.Token);
        }

        private async void IniciarTimer(CancellationToken token)
        {
            iTempo = 30;

            while (iTempo >= 0 && !bRespondido)
            {
                lbTempo.Text = $"Tempo: {iTempo} segundos";
                pbTempo.Progress = iTempo / 30.0;

                if (iTempo <= 10)
                {
                    pbTempo.ProgressColor = Colors.Red;
                }
                else if (iTempo <= 20)
                {
                    pbTempo.ProgressColor = Colors.Orange;
                }
                else
                {
                    pbTempo.ProgressColor = Colors.Green;
                }

                if (iTempo == 0)
                    break;

                try
                {
                    await Task.Delay(1000, token);
                }
                catch
                {
                    return;
                }

                iTempo--;
            }

            if (!bRespondido && iTempo == 0)
            {
                bRespondido = true;

                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";

                imR.Source = "loose.png";

                await Task.Delay(2000);

                imR.Source = "question.png";

                if (iQuestao == 10)
                {
                    await FinalizarJogo();
                }
                else
                {
                    GerarJogo();
                }
            }
        }

        private async Task FinalizarJogo()
        {
            timerToken?.Cancel();

            string classificacao;

            if (iAcertouCount >= 8)
            {
                classificacao = "Excelente";
            }
            else if (iAcertouCount >= 6)
            {
                classificacao = "Bom";
            }
            else if (iAcertouCount >= 4)
            {
                classificacao = "Regular";
            }
            else
            {
                classificacao = "Precisa praticar";
            }

            await DisplayAlertAsync(
                "Fim de Jogo",
                $"Acertos: {iAcertouCount}\nErros: {iErrouCount}\nPontos: {iPontos}\nClassificação: {classificacao}",
                "OK");

            areaJogo.IsVisible = false;
            areaConfiguracao.IsVisible = true;

            btIniciar.Text = "Jogar Novamente";
        }

        private void txR_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue))
                return;

            string texto = "";

            foreach (char c in e.NewTextValue)
            {
                if (char.IsDigit(c))
                {
                    texto += c;
                }
                else if (c == '-' && texto.Length == 0)
                {
                    texto += c;
                }
            }

            if (texto != e.NewTextValue)
            {
                txR.Text = texto;
            }
        }
    }
}