using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PreganaPOS.Domain.Common
{
    /// <summary>
    /// //
    /// </summary>
    public interface IDomainEvent // commentaire en français 
    {
        DateTimeOffset OccurredOn { get; }
    }
}
