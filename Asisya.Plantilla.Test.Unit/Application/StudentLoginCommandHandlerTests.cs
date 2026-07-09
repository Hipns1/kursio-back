using System.IdentityModel.Tokens.Jwt;
using Asisya.Plantilla.Application.Features.Learning.Student.Login.Commands;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Test.Unit.Fakes;
using StudentEntity = Asisya.Plantilla.Domain.Entities.Learning.Student;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class StudentLoginCommandHandlerTests
    {
        private static StudentEntity ActiveStudent(long id = 7) => new()
        {
            Id = id,
            Name = "Ana",
            AccessKey = "NET-ABC12345",
            IsActive = true,
            StudentCourses = new List<StudentCourse>
            {
                new() { StudentId = id, CourseId = 3 },
                new() { StudentId = id, CourseId = 5 }
            }
        };

        [Fact]
        public async Task Returns_null_when_the_access_key_matches_no_student()
        {
            var students = new FakeStudentRepository(studentToReturn: null);
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            var result = await handler.Handle(new StudentLoginCommand { AccessKey = "NET-NOPE1234" }, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task Normalises_the_access_key_to_trimmed_uppercase_before_lookup()
        {
            var students = new FakeStudentRepository(studentToReturn: null);
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            await handler.Handle(new StudentLoginCommand { AccessKey = "  net-abc12345  " }, CancellationToken.None);

            Assert.Equal("NET-ABC12345", Assert.Single(students.AccessKeysQueried));
        }

        [Fact]
        public async Task Rejects_a_deactivated_student_with_an_ACCOUNT_INACTIVE_error()
        {
            var student = ActiveStudent();
            student.IsActive = false;

            var students = new FakeStudentRepository(student);
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.Handle(new StudentLoginCommand { AccessKey = "NET-ABC12345" }, CancellationToken.None));

            Assert.Equal("ACCOUNT_INACTIVE", ex.Message);
        }

        [Fact]
        public async Task Issues_a_token_carrying_the_Student_role_and_the_student_id()
        {
            var students = new FakeStudentRepository(ActiveStudent(id: 7));
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            var result = await handler.Handle(new StudentLoginCommand { AccessKey = "NET-ABC12345" }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(7, result!.StudentId);
            Assert.Equal("Ana", result.Name);

            // LearningContentController reads the student id back out of the "nameid" claim.
            var token = new JwtSecurityTokenHandler().ReadJwtToken(result.AccessToken);
            Assert.Equal("Student", token.Claims.Single(c => c.Type == "role").Value);
            Assert.Equal("7", token.Claims.Single(c => c.Type == "nameid").Value);
        }

        [Fact]
        public async Task Student_tokens_expire_in_twenty_four_hours()
        {
            var students = new FakeStudentRepository(ActiveStudent());
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            var result = await handler.Handle(new StudentLoginCommand { AccessKey = "NET-ABC12345" }, CancellationToken.None);

            var token = new JwtSecurityTokenHandler().ReadJwtToken(result!.AccessToken);
            var lifetime = token.ValidTo - DateTime.UtcNow;

            Assert.InRange(lifetime.TotalHours, 23.9, 24.1);
        }

        [Fact]
        public async Task Exposes_only_the_courses_the_student_is_enrolled_in()
        {
            var students = new FakeStudentRepository(ActiveStudent());
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            var result = await handler.Handle(new StudentLoginCommand { AccessKey = "NET-ABC12345" }, CancellationToken.None);

            Assert.Equal(new long[] { 3, 5 }, result!.AllowedCourseIds);
        }

        [Fact]
        public async Task Records_last_activity_on_a_successful_login()
        {
            var students = new FakeStudentRepository(ActiveStudent(id: 7));
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            await handler.Handle(new StudentLoginCommand { AccessKey = "NET-ABC12345" }, CancellationToken.None);

            Assert.Equal(7, Assert.Single(progress.TouchedStudentIds));
        }

        [Fact]
        public async Task Does_not_record_last_activity_for_a_failed_login()
        {
            var students = new FakeStudentRepository(studentToReturn: null);
            var progress = new FakeStudentProgressRepository();
            var handler = new StudentLoginCommandHandler(students, progress, TestConfiguration.Build());

            await handler.Handle(new StudentLoginCommand { AccessKey = "NET-NOPE1234" }, CancellationToken.None);

            Assert.Empty(progress.TouchedStudentIds);
        }
    }
}
