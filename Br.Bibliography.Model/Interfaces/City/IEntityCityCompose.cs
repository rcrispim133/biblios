using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.City
{
    public interface IEntityCityCompose : IEntityCompose
    {
        int? KeyCity { get; set; }

        EntityCity? EntityCity { get; set; }
    }
}
