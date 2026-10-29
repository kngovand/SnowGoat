using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace SnowGoat.web.Models
{
    [Table("Resorts")]
    public class Resort
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = string.Empty;

        [Column("Location")]
        public string Location { get; set; } = string.Empty;

        [Column("Description")]
        public string Description { get; set; } = string.Empty;

        [Column("ImageUrl")]
        public string? ImageUrl { get; set; }
        
        [Column("WebsiteUrl")]
        public string? WebsiteUrl { get; set; }
    }
}