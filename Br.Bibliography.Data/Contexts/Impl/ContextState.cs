using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using EntityState = Br.Bibliography.Model.Entities.Impl.Locals.EntityState;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextState : ContextBase<EntityState>, IContextState
    {
        #region Constructor

        public ContextState(Context context)
        {
            DbSet = context.DbSetState;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region IContext Properties

        public override DbSet<EntityState> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
