namespace GolfCast_JacksonWilliams_MIST450sec1.Models
{
    public static class SeedData
    {
        public static void Initialize(GolfDbContext context)
        {
            AddCourses(context,


                new GolfCourse
                {
                    Name = "Lakeview Golf Course",
                    Description = "A scenic resort golf course overlooking Cheat Lake.",
                    Location = "Morgantown, WV",
                    CourseType = "Resort",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Mountainview Golf Course",
                    Description = "A resort course featuring rolling fairways and mountain scenery.",
                    Location = "Morgantown, WV",
                    CourseType = "Resort",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "The Pines Country Club",
                    Description = "A private country club featuring an 18-hole golf course.",
                    Location = "Morgantown, WV",
                    CourseType = "Private",
                    Holes = 18,
                    Par = 71
                },
                new GolfCourse
                {
                    Name = "Pikewood National Golf Club",
                    Description = "A private golf club featuring a challenging mountain course.",
                    Location = "Morgantown, WV",
                    CourseType = "Private",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Paradise Lake Golf Course",
                    Description = "A public nine-hole golf course in the Morgantown area.",
                    Location = "Morgantown, WV",
                    CourseType = "Public",
                    Holes = 9,
                    Par = 34
                },
                new GolfCourse
                {
                    Name = "Preston Country Club",
                    Description = "An 18-hole golf course located in nearby Preston County.",
                    Location = "Kingwood, WV",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Fairmont Field Club",
                    Description = "A historic golf course in Marion County.",
                    Location = "Fairmont, WV",
                    CourseType = "Private",
                    Holes = 9,
                    Par = 36
                },
                new GolfCourse
                {
                    Name = "Mountaineer Golf Club",
                    Description = "A golf course located near Morgantown.",
                    Location = "Morgantown, WV",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },


                new GolfCourse
                {
                    Name = "North Park Golf Course",
                    Description = "A public golf course operated by Allegheny County.",
                    Location = "Wexford, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "South Park Golf Course",
                    Description = "A public golf course in South Park.",
                    Location = "Pittsburgh, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Bob O'Connor Golf Course",
                    Description = "A walking golf course located in Schenley Park.",
                    Location = "Pittsburgh, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 67
                },
                new GolfCourse
                {
                    Name = "Quicksilver Golf Club",
                    Description = "A championship golf course west of Pittsburgh.",
                    Location = "Midway, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Grand View Golf Club",
                    Description = "A hillside golf course overlooking the Monongahela River.",
                    Location = "North Braddock, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 70
                },
                new GolfCourse
                {
                    Name = "Meadowink Golf Course",
                    Description = "A golf course featuring bunkers and water hazards.",
                    Location = "Murrysville, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Oakmont Country Club",
                    Description = "A historic championship golf club.",
                    Location = "Oakmont, PA",
                    CourseType = "Private",
                    Holes = 18,
                    Par = 71
                },
                new GolfCourse
                {
                    Name = "Moon Golf Club",
                    Description = "A public golf course near Pittsburgh International Airport.",
                    Location = "Moon Township, PA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 70
                },


                new GolfCourse
                {
                    Name = "East Potomac Blue Course",
                    Description = "An 18-hole course near the Potomac River.",
                    Location = "Washington, DC",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "East Potomac White Course",
                    Description = "A shorter course suitable for recreational golfers.",
                    Location = "Washington, DC",
                    CourseType = "Public",
                    Holes = 9,
                    Par = 33
                },
                new GolfCourse
                {
                    Name = "East Potomac Red Course",
                    Description = "A nine-hole par-three golf course.",
                    Location = "Washington, DC",
                    CourseType = "Public",
                    Holes = 9,
                    Par = 27
                },
                new GolfCourse
                {
                    Name = "Langston Golf Course",
                    Description = "A historic public golf course in Washington DC.",
                    Location = "Washington, DC",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "University of Maryland Golf Course",
                    Description = "A university golf course in College Park.",
                    Location = "College Park, MD",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 71
                },
                new GolfCourse
                {
                    Name = "Congressional Country Club - Blue Course",
                    Description = "A private championship golf course.",
                    Location = "Bethesda, MD",
                    CourseType = "Private",
                    Holes = 18,
                    Par = 72
                },
                new GolfCourse
                {
                    Name = "Falls Road Golf Course",
                    Description = "A public golf course in Montgomery County.",
                    Location = "Potomac, MD",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 70
                },
                new GolfCourse
                {
                    Name = "Greendale Golf Course",
                    Description = "A public golf course in Fairfax County.",
                    Location = "Alexandria, VA",
                    CourseType = "Public",
                    Holes = 18,
                    Par = 70
                }
            );

            context.SaveChanges();
        }

        private static void AddCourses(GolfDbContext context,
            params GolfCourse[] courses)
        {
            foreach (var course in courses)
            {
                if (!context.GolfCourses.Any(g => g.Name == course.Name))
                {
                    context.GolfCourses.Add(course);
                }
            }
        }
    }
}
