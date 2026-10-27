using SnowGoat.web.Models;

namespace SnowGoat.web.Services
{
    public class ResortService
    {
        public Resort GetTestResort()
        {
            return new Resort
            {
                Id = 1,
                Name = "Test Resort",
                Location = "Test Location",
                Description = "Test Description",
                ImageUrl = "https://example.com/image.jpg",
                WebsiteUrl = "https://example.com"
            };
        }
    }
}