using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem.Models
{
    public enum ContentType { Application, Pdf, Zip }

    public class Homework
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string ContentType { get; set; }
        public DateTime SubmissionTime { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

    }
}
    

