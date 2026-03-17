namespace ControlHouseholdExpenses.Application.DTOs.Auth
{
    public class UpdateProfileDto
    {
        public string Nome { get; set; } = string.Empty;
        public string SenhaAtual { get; set; } = string.Empty;
        public string NovaSenha { get; set; } = string.Empty;
    }
}