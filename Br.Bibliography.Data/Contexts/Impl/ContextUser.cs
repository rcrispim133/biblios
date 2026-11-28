using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextUser : ContextBase<EntityUser>, IContextUser
    {
        #region Constructor

        private ContextUser(Context context)
        {
            DbSet = context.DbSetUser;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region Factory

        public static IContextUser Factory(Context context) => new ContextUser(context);

        #endregion

        #region IContext Properties

        public override DbSet<EntityUser> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
