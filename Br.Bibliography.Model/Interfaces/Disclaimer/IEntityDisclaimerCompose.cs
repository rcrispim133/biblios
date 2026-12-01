using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Disclaimer
{
    public interface IEntityDisclaimerCompose : IEntityCompose
    {
        int? KeyDisclaimer { get; set; }

        EntityDisclaimer? EntityDisclaimer { get; set; }
    }
}
