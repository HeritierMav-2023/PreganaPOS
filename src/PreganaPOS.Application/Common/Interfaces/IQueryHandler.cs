using PreganaPOS.Application.Common.Results;
using System;


namespace PreganaPOS.Application.Common.Interfaces
{
    public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
    {
        Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
