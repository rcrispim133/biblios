using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextUserClaim : ContextBase<EntityUserClaim>, IContextUserClaim
    {
        #region Constructor

        private ContextUserClaim(Context context)
        {
            DbSet = context.DbSetUserClaim;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region Factory

        public static IContextUserClaim Factory(Context context) => new ContextUserClaim(context);

        #endregion

        #region IContext Properties

        public override DbSet<EntityUserClaim> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
