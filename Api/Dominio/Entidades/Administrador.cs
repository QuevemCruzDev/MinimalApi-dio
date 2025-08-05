using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MinimalApi.Dominio.Entidades;
//A STRING DE CONEXO É CONFIGURADA NO APPSETTINGS.JSON
public class Administrador
{
    [Key]//definindo chave  primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] //definindo auto incremento
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Email { get; set; } = default!;

    [Required]
    [StringLength(50)]
    public string Senha { get; set; } = default!;

    [StringLength(10)]
    public string Perfil { get; set; } = default!;
}
