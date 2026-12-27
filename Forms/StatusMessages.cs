namespace Luisre4.Forms
{
    public static class StatusMessages
    {
        public const string NomeExecutavel = "Digite o nome do executável do jogo!";
        public static string NaoEstaExecutando(string nome) => $"{nome} não está em execução!";
        public const string ErroAbrirAdmin = "Erro ao abrir. Abra a ferramenta no modo administrador!";
        public const string InjecaoCancelar = "Injeção cancelada!";
        public const string InjecaoAtiva = "Esperando o carregamento de uma fase do jogo para ativar...";
        public const string InjecaoConcluida = "Feito! Se não funcionar, reinicie a fase!";
    }
}
