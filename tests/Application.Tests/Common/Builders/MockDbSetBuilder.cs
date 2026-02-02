using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using System.Linq.Expressions;

namespace Application.Tests.Common.Builders;

public static class MockDbSetBuilder
{
    /// <summary>
    /// Create a mock DbSet with data that supports LINQ, Include, and async operations
    /// </summary>
    public static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();

        //Setup the IQueryable implementation with async query provider
        var asyncQueryProvider = new AsyncQueryProvider<T>(data.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(asyncQueryProvider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        mockSet.As<IAsyncEnumerable<T>>()
            .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new AsyncEnumerator<T>(data.GetEnumerator()));

        return mockSet;
    }

    /// <summary>
    /// Create an empty mock DbSet
    /// </summary>
    public static Mock<DbSet<T>> CreateEmptyMockDbSet<T>() where T : class
    {
        return CreateMockDbSet(new List<T>().AsQueryable());
    }

    /// <summary>
    /// Create a mock DbSet from a list of entities
    /// </summary>
    public static Mock<DbSet<T>> CreateMockDbSetFromList<T>(List<T> data) where T : class
    {
        return CreateMockDbSet(data.AsQueryable());
    }

    /// <summary>
    /// Async enumerator for supporting async LINQ operations in tests
    /// </summary>
    private class AsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public AsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current => _inner.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_inner.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return new ValueTask();
        }
    }

    /// <summary>
    /// Async query provider for supporting EF Core async operations in tests
    /// </summary>
    private class AsyncQueryProvider<T> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        public AsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            return new AsyncEnumerable<T>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new AsyncEnumerable<TElement>(expression);
        }

        public object? Execute(Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            var expectedResultType = typeof(TResult).GetGenericArguments()[0];
            var executionResult = Execute(expression);

            // Handle the case where execution result is already the correct type
            if (executionResult != null && executionResult.GetType() == expectedResultType)
            {
                return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))!
                    .MakeGenericMethod(expectedResultType)
                    .Invoke(null, new[] { executionResult })!;
            }

            // Handle null results (e.g., FirstOrDefaultAsync returns null)
            return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(expectedResultType)
                .Invoke(null, new object?[] { executionResult })!;
        }
    }

    /// <summary>
    /// Async enumerable for supporting EF Core async operations in tests
    /// </summary>
    private class AsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public AsyncEnumerable(Expression expression) : base(expression) { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new AsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider => new AsyncQueryProvider<T>(this);
    }
}
