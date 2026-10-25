using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SnowGoat.web.Models
{
    public class Resort
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string WebsiteUrl { get; set; }

        //To-Do: Add more properties as needed, such as objects: ski conditions, lift information
    }

    public class ResortList
    {
        public List<Resort> Resorts { get; set; }
    }
}