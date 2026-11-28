using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl.Locals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextCountry : ContextBase<EntityCountry>, IContextCountry
    {
        #region Constructor

        private ContextCountry(Context context)
        {
            DbSet = context.DbSetCountry;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region Factory

        public static IContextCountry Factory(Context context) => new ContextCountry(context);

        #endregion

        #region IContext Properties

        public override DbSet<EntityCountry> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
