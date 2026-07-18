using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.Interfaces.Repositories
{


    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }


}
