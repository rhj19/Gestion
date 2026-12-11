using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Interfaces
{
    internal interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
