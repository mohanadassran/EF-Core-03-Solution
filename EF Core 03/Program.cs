using EF_Core_03.Context;
using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace EF_Core_03
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using ApplicationDbContext dbContext = new ApplicationDbContext();

            #region Data Seeding
            await SeedStudentsAndEnrollmentsAsync(dbContext);
            #endregion

            #region Create
            int newInstructorId = await AddInstructorAsync(dbContext, "Mona Tarek", "mona.t@platform.com", "Cloud Engineer");
            await AddCourseAsync(dbContext, "Docker Essentials", 450m, CourseLevel.Beginner, newInstructorId, 4);
            await AddThreeStudentsAsync(dbContext);
            await EnrollStudentAsync(dbContext, studentId: 1, courseId: 4);
            await EnrollStudentAsync(dbContext, studentId: 1, courseId: 5); // غير منشور -> هيرفضه
            #endregion

            #region Read
            await FindCourseAsync(dbContext, 1, "C# Basics");
            await FindCourseAsync(dbContext, 999, "Not Exist");
            await FilterCoursesAsync(dbContext, 300m, 800m);
            await PrintCategoriesAsync(dbContext, parentId: 1);
            await CourseRosterAsync(dbContext, courseId: 1);
            #endregion

            #region Update
            await ChangeCoursePriceAsync(dbContext, courseId: 1, newPrice: 550m);
            await UpdateProgressAsync(dbContext, studentId: 1, courseId: 2, newProgress: 100);
            await UpdateProgressAsync(dbContext, studentId: 1, courseId: 2, newProgress: 150); 
            await PublishCourseAsync(dbContext, courseId: 5);
            #endregion

            #region Delete
            await UnenrollStudentAsync(dbContext, studentId: 1, courseId: 4);
            await DeleteCategoryWithExceptionThenSafeAsync(dbContext, categoryId: 1); 
            await DeleteCourseWithEnrollmentsAsync(dbContext, courseId: 3);
            #endregion

            #region Bulk Operations
            await BulkPriceRaiseAsync(dbContext, CourseLevel.Advanced);
            await BulkDeleteDroppedEnrollmentsAsync(dbContext);
            #endregion
        }

        #region Seeding Method
        static async Task SeedStudentsAndEnrollmentsAsync(ApplicationDbContext dbContext)
        {
            if (!await dbContext.Students.AnyAsync())
            {
                List<Students> students =
                [
                    new Students { FullName = "Youssef Adel", Email = "youssef@mail.com", DateOfBirth = new DateTime(2002, 5, 12) },
                    new Students { FullName = "Mona Samir", Email = "mona@mail.com", DateOfBirth = new DateTime(2001, 8, 20) },
                    new Students { FullName = "Karim Tarek", Email = "karim@mail.com", DateOfBirth = new DateTime(2003, 1, 5) },
                    new Students { FullName = "Nourhan Magdy", Email = "nour@mail.com", DateOfBirth = new DateTime(2000, 11, 30) },
                    new Students { FullName = "Ziad Hany", Email = "ziad@mail.com", DateOfBirth = new DateTime(2002, 3, 18) }
                ];

                await dbContext.Students.AddRangeAsync(students);
                await dbContext.SaveChangesAsync();
                Console.WriteLine("Students Data Seeded");
            }

            if (!await dbContext.Enrollments.AnyAsync())
            {
                var ids = await dbContext.Students.OrderBy(s => s.Id).Select(s => s.Id).ToListAsync();

                List<Enrollments> enrollments =
                [
                    new Enrollments { StudentId = ids[0], CourseId = 1, EnrollmentDate = new DateTime(2026, 1, 5), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 95.5m },
                    new Enrollments { StudentId = ids[0], CourseId = 2, EnrollmentDate = new DateTime(2026, 1, 10), Progress = 40, Status = EnrollmentStatus.Active, FinalGrade = null },
                    new Enrollments { StudentId = ids[1], CourseId = 1, EnrollmentDate = new DateTime(2026, 1, 12), Progress = 60, Status = EnrollmentStatus.Active, FinalGrade = null },
                    new Enrollments { StudentId = ids[1], CourseId = 3, EnrollmentDate = new DateTime(2026, 1, 15), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 88.0m },
                    new Enrollments { StudentId = ids[2], CourseId = 2, EnrollmentDate = new DateTime(2026, 2, 1), Progress = 20, Status = EnrollmentStatus.Dropped, FinalGrade = null },
                    new Enrollments { StudentId = ids[2], CourseId = 4, EnrollmentDate = new DateTime(2026, 2, 3), Progress = 75, Status = EnrollmentStatus.Active, FinalGrade = null },
                    new Enrollments { StudentId = ids[3], CourseId = 3, EnrollmentDate = new DateTime(2026, 2, 5), Progress = 10, Status = EnrollmentStatus.Dropped, FinalGrade = null },
                    new Enrollments { StudentId = ids[4], CourseId = 4, EnrollmentDate = new DateTime(2026, 2, 8), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 91.0m }
                ];

                await dbContext.Enrollments.AddRangeAsync(enrollments);
                await dbContext.SaveChangesAsync();
                Console.WriteLine("Enrollments Data Seeded");
            }
        }
        #endregion

        #region Create Methods
        static async Task<int> AddInstructorAsync(ApplicationDbContext dbContext, string name, string email, string? bio)
        {
            var instructor = new Instructors { FullName = name, Email = email, Bio = bio, JoinedDate = DateTime.Now };
            await dbContext.Instructors.AddAsync(instructor);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Added Instructor Id: {instructor.Id}");
            return instructor.Id;
        }

        static async Task AddCourseAsync(ApplicationDbContext dbContext, string title, decimal price, CourseLevel level, int instructorId, int categoryId)
        {
            bool instructorExists = await dbContext.Instructors.AnyAsync(i => i.Id == instructorId);
            bool categoryExists = await dbContext.Categories.AnyAsync(c => c.Id == categoryId);

            if (!instructorExists || !categoryExists)
            {
                Console.WriteLine("Refused: Instructor or Category not found.");
                return;
            }

            var course = new Courses { Title = title, Price = price, Level = level, IsPublished = false, InstructorId = instructorId, CategoryId = categoryId };
            await dbContext.Courses.AddAsync(course);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Added Course '{course.Title}' with Id: {course.Id}");
        }

        static async Task AddThreeStudentsAsync(ApplicationDbContext dbContext)
        {
            List<Students> students =
            [
                new Students { FullName = "Ali Mostafa", Email = "ali.m@mail.com", DateOfBirth = new DateTime(2001, 4, 1) },
                new Students { FullName = "Heba Nabil", Email = "heba@mail.com", DateOfBirth = new DateTime(2002, 7, 14) },
                new Students { FullName = "Tamer Essam", Email = "tamer@mail.com", DateOfBirth = new DateTime(2000, 9, 22) }
            ];

            await dbContext.Students.AddRangeAsync(students);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Added 3 Students Ids: {string.Join(", ", students.Select(s => s.Id))}");
        }

        static async Task EnrollStudentAsync(ApplicationDbContext dbContext, int studentId, int courseId)
        {
            if (!await dbContext.Students.AnyAsync(s => s.Id == studentId))
            {
                Console.WriteLine("Enrollment refused: Student not found.");
                return;
            }

            var course = await dbContext.Courses.FindAsync(courseId);
            if (course is null)
            {
                Console.WriteLine("Enrollment refused: Course not found.");
                return;
            }
            if (!course.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: Course '{course.Title}' is not published.");
                return;
            }

            bool alreadyEnrolled = await dbContext.Enrollments.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
            if (alreadyEnrolled)
            {
                Console.WriteLine("Enrollment refused: Student is already enrolled.");
                return;
            }

            await dbContext.Enrollments.AddAsync(new Enrollments
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                Progress = 0,
                Status = EnrollmentStatus.Active
            });
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Student {studentId} enrolled in Course {courseId}");
        }
        #endregion

        #region Read Methods
        static async Task FindCourseAsync(ApplicationDbContext dbContext, int id, string title)
        {
            var byId = await dbContext.Courses.FindAsync(id);
            Console.WriteLine(byId is not null ? $"Found by Id: {byId.Title}" : $"Course Id {id}: not found");

            var byTitle = await dbContext.Courses.FirstOrDefaultAsync(c => c.Title == title);
            Console.WriteLine(byTitle is not null ? $"Found by Title: {byTitle.Title}" : $"Course '{title}': not found");
        }

        static async Task FilterCoursesAsync(ApplicationDbContext dbContext, decimal minPrice, decimal maxPrice)
        {
            var courses = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToListAsync();

            foreach (var c in courses)
                Console.WriteLine($"{c.Title} - {c.Level} - {c.Price}");
        }

        static async Task PrintCategoriesAsync(ApplicationDbContext dbContext, int parentId)
        {
            var subCategories = await dbContext.Categories.AsNoTracking().Where(c => c.ParentCategoryId == parentId).ToListAsync();
            Console.WriteLine($"Sub-categories of {parentId}: {string.Join(", ", subCategories.Select(s => s.Name))}");

            var topCategories = await dbContext.Categories.AsNoTracking().Where(c => c.ParentCategoryId == null).ToListAsync();
            Console.WriteLine($"Top-level categories: {string.Join(", ", topCategories.Select(t => t.Name))}");
        }

        static async Task CourseRosterAsync(ApplicationDbContext dbContext, int courseId)
        {
            var studentIds = await dbContext.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToListAsync();

            var studentNames = await dbContext.Students
                .Where(s => studentIds.Contains(s.Id))
                .Select(s => s.FullName)
                .ToListAsync();

            Console.WriteLine($"Course {courseId} Roster ({studentNames.Count} students): {string.Join(", ", studentNames)}");
        }
        #endregion

        #region Update Methods
        static async Task ChangeCoursePriceAsync(ApplicationDbContext dbContext, int courseId, decimal newPrice)
        {
            var course = await dbContext.Courses.FindAsync(courseId);
            if (course is null) { Console.WriteLine("Course not found."); return; }

            course.Price = newPrice;
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Course {courseId} price changed to {newPrice}");
        }

        static async Task UpdateProgressAsync(ApplicationDbContext dbContext, int studentId, int courseId, int newProgress)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine("Invalid progress: must be between 0 and 100.");
                return;
            }

            var enrollment = await dbContext.Enrollments.FindAsync(studentId, courseId);
            if (enrollment is null) { Console.WriteLine("Enrollment not found."); return; }

            enrollment.Progress = newProgress;
            if (newProgress == 100)
                enrollment.Status = EnrollmentStatus.Completed;

            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Updated Progress to {newProgress}% (Status: {enrollment.Status})");
        }

        static async Task PublishCourseAsync(ApplicationDbContext dbContext, int courseId)
        {
            var course = await dbContext.Courses.FindAsync(courseId);
            if (course is null) { Console.WriteLine("Course not found."); return; }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Course '{course.Title}' is now published.");
        }
        #endregion

        #region Delete Methods
        static async Task UnenrollStudentAsync(ApplicationDbContext dbContext, int studentId, int courseId)
        {
            var enrollment = await dbContext.Enrollments.FindAsync(studentId, courseId);
            if (enrollment is null) { Console.WriteLine("Enrollment not found."); return; }

            dbContext.Enrollments.Remove(enrollment);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Unenrolled student {studentId} from course {courseId}");
        }

        static async Task DeleteCategoryWithExceptionThenSafeAsync(ApplicationDbContext dbContext, int categoryId)
        {
            var category = await dbContext.Categories.FindAsync(categoryId);
            if (category is null) { Console.WriteLine("Category not found."); return; }

            try
            {
                dbContext.Categories.Remove(category);
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Caught DbUpdateException: {ex.InnerException?.Message ?? ex.Message}");
                dbContext.ChangeTracker.Clear(); // مهم عشان ميحاولش يمسحه تاني في SaveChanges الجاية
            }

            bool hasChildren = await dbContext.Categories.AnyAsync(c => c.ParentCategoryId == categoryId);
            if (hasChildren)
            {
                Console.WriteLine($"Safe Delete: Category {categoryId} cannot be deleted because it has sub-categories.");
                return;
            }

            var safeCategory = await dbContext.Categories.FindAsync(categoryId);
            if (safeCategory is not null)
            {
                dbContext.Categories.Remove(safeCategory);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"Category {categoryId} deleted safely.");
            }
        }

        static async Task DeleteCourseWithEnrollmentsAsync(ApplicationDbContext dbContext, int courseId)
        {
            var course = await dbContext.Courses.FindAsync(courseId);
            if (course is null) { Console.WriteLine("Course not found."); return; }

            int before = await dbContext.Enrollments.CountAsync(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments before deleting Course {courseId}: {before}");

            dbContext.Courses.Remove(course);
            await dbContext.SaveChangesAsync();

            // Enrollments were removed automatically due to DeleteBehavior.Cascade on Course -> Enrollments
            int after = await dbContext.Enrollments.CountAsync(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments after deleting Course {courseId}: {after}");
        }
        #endregion

        #region Bulk Operations
        static async Task BulkPriceRaiseAsync(ApplicationDbContext dbContext, CourseLevel level)
        {
            int affected = await dbContext.Courses
                .Where(c => c.IsPublished && c.Level == level)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.Price, c => c.Price * 1.10m));

            Console.WriteLine($"Bulk Update: Raised price by 10% for {affected} published {level} courses.");
        }

        static async Task BulkDeleteDroppedEnrollmentsAsync(ApplicationDbContext dbContext)
        {
            int affected = await dbContext.Enrollments
                .Where(e => e.Status == EnrollmentStatus.Dropped)
                .ExecuteDeleteAsync();

            Console.WriteLine($"Bulk Delete: Removed {affected} dropped enrollments.");
        }
        #endregion
    }
}