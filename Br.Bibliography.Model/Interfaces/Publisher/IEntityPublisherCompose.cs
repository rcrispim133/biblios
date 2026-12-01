using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Publisher
{
    public interface IEntityPublisherCompose : IEntityCompose
    {
        int? KeyPublisher { get; set; }

        EntityPublisher? EntityPublisher { get; set; }
    }
}
