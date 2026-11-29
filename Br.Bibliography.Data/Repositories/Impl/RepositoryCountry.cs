using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Repositories.Base;
using Br.Bibliography.Data.Repositories.Interfaces;
using Br.Bibliography.Model.Entities.Impl;

namespace Br.Bibliography.Data.Repositories.Impl
{
    public class RepositoryCountry : Repository<EntityCountry>, IRepositoryCountry
    {
        #region CONSTRUCTOR

        private RepositoryCountry(IContextCountry context) : base(context)
        {
            Context = context;
        }

        #endregion

        #region FACTORY

        public static IRepositoryCountry CreateRepository(IContextCountry context) => new RepositoryCountry(context);

        #endregion
    }
}
