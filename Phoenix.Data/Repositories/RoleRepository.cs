using Phoenix.Common.Utilities;
using Phoenix.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Phoenix.ViewModels.AdminPanel.Role;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq.Dynamic.Core;

namespace Phoenix.Data.Repositories
{
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        protected readonly ApplicationDbContext DBContext;
        public RoleRepository(ApplicationDbContext dbContext)
            : base(dbContext)
        {
            DBContext = dbContext;
        }

        public async Task AddAsync(Role role, CancellationToken cancellationToken)
        {
            var exists = await TableNoTracking.AnyAsync(p => p.Name == role.Name);
            if (exists)
                throw new Exception("نام نقش تکراری است");

            await base.AddAsync(role, cancellationToken);
        }

        public  List<GetRole> GetALLRole()
        {
            int i = 1;
            var model = TableNoTracking
                                         .Where(r => r.Name != "SUPERADMIN")
                                         .Select(x => new GetRole()
                                         {
                                             Id = x.Id,
                                             Name = x.Name,
                                             Description = x.Description,
                                         })
                                         .ToList();
            foreach (var item in model)
            {
                item.RowNumber = i++;
            }
            return model;
        }
    }
}
