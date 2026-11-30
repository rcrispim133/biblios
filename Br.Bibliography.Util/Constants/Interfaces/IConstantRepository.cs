namespace Br.Bibliography.Util.Constants.Interfaces
{
    public interface IConstantRepository
    {
        #region Constants

        string CREATE_NULL_ARGUMENT { get; }

        string READ_NOT_FOUND { get; }

        string ENUMERABLE_NOT_FOUND { get; }

        string UPDATE_NULL_ARGUMENT { get; }

        string DELETE_NOT_FOUND { get; }

        string DELETE_NULL_ARGUMENT { get; }

        string SINGLE_NULL_ARGUMENT { get; }

        #endregion
    }
}
