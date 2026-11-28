using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Alumni;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextPre : ContextBase<EntityPre>, IContextPre
    {
        #region Constructor

        public ContextPre(Context context)
        {
            DbSet = context.DbSetPre;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region IContext Properties

        public override DbSet<EntityPre> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
