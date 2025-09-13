using EFCoreDemo.Models;

namespace EFCoreDemo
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

            //Console.WriteLine(dbContext.Entry(D01).State); // Detached

            //dbContext.Set<Department>().Add(D01);
            //dbContext.Set<Department>().Add(D02);

            //Console.WriteLine(dbContext.Entry(D01).State); // Added

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(D01).State); // Unchanged
            #endregion

            #region Select

            //var department = (from D in dbContext.Set<Department>()
            //                  where D.Id == 20
            //                  select D).FirstOrDefault();
            ////Console.WriteLine(department?.Name ?? "NA");
            #endregion

            #region Update

            //department.Name = "Test";
            //dbContext.SaveChanges();

            #endregion

            #region Delete

            //dbContext.Remove(department);
            //dbContext.SaveChanges();
            #endregion

            #endregion

            #region Students
            #region Insert
            Student S01 = new Student() { FName = "Doaa", LName = "Elfawal", Age = 24 };
            Student S02 = new Student() { FName = "Mohamed", LName = "Gamal", Age = 27, Address = "Nasr City" };

            Console.WriteLine(dbContext.Entry(S01).State); // Detached

            dbContext.students.Add(S01);
            dbContext.students.Add(S02);

            Console.WriteLine(dbContext.Entry(S01).State); // Added

            dbContext.SaveChanges();

            Console.WriteLine(dbContext.Entry(S01).State); // Unchanged 
            #endregion

            #region Select
            //var student = (from S in dbContext.students
            //               where S.Id == 2
            //               select S).FirstOrDefault();

            //Console.WriteLine(student?.FName ?? "NA"); 
            #endregion

            #region Update
            //Console.WriteLine(dbContext.Entry(student).State); // Unchanged

            //student.FName = "Dina";

            //Console.WriteLine(dbContext.Entry(student).State); // Modified

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(student).State); // Unchanged 
            #endregion

            #region Delete
            //Console.WriteLine(dbContext.Entry(student).State); // Unchanged

            //dbContext.Remove(student);

            //Console.WriteLine(dbContext.Entry(student).State); // Deleted

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(student).State); // Detached 
            #endregion
            #endregion

            #region Topic
            #region Insert
            //Topic T01 = new Topic() { Name = "Binding" };
            //Topic T02 = new Topic() { Name = "L2E" };


            //Console.WriteLine(dbContext.Entry(T01).State); // Detached

            //dbContext.Add(T01);
            //dbContext.Add(T02);

            //Console.WriteLine(dbContext.Entry(T01).State); // Added

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(T01).State); // Unchanged 
            #endregion

            #region Select

            //var topic = (from T in dbContext.Topic
            //             where T.Id == 2
            //             select T).FirstOrDefault();
            //Console.WriteLine(topic?.Name ?? "NA");
            #endregion

            #region Update

            //Console.WriteLine(dbContext.Entry(topic).State); // Unchanged

            //topic.Name = "Test";

            //Console.WriteLine(dbContext.Entry(topic).State); // Modified

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(topic).State); // Unchanged

            #endregion

            #region Delete

            //Console.WriteLine(dbContext.Entry(topic).State); // Unchanged

            //dbContext.Remove(topic);

            //Console.WriteLine(dbContext.Entry(topic).State); // Deleted

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(topic).State); // Detached
            #endregion
            #endregion

            #region Courses
            #region Insert
            //Course Crs01 = new Course() { Name = "C#", Duration = 5 , TopicId = 1};
            //Course Crs02 = new Course() { Name = "LINQ", Duration = 2 , TopicId = 1 };


            //Console.WriteLine(dbContext.Entry(Crs01).State); // Detached

            //dbContext.Add(Crs01);
            //dbContext.Add(Crs02);

            //Console.WriteLine(dbContext.Entry(Crs01).State); // Added

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(Crs01).State); // Unchanged

            #endregion


            #region Select

            //var course = (from Crs in dbContext.Courses
            //              where Crs.Id == 2
            //              select Crs).FirstOrDefault();

            ////Console.WriteLine(course?.Name ?? "NA");
            #endregion

            #region Update
            //Console.WriteLine(dbContext.Entry(course).State); // Unchanged

            //course.Name = "OOP";

            //Console.WriteLine(dbContext.Entry(course).State); // Modified

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(course).State); // Unchanged
            #endregion

            #region Delete
            //Console.WriteLine(dbContext.Entry(course).State); // Unchanged

            //dbContext.Remove(course);

            //Console.WriteLine(dbContext.Entry(course).State); // Deleted

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry(course).State); // Detached

            #endregion
            #endregion

            #region Student_Course

          


            #endregion
          


        }
    }
}
