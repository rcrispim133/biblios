using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Author
{
    public interface IEntityAuthorCompose : IEntityCompose
    {
        int? KeyAuthor { get; set; }

        EntityAuthor? EntityAuthor { get; set; }
    }
}
