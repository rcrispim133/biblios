using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Test.Records.Interfaces;

namespace Br.Bibliography.Test.Records.Impl
{
    public class RecordUserLogin : IRecordUserLogin
    {
        #region CONSTRUCTOR

        private RecordUserLogin() { }

        #endregion

        #region FACTORY

        public static IRecordUserLogin CreateRecord() => new RecordUserLogin();

        #endregion

        public EntityUserLogin? EntityDefault => throw new NotImplementedException();

        public EntityUserLogin? EntityBaseNull => throw new NotImplementedException();

        public EntityUserLogin? EntityBaseZeroKey => throw new NotImplementedException();

        public EntityUserLogin? EntityBaseMinKey => throw new NotImplementedException();

        public EntityUserLogin? EntityBaseMaxKey => throw new NotImplementedException();

        public EntityUserLogin? EntityBaseRandomKey => throw new NotImplementedException();

        public EntityUserLogin? EntityTextNull => throw new NotImplementedException();

        public EntityUserLogin? EntityTextEmpty => throw new NotImplementedException();

        public EntityUserLogin? EntityTextWhitespace => throw new NotImplementedException();

        public EntityUserLogin? EntityTextBlank => throw new NotImplementedException();

        public EntityUserLogin? EntityTextDefault => throw new NotImplementedException();

        public EntityUserLogin? EntityTextOverflow => throw new NotImplementedException();

        public EntityUserLogin? EntityTextRandom => throw new NotImplementedException();

        public EntityUserLogin? EnumerableDefault => throw new NotImplementedException();

        public EntityUserLogin? EnumerableEmpty => throw new NotImplementedException();

        public EntityUserLogin? EnumerableNull => throw new NotImplementedException();
    }
}
