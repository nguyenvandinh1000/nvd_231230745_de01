using System.ComponentModel.DataAnnotations;

namespace nvd_231230745_de01.Models
{
    public class NvdComputer
    {
        
        [Key]
        public int NvdComId { get; set; }

        [Required]
        [Display(Name = "Tên máy tính")]
        public string NvdComName { get; set; }

        [Display(Name = "Giá bán")]
        public double NvdComPrice { get; set; }

        [Display(Name = "Hình ảnh")]
        public string NvdComImage { get; set; }

        [Display(Name = "Trạng thái")]
        public bool NvdComStatus { get; set; }
    }
}

