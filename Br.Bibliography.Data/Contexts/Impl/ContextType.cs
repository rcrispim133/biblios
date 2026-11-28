using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Alumni;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextType : ContextBase<EntityType>, IContextType
    {
        #region Constructor

        public ContextType(Context context)
        {
            DbSet = context.DbSetType;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region IContext Properties

        public override DbSet<EntityType> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
