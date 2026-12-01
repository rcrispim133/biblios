using Br.Bibliography.Model.Interfaces.Lecture;

namespace Br.Bibliography.Model.Interfaces.Credit
{
    public interface IEntityCreditFacade :
        IEntityCreditKey,
        IEntityCreditText,
        IEntityLectureEnumerable
    { }
}
