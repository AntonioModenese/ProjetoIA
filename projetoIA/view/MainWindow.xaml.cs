
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using projetoIA.model;
using projetoIA.services;

namespace projetoIA.view
{
    public partial class MainWindow : Window
    {
        private readonly OllamaService _ollama = new();

        // Histórico mantido somente na memória
        private readonly List<ChatMessage> _historico = new()
        {
            new ChatMessage(
                "system",
                "Você é um assistente de inteligência artificial. " +
                "Responda sempre em português."
            )
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BotaoEnviar_Click(
            object sender,
            RoutedEventArgs e)
        {
            string mensagem = CampoMensagem.Text.Trim();

            if (string.IsNullOrWhiteSpace(mensagem))
                return;

            CampoMensagem.Clear();

            AdicionarMensagemNaTela("Você", mensagem);

            _historico.Add(
                new ChatMessage("user", mensagem)
            );

            BotaoEnviar.IsEnabled = false;

            try
            {
                string resposta = await _ollama.EnviarMensagemAsync(
                    _historico
                );

                _historico.Add(
                    new ChatMessage("assistant", resposta)
                );

                AdicionarMensagemNaTela("Llama", resposta);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao conversar com a IA:\n" + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                BotaoEnviar.IsEnabled = true;
                CampoMensagem.Focus();
            }
        }

        private void AdicionarMensagemNaTela(
            string remetente,
            string mensagem)
        {
            var texto = new TextBlock
            {
                Text = $"{remetente}: {mensagem}",
                TextWrapping = TextWrapping.Wrap,
                FontSize = 15,
                Margin = new Thickness(10),
                Foreground = Brushes.White
            };

            PainelMensagens.Children.Add(texto);

            AreaMensagens.ScrollToEnd();
        }
    }
}
