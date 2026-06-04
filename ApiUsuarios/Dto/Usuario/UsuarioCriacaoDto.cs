using System.ComponentModel.DataAnnotations;

namespace ApiUsuarios.Dto.Usuario
{
    public class UsuarioCriacaoDto
    {
        // Data Annotations

        [Required(ErrorMessage = "Digite o usuário")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite o Nome")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite o Sobrenome")]
        public string Sobrenome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite o E-mail")]
        public string Email { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        public DateTime DataAlteracao { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Digite a senha")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Digite a confirmção de senha"),
        Compare("Senha", ErrorMessage = "As Senhas não são iguais")]
        public string ConfirmaSenha { get; set; } = string.Empty;
    }
}
