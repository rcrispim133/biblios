using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Model.Entities.Impl;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Br.Bibliography.Data.Contexts.Impl
{
    public class ContextUserLogin : Context<EntityUserLogin>, IContextUserLogin
    {
        #region Constructor

        private ContextUserLogin(Context context)
        {
            DbSet = context.DbSetUserLogin;
            Database = context.Database;
            SaveChanges = context.SaveChanges;
        }

        #endregion

        #region Factory

        public static IContextUserLogin CreateContext(Context context) => new ContextUserLogin(context);

        #endregion

        #region IContext Properties

        public override DbSet<EntityUserLogin> DbSet { get; init; }

        public override DatabaseFacade Database { get; init; }

        public override Func<int> SaveChanges { get; init; }

        #endregion
    }
}
