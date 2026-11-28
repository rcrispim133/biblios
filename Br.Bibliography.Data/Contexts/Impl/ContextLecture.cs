using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Alumni;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextLecture : ContextBase<EntityLecture>, IContextLecture
    {
        #region Constructor

        public ContextLecture(Context context)
        {
            DbSet = context.DbSetLecture;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region IContext Properties

        public override DbSet<EntityLecture> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
