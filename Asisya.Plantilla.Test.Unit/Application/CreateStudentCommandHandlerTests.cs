using System.Text.RegularExpressions;
using Asisya.Plantilla.Application.Features.Learning.Admin.CreateStudent.Commands;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Test.Unit.Fakes;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class CreateStudentCommandHandlerTests
    {
        // Excludes I, O, 0 and 1 so a human reading a key aloud cannot confuse them.
        private static readonly Regex AccessKeyFormat = new("^NET-[ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{8}$");

        private static Course Course(long id, string slug) => new()
        {
            Id = id,
            Slug = slug,
            Name = slug,
            Description = "d",
            Icon = "i",
            Color = "#fff",
            Order = (int)id
        };

        private static CreateStudentCommand Command(params long[] allowedCourseIds) => new()
        {
            Name = "  Ana Pérez  ",
            DocumentNumber = "  123456  ",
            AllowedCourseIds = allowedCourseIds.ToList()
        };

        [Fact]
        public async Task Generates_an_access_key_using_the_unambiguous_alphabet()
        {
            var handler = new CreateStudentCommandHandler(
                new FakeUnitOfWork(),
                new FakeStudentRepository(),
                new FakeContentRepository(Course(1, "net-backend")));

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Matches(AccessKeyFormat, result.AccessKey);
        }

        [Fact]
        public async Task Regenerates_the_access_key_until_it_finds_an_unused_one()
        {
            var collisionsRemaining = 2;
            var students = new FakeStudentRepository(accessKeyExists: _ => collisionsRemaining-- > 0);

            var handler = new CreateStudentCommandHandler(
                new FakeUnitOfWork(),
                students,
                new FakeContentRepository(Course(1, "net-backend")));

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(3, students.AccessKeysCheckedForExistence.Count);
            Assert.Matches(AccessKeyFormat, result.AccessKey);
        }

        [Fact]
        public async Task Trims_the_name_and_document_number()
        {
            var handler = new CreateStudentCommandHandler(
                new FakeUnitOfWork(),
                new FakeStudentRepository(),
                new FakeContentRepository(Course(1, "net-backend")));

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal("Ana Pérez", result.Name);
            Assert.Equal("123456", result.DocumentNumber);
        }

        [Fact]
        public async Task Enrols_the_student_in_every_course_when_no_courses_are_specified()
        {
            var content = new FakeContentRepository(Course(1, "net-backend"), Course(2, "react"), Course(3, "sql"));
            var handler = new CreateStudentCommandHandler(new FakeUnitOfWork(), new FakeStudentRepository(), content);

            await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(new long[] { 1, 2, 3 }, content.StudentCoursesAdded.Select(sc => sc.CourseId));
        }

        [Fact]
        public async Task Enrols_the_student_only_in_the_specified_courses()
        {
            var content = new FakeContentRepository(Course(1, "net-backend"), Course(2, "react"), Course(3, "sql"));
            var handler = new CreateStudentCommandHandler(new FakeUnitOfWork(), new FakeStudentRepository(), content);

            await handler.Handle(Command(2, 3), CancellationToken.None);

            Assert.Equal(new long[] { 2, 3 }, content.StudentCoursesAdded.Select(sc => sc.CourseId));
        }

        [Fact]
        public async Task Enrolments_reference_the_id_assigned_to_the_newly_persisted_student()
        {
            var unitOfWork = new FakeUnitOfWork();
            var content = new FakeContentRepository(Course(1, "net-backend"));
            var handler = new CreateStudentCommandHandler(unitOfWork, new FakeStudentRepository(), content);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(1, unitOfWork.CompleteCallCount);
            Assert.Equal(result.Id, Assert.Single(content.StudentCoursesAdded).StudentId);
        }
    }
}
