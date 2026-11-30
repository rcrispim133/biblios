namespace Br.Bibliography.Model.Entities.Interfaces.User
{
    public interface IEntityUserFacade :
        IEntityUser,
        IEntityUserBase,
        IEntityUserText,
        IEntityUserAcronym,
        IEntityUserCompose,
        IEntityUserEnumerable,
        IEntityUserDesc,
        IEntityUserName,
        IEntityUserKey,
        IEntityUserId
    {
    }
}
