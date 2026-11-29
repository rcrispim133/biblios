using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Testing.Records.Interfaces;
using Br.Bibliography.Util.Constants.Base;

namespace Br.Bibliography.Testing.Records.Impl
{
    public class RecordCountry : IRecordCountry
    {
        #region CONSTRUCTOR

        private RecordCountry() { }

        #endregion

        #region FACTORY

        public static RecordCountry Factory() => new RecordCountry();

        #endregion

        #region BASE

        public EntityCountry? EntityDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityBaseNull => null;

        public EntityCountry? EntityBaseZeroKey =>
            new()
            {
                Key = Constant.Math.Zero,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityBaseMinKey =>
            new()
            {
                Key = Constant.Math.Minimum,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityBaseMaxKey =>
            new()
            {
                Key = Constant.Math.Maximum,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityBaseRandomKey =>
            new()
            {
                Key = Constant.Math.Random,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        #endregion

        #region TEXT

        public EntityCountry? EntityTextNull =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.NULL,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextEmpty =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextWhitespace =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.WHITESPACE,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextRandom =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.RANDOM,
                EnumerableStates = []
            };

        public EntityCountry? EnumerableDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableStates = default!
            };

        public EntityCountry? EnumerableEmpty =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EnumerableNull =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.EMPTY,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextBlank =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.BLANK,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextDefault =>
            new()
            {
                Key = Constant.Default.Key,
                Text = Constant.String.DEFAULT,
                EnumerableStates = []
            };

        public EntityCountry? EntityTextOverflow =>
            new()
            {
                Key = Constant.Default.Key,
                Text = new string(Constant.Char.EMPTY, Constant.Max.MaxText + 1),
                EnumerableStates = []
            };

        #endregion
    }
}
