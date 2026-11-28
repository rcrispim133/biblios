using Br.Bibliography.Data.Exceptions.Repositories.Base.Interfaces;

namespace Br.Bibliography.Data.Exceptions.Repositories.Base.Impl
{
    public abstract class ExceptionRepositoryText : ExceptionRepositoryBase, IExceptionRepositoryText
    {
        protected ExceptionRepositoryText(string? message) : base(message)
        {
        }
    }
}
