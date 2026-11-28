using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextUserRole : ContextBase<EntityUserRole>, IContextUserRole
    {
        #region Constructor

        private ContextUserRole(Context context)
        {
            DbSet = context.DbSetUserRole;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region Factory

        public static IContextUserRole Factory(Context context) => new ContextUserRole(context);

        #endregion

        #region IContext Properties

        public override DbSet<EntityUserRole> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
