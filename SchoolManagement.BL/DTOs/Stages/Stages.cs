using System.ComponentModel.DataAnnotations;


namespace SchoolManagement.BL.DTOs.Stages
{
   public class StageDto
    {
        public byte StageId { get; set; }
        public string Name { get; set; } = null!;
    }

    public class CreateStageDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
    }

    public class UpdateStageDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
    }


}
