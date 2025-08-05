using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MinimalApi.Dominio.Entidades;
//A STRING DE CONEXO É CONFIGURADA NO APPSETTINGS.JSON
public class Veiculo
{
    [Key]//definindo chave  primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] //definindo auto incremento
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Nome { get; set; } = default!;

    [Required]
    [StringLength(100)]
    public string Marca { get; set; } = default!;
    [Required]
    public int Ano { get; set; } = default!;
}
