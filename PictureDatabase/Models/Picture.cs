using System.ComponentModel.DataAnnotations.Schema;

namespace PictureDatabase.Models
{
    public partial class Picture
    {
        [NotMapped] public IFormFile PostedFile { get; set; }
    }
}
