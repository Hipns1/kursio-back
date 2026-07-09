using Asisya.Plantilla.Application.Features.Learning.Student.Progress.GetProgress.Queries;
using Asisya.Plantilla.Application.Features.Learning.Student.Progress.SaveProgress.Commands;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Test.Unit.Fakes;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class GetProgressQueryHandlerTests
    {
        [Fact]
        public async Task Returns_an_empty_json_object_for_a_student_with_no_progress_row()
        {
            var handler = new GetProgressQueryHandler(new FakeStudentProgressRepository(existing: null));

            var result = await handler.Handle(new GetProgressQuery { StudentId = 7 }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("{}", result!.ProgressData);
        }

        [Fact]
        public async Task Returns_the_stored_progress_blob_untouched()
        {
            var stored = new StudentProgress
            {
                StudentId = 7,
                ProgressData = """{"E1-3":{"score":80},"__lessons":{"L0-1":true}}""",
                LastUpdatedAt = new DateTime(2026, 5, 20, 12, 0, 0, DateTimeKind.Utc)
            };
            var handler = new GetProgressQueryHandler(new FakeStudentProgressRepository(stored));

            var result = await handler.Handle(new GetProgressQuery { StudentId = 7 }, CancellationToken.None);

            Assert.Equal(stored.ProgressData, result!.ProgressData);
            Assert.Equal(stored.LastUpdatedAt, result.LastUpdatedAt);
        }
    }

    public class SaveProgressCommandHandlerTests
    {
        // The progress blob is opaque to the backend: exercise slugs plus the reserved __lessons key,
        // persisted verbatim. Any refactor that starts parsing or reshaping it breaks the frontend contract.
        [Fact]
        public async Task Persists_the_progress_blob_verbatim_including_the_reserved_lessons_key()
        {
            var repository = new FakeStudentProgressRepository();
            var handler = new SaveProgressCommandHandler(repository);
            const string blob = """{"E1-3":{"score":80,"autoCorrect":true},"__lessons":{"L0-1":true}}""";

            var result = await handler.Handle(
                new SaveProgressCommand { StudentId = 7, ProgressData = blob },
                CancellationToken.None);

            Assert.True(result);
            var (studentId, progressData) = Assert.Single(repository.Upserts);
            Assert.Equal(7, studentId);
            Assert.Equal(blob, progressData);
        }
    }
}
