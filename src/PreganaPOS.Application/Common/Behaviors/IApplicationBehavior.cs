using System;
using System.Collections.Generic;


namespace PreganaPOS.Application.Common.Behaviors
{
    public interface IApplicationBehavior
    {
        Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);
    }
}
