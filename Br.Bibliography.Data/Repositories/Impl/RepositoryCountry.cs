using Br.Bibliography.Data.Contexts.Interfaces;
using Br.Bibliography.Data.Exceptions.Base;
using Br.Bibliography.Data.Exceptions.Repositories.Impl;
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

        #region EXCEPTION

        public override Exception<EntityCountry> Exception<TRepository>(EntityCountry? entity, string? message) => ExceptionRepositoryCountry.CreateException(entity, message);

        #endregion

        #region FACTORY

        public static IRepositoryCountry CreateRepository(IContextCountry context) => new RepositoryCountry(context);

        #endregion
    }
}
