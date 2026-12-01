using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Url
{
    public interface IEntityUrlCompose : IEntityCompose
    {
        int? KeyUrl { get; set; }

        EntityUrl? EntityUrl { get; set; }
    }
}
