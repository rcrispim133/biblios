using Br.Bibliography.Model.Base;
using Br.Bibliography.Model.Impl;

namespace Br.Bibliography.Model.Interfaces.Language
{
    public interface IEntityLanguageCompose : IEntityCompose
    {
        int? KeyLanguage { get; set; }

        EntityLanguage? EntityLanguage { get; set; }
    }
}
