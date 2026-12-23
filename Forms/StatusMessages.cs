namespace Luisre4.Forms
{
    public static class StatusMessages
    {
        public const string NomeExecutavel = "Digite o nome do executável do jogo!";
        public static string NaoEstaExecutando(string nome) => $"{nome} não está em execução!";
        public const string ErroAbrirAdmin = "Erro ao abrir. Abra a ferramenta no modo administrador!";
        public const string CondicaoNaoAtendida = "Condição não atendida. Não será feito nada.";
        public const string Injetando = "Injetando valores...";
        public const string InjecaoConcluida = "Injeção concluída!";
        public const string InjecaoFalhou = "Falha na injeção!";
        public const string CancelarSemFuncao = "Cancelar ainda não tem função implementada.";
        public const string EnderecoInvalido = "Endereço inválido!";
    }
}
