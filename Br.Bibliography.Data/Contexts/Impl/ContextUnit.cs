using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Series;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextUnit : ContextBase<EntityUnit>, IContextUnit
    {
        #region Constructor

        public ContextUnit(Context context)
        {
            DbSet = context.DbSetUnit;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region IContext Properties

        public override DbSet<EntityUnit> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
