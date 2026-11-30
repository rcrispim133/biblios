namespace Br.Bibliography.Model.Interfaces.Lecture
{
    public interface IEntityLectureFacade :
        IEntityLecture,
        IEntityLectureBase,
        IEntityLectureText,
        IEntityLectureAcronym,
        IEntityLectureCompose,
        IEntityLectureEnumerable,
        IEntityLectureKey,
        IEntityLectureId
    {
    }
}
