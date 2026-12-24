namespace Luisre4.Forms
{
    public static class StatusMessages
    {
        public const string NomeExecutavel = "Digite o nome do executável do jogo!";
        public static string NaoEstaExecutando(string nome) => $"{nome} não está em execução!";
        public const string ErroAbrirAdmin = "Erro ao abrir. Abra a ferramenta no modo administrador!";
        public const string CancelarSemFuncao = "Cancelar ainda não tem função implementada.";
        public const string InjecaoAtiva = "Injeção ativa. Monitorando combinações...";
        public const string JaInjetando = "A injeção já está ativa.";
    }
}
