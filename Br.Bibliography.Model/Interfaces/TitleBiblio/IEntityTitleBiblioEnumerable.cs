using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.TitleBiblio
{
    public interface IEntityTitleBiblioEnumerable : IEntityEnumerable
    {
       IEnumerable<EntityTitleBiblio>? EnumerableTitleBiblio { get; init; }
    }
}
