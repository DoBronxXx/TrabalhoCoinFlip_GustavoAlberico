namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int i, sorteado, itemIndex = -1;
        // CORREÇÃO: 'cara.png' é o nome mais provável, alterei a extensão.
        string face = "cara.png";

        public MainPage()
        {
            InitializeComponent();
        }

        private async void FlipButton_Clicked(object sender, EventArgs e)
        {
            itemIndex = FacePicker.SelectedIndex;

            if (itemIndex == -1)
            {
                await DisplayAlert("Moeda", "Escolha a Face da Moeda!", "OK");
            }
            else
            {
                // CORREÇÃO: Usando a classe 'Class1'
                Class1 moeda = new Class1();
                face = moeda.Flip();

                await Animate(face);

                // 'itemIndex' é 0 para Cara e 1 para Coroa (baseado no XAML)
                sorteado = moeda.LadoSorteado == "cara" ? 0 : 1;

                if (sorteado == itemIndex)
                {
                    await DisplayAlert("Sorteio", $"PARABÉNS!!! \nDeu {face}! \nVocê GANHOU!", "OK");
                }
                else
                {
                    await DisplayAlert("Sorteio", $"Que PENA!!!\nDeu {face}! \nVocê PERDEU!", "OK");
                }
            }
        }

        private async Task Animate(string face)
        {
            Random giros = new Random();
            for (i = 0; i < giros.Next(1, 10); i++)
            {
                // Note: Os nomes dos arquivos de imagem ('dotnet_bot.png', 'coroa.png', 'cc.png', 'cara.png')
                // devem existir na pasta 'Resources/Images' do seu projeto.

                if (face == "cara")
                {
                    await Task.Delay(100);
                    FaceImage.Source = "dotnet_bot.png";
                    await Task.Delay(100);
                    FaceImage.Source = "coroa.png";
                }
                else
                {
                    await Task.Delay(100);
                    FaceImage.Source = "cc.png";
                    await Task.Delay(100);
                    FaceImage.Source = "cara.png";
                }

                await Task.Delay(100);
                FaceImage.Source = "cc.png";
                await Task.Delay(100);
                FaceImage.Source = $"{face}.png";
            }
        }
    }
}
