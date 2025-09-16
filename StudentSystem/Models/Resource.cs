using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem.Models
{

    public enum ResourceType { Video, Presentation, Document, Other }

    public class Resource
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string ResourceType { get; set; }

        public int CourseId { get; set; }


    }
}
    

