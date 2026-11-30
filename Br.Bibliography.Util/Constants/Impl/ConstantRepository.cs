using Br.Bibliography.Util.Constants.Interfaces;

namespace Br.Bibliography.Util.Constants.Impl
{
    public class ConstantRepository : IConstantRepository
    {
        #region Constructor

        private ConstantRepository() { }

        #endregion

        #region Factory

        public static IConstantRepository CreateConstant() => new ConstantRepository();

        #endregion

        #region Constants

        public string CREATE_NULL_ARGUMENT => Resources.ResourceRepository.CREATE_NULL_ARGUMENT;

        public string UPDATE_NULL_ARGUMENT => Resources.ResourceRepository.UPDATE_NULL_ARGUMENT;

        public string READ_NOT_FOUND => Resources.ResourceRepository.READ_NOT_FOUND;

        public string DELETE_NOT_FOUND => Resources.ResourceRepository.DELETE_NOT_FOUND;

        public string DELETE_NULL_ARGUMENT => Resources.ResourceRepository.DELETE_NULL_ARGUMENT;

        public string SINGLE_NULL_ARGUMENT => Resources.ResourceRepository.SINGLE_NULL_ARGUMENT;

        public string ENUMERABLE_NOT_FOUND => Resources.ResourceRepository.ENUMERABLE_NOT_FOUND;

        #endregion
    }
}
