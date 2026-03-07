
namespace NotesApp
{
    public partial class MainPage : ContentPage
    {
        //string caminho = Path.Combine(FileSystem.AppDataDirectory, "arquivo.txt") ;
        
        //Caminho da pasta dos arquivos
        string caminho =  FileSystem.AppDataDirectory;
        //Nome do arquivo
        string arquivo = "arquivo.txt";

        public MainPage()
        {
            //COmando no .net MAUI que inicializa os componentes
           InitializeComponent();

            //Criar uma variável para guardar
            //o conteúdo do arquivo.
            // Ler o arquivo se ele existir
            if (File.Exists( (Path.Combine(caminho, arquivo) ) ) ){
                string conteudo = File.ReadAllText(Path.Combine(caminho, arquivo));
                ArquivoEditor.Text = conteudo;
            }
        }

        private void GravarButton_Clicked(object sender, EventArgs e)
        {
            //Texto representa o conteúdo do componente ArquivoEditor
            string texto = ArquivoEditor.Text;
            File.WriteAllText(Path.Combine(caminho,arquivo), texto);
            ArquivoEditor.Text = "";
        }

        private void LimparButton_Clicked(object sender, EventArgs e)
        {
            ArquivoEditor.Text = "";
        }

        private void LerButton_Clicked(object sender, EventArgs e)
        {
            //Lógica de ler o arquivo foi movida para o construtor.
        }

        private void DeletarButton_Clicked(object sender, EventArgs e)
        {
            File.Delete(Path.Combine(caminho, arquivo));
        }
    }
}
