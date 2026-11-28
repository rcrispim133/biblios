using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Repositories.Base.Impl;
using Br.Bibliography.Data.Repositories.Interfaces.Locals;
using Br.Bibliography.Model.Entities.Impl.Locals;

namespace Br.Bibliography.Data.Repositories.Impl.Locals
{
    public class RepositoryCountry : RepositoryText<EntityCountry>, IRepositoryCountry
    {
        #region Constructor

        private RepositoryCountry(IContextCountry context) : base(context)
        {
            Context = context;
        }

        #endregion

        #region Factory

        public static IRepositoryCountry Factory(IContextCountry context) => new RepositoryCountry(context);

        #endregion
    }
}
