using System.ComponentModel.DataAnnotations;

namespace KingEstoque.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [RegularExpression(@".*\S.*", ErrorMessage = "O nome não pode conter apenas espaços.")]
    [StringLength(150, ErrorMessage = "O nome pode ter no máximo 150 caracteres.")]
    [Display(Name = "Nome")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A descrição pode ter no máximo 1000 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(typeof(decimal), "0.01", "999999999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "O preço deve ser maior que zero.")]
    [Display(Name = "Preço")]
    [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "A quantidade em estoque é obrigatória.")]
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    [Display(Name = "Quantidade em estoque")]
    public int StockQuantity { get; set; }

    [Display(Name = "Ativo")]
    public bool IsActive { get; set; } = true;
}
