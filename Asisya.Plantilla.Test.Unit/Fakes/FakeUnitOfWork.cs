using Asisya.Plantilla.Domain.Common;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeUnitOfWork : IUnitOfWork
    {
        private long _nextId = 1;

        public List<object> AddedEntities { get; } = new();
        public int CompleteCallCount { get; private set; }

        public IAsyncRepository<T> Repository<T>() where T : class => new FakeAsyncRepository<T>(this);

        public Task<int> CompleteAsync()
        {
            CompleteCallCount++;
            return Task.FromResult(1);
        }

        public void Dispose() { }

        // Mimics the identity assignment a real SaveChanges would perform.
        internal T Track<T>(T entity) where T : class
        {
            if (entity is BaseEntity baseEntity && baseEntity.Id == 0)
                baseEntity.Id = _nextId++;

            AddedEntities.Add(entity);
            return entity;
        }
    }

    internal sealed class FakeAsyncRepository<T> : IAsyncRepository<T> where T : class
    {
        private readonly FakeUnitOfWork _unitOfWork;

        public FakeAsyncRepository(FakeUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public Task<T> AddAsync(T entity) => Task.FromResult(_unitOfWork.Track(entity));
        public Task UpdateAsync(T entity) => Task.CompletedTask;
        public Task DeleteAsync(T entity) => Task.CompletedTask;
    }
}
