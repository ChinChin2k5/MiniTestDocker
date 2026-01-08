using System.ComponentModel.DataAnnotations;

namespace MiniTestDocker.Models
{
    public class Food
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = ""; // Tên món (Phở, Bún chả...)
        
        public int Price { get; set; } // Giá tiền
    }
}