using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo.Models;
public class Course
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Duration { get; set; }
    public string? Description { get; set; }

   
    public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
    public ICollection<Course_inst> course_Insts { get; set; } = new HashSet<Course_inst>();

   
    public int? TopicId { get; set; } 
    public Topic Topic { get; set; }    



}
