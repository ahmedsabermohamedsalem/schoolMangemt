using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace schoolMangemt
{
    class Instructor
    {
        public Instructor() { }

        public Instructor(int insterctorId, string name = "NameNew", string specializtion = "specializtionnew")
        {
            Name = name;
            Specializtion = specializtion;
            Random rand = new Random();

            InsterctorId = insterctorId == 0 ? rand.Next() : insterctorId;
        }

        public string PrintDetails()
        {
            return $"InsterctorId:{InsterctorId} \t  Name:{Name}\t  Specializtion {Specializtion}   ";
        }

        public int InsterctorId { get; set; }
        public string Name { get; set; }
        public string Specializtion { get; set; }
    }

    class Course
    {
        public Course(int courseId = 0, string title = "newTitle", Instructor instructor = null)
        {
            Random rand = new Random();

            CourseId = courseId == 0 ? rand.Next() : courseId;
            Title = title;
            Instructor = instructor ?? new Instructor();
        }

        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public string PrintDetails()
        {
            return $"courseId:{this.CourseId}\t title {this.Title}\t Instructor {this.Instructor.PrintDetails()}  ";
        }

        class Student
        {
            public int StudentId { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public List<Course> courses = new List<Course>();

            public Student(int studentid = 0, string name = "newstudent", int age = 18, List<Course> courses = null)
            {
                Random rand = new Random();

                StudentId = studentid == 0 ? rand.Next() : studentid;
                Name = name;
                Age = age;
                this.courses = courses ?? new List<Course>();

                if (courses == null)
                    this.courses.Add(new Course());
            }

            public string PrintDetails()
            {
                string c = "";
                for (int i = 0; i < this.courses.Count; i++)
                {
                    c += courses[i].PrintDetails();
                    c += "\n";
                }

                return $" studentid {this.StudentId} \t studentname{this.Name} Age:{Age}\n  cource \n {c}   ";
            }
        }

        class SAtudentManger
        {
            List<Student> Students = new List<Student>();
            List<Course> Courses = new List<Course>();
            public List<Instructor> instructors = new List<Instructor>();

            public bool AddStudent(Student newStudent)
            {
                if (newStudent != null && findstudent(newStudent.StudentId) == null)
                {
                    Students.Add(newStudent);
                    return true;
                }
                return false;
            }

            public bool AddCourse(Course newCourse)
            {
                if (newCourse != null && findCourse(newCourse.CourseId) == null)
                {
                    Courses.Add(newCourse);
                    return true;
                }
                return false;
            }

            public bool AddInstructor(Instructor newInstructor)
            {
                if (newInstructor != null && findInstructor(newInstructor.InsterctorId) == null)
                {
                    instructors.Add(newInstructor);
                    return true;
                }
                return false;
            }

            public Student findstudent(int id)
            {
                foreach (var S in Students)
                {
                    if (S.StudentId == id) return S;
                }
                return null;
            }

            public Course findCourse(int id)
            {
                foreach (var c in Courses)
                {
                    if (c.CourseId == id) return c;
                }
                return null;
            }

            public Instructor findInstructor(int id)
            {
                foreach (var i in instructors)
                {
                    if (i.InsterctorId == id) return i;
                }
                return null;
            }

            public bool Enrollstudentincourse(int studentid, int courceid)
            {
                Student s = findstudent(studentid);

                foreach (var c in s.courses)
                {
                    c.CourseId = courceid;
                    return false;
                }
                return true;
            }



                public Student findstudentbyidorname(string search)
            {
                foreach (var s in Students)
                {
                    if (s.StudentId.ToString() == search || s.Name == search)
                        return s;
                }
                return null;
            }
            public Course findcourexsidortitile(string search)
            {
                foreach (var c in Courses)
                {
                    if (c.CourseId.ToString() == search || c.Title == search)
                        return c;
                }
                return null;
            }

            public string showstudent()
            {
                string r = "";
                foreach (var s in Students)
                {
                    r += s.PrintDetails();
                    r += "\n";
                }
                return r;
            }

            public string showinstrctor()
            {
                string r = "";
                foreach (var s in instructors)
                {
                    r += s.PrintDetails();
                    r += "\n";
                }
                return r;
            }

            public string showcources()
            {
                string r = "";
                foreach (var s in Courses)
                {
                    r += s.PrintDetails();
                    r += "\n";
                }
                return r;
            }

            static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");

                SAtudentManger m1 = new SAtudentManger();

                int chooe;

                do
                {
                    Console.WriteLine("1-addStudent");
                    Console.WriteLine("2-addInstructor");
                    Console.WriteLine("3-addcources");
                    Console.WriteLine("4-enroll student in couurecs ");
                    Console.WriteLine("5-showstudent");
                    Console.WriteLine("6-show courses");


                    Console.WriteLine("7-showinstructor");
                    Console.WriteLine("8-findstudent name or id ");
                    Console.WriteLine("9-find courecs");
                    Console.WriteLine("10-exit");

                    chooe = Convert.ToInt32(Console.ReadLine());

                    switch (chooe)
                    {
                        case 1:
                            Console.WriteLine("enter studentid");
                            int id = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("enter name ");
                            string name = Console.ReadLine();

                            Console.WriteLine("enter studentAge");
                            int Age = Convert.ToInt32(Console.ReadLine());

                            Student s1 = new Student(id, name, Age);
                            Console.WriteLine($"add {m1.AddStudent(s1)}");
                            break;

                        case 2:
                            Console.WriteLine("enter instructorid");
                            int instructorid = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("enter instructorname ");
                            string instructorname = Console.ReadLine();

                            Console.WriteLine("enter splizitionname");
                            string splizition = Console.ReadLine();

                            Instructor i1 = new Instructor(instructorid, instructorname, splizition);
                            Console.WriteLine($"add {m1.AddInstructor(i1)}");


                            break;

                        case 3:
                            Console.WriteLine(" entercourecsid ");
                            int courceid = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("enter title ");
                            string title = Console.ReadLine();

                            Console.WriteLine("enter instructorid");
                            int instructorid1 = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("enter instructorname ");
                            string instructorname1 = Console.ReadLine();

                            Console.WriteLine("enter splizitionname");
                            string splizition1 = Console.ReadLine();
                            Instructor i2 = new Instructor(instructorid1, instructorname1, splizition1);
                            m1.AddInstructor(i2);

                            Course c = new Course(courceid, title, i2);
                            Console.WriteLine($"add {m1.AddCourse(c)}");


                            break;


                        ///////////////////
                        ///
                        case 4:
                            Console.WriteLine("enterthe number studentid ");
                            int sid = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("enterthe number courcesid ");
                            int cid = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine($"ADD   {m1.Enrollstudentincourse(sid, cid)}");
                            break;







                        case 5:
                            Console.WriteLine(m1.showstudent());
                            break;

                        case 6:
                            Console.WriteLine(m1.showcources());
                            break;

                        case 7:
                            Console.WriteLine(m1.showinstrctor());
                            break;

                        case 8:

                            Console.WriteLine("enter  id or name student ");
                            string search = Console.ReadLine();

                            Console.WriteLine($"  {m1.findstudentbyidorname(search).PrintDetails()}");
                           


                            break;

                        case 9:

                            Console.WriteLine("enter  id or name coures  ");
                          search = Console.ReadLine();

                            Console.WriteLine($"  {m1.findstudentbyidorname(search).PrintDetails()}");



                            break;
                    }
                    } while (chooe != 10);
            }
        }
    }
}