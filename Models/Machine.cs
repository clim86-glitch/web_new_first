using System.ComponentModel.DataAnnotations;

namespace AgroTechShop.Models
{
    public class Machine
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название")]
        [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
        public string Name { get; set; }

        [Display(Name = "Описание")]
        [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Display(Name = "Цена")]
        [Range(0, 1000000000, ErrorMessage = "Цена должна быть положительной")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        [Display(Name = "Категория")]
        [StringLength(100, ErrorMessage = "Категория не должна превышать 100 символов")]
        public string Category { get; set; }

        [Display(Name = "Изображение")]
        [StringLength(500, ErrorMessage = "Ссылка не должна превышать 500 символов")]
        public string ImageUrl { get; set; }

        [Display(Name = "В наличии")]
        public bool InStock { get; set; }

        [Required(ErrorMessage = "Год выпуска обязателен")]
        [Display(Name = "Год выпуска")]
        [Range(2000, 2024, ErrorMessage = "Год должен быть между 2000 и 2024")]
        public int Year { get; set; }

        [Display(Name = "Дата добавления")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}