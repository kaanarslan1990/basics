namespace basics.Models
{
    public class Repository
    {
        private static readonly List<Course> _courses = new();

        static Repository()
        {
            _courses = new List<Course>
            {
                new Course()
                {
                    Id = 1,
                    Title = "Aspnet core kursu",
                    Description = "Aspnet core 8 ile web uygulamaları geliştirme",
                    Image = "1.jpg",
                    Tags = null,
                    IsActive = true,
                    IsHome = true,
                },
                new Course()
                {
                    Id = 2,
                    Title = "Java kursu",
                    Description = "Java ile web uygulamaları geliştirme",
                    Image = "2.jpg",
                    Tags = new string[] { "Java", "Web", "Backend" },
                    IsActive = true,
                    IsHome = true,
                },
                new Course()
                {
                    Id = 3,
                    Title = "Python kursu",
                    Description = "Python ile web uygulamaları geliştirme",
                    Image = "3.jpg",
                    Tags = new string[] { "Python", "Web", "Backend" },
                    IsActive = true,
                    IsHome = false,
                },
                new Course()
                {
                    Id = 4,
                    Title = "JavaScript kursu",
                    Description = "JavaScript ile web uygulamaları geliştirme",
                    Image = "1.jpg",
                    Tags = new string[] { "JavaScript", "Web", "Frontend" },
                    IsActive = true,
                    IsHome = false,
                },
                new Course()
                {
                    Id = 5,
                    Title = "Angular kursu",
                    Description = "Angular ile web uygulamaları geliştirme",
                    Image = "2.jpg",
                    Tags = new string[] { "TypeScript", "Web", "Frontend" },
                    IsActive = true,
                    IsHome = true,
                },
            };
        }

        public static List<Course> Courses
        {
            get { return _courses; }
        }

        public static Course? GetCourseById(int? id)
        {
            return _courses.FirstOrDefault(c => c.Id == id);
        }
    }
}
