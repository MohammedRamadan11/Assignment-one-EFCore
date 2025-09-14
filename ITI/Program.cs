using ITI.Models;

namespace ITI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITIDbContext dbContext = new ITIDbContext();
          
         

            #region Department

            #region Insert
            //Department D01 = new Department() { Name = "D01" ,HiringDate = DateTime.Now };
            //Department D02 = new Department() { Name = "D02", HiringDate = DateTime.Now };
            #endregion

            #region Select

            //var department = (from D in dbContext.Set<Department>()
            //                  where D.Id == 20
            //                  select D).FirstOrDefault();
            ////Console.WriteLine(department?.Name ?? "NA");
            #endregion


            #region Students
            #region Insert
            Student S01 = new Student() { FName = "Doaa", LName = "Elfawal", Age = 24 };
            Student S02 = new Student() { FName = "Mohamed", LName = "Gamal", Age = 27, Address = "Nasr City" };
            #endregion

            #region Select
            //var student = (from S in dbContext.students
            //               where S.Id == 2
            //               select S).FirstOrDefault();

            //Console.WriteLine(student?.FName ?? "NA"); 
            #endregion

            #region Topic
            #region Insert
            //Topic T01 = new Topic() { Name = "Binding" };
            //Topic T02 = new Topic() { Name = "L2E" };

            #endregion

            #region Courses
            #region Insert
            //Course Crs01 = new Course() { Name = "C#", Duration = 5 , TopicId = 1};
            //Course Crs02 = new Course() { Name = "LINQ", Duration = 2 , TopicId = 1 };

            #endregion


            #region Select

            //var course = (from Crs in dbContext.Courses
            //              where Crs.Id == 2
            //              select Crs).FirstOrDefault();

            ////Console.WriteLine(course?.Name ?? "NA");
        
            #endregion
          
        }
    }
}


