using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Country
{
    public interface IEntityCountryCompose : IEntityCompose
    {
        int? KeyCountry { get; set; }

        EntityCountry? EntityCountry { get; set; }
    }
}
