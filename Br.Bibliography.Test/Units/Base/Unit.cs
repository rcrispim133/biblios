using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Test.Records.Base;
using Br.Bibliography.Web.Controllers.Base;
using Br.Bibliography.Web.Packets.Base;

namespace Br.Bibliography.Test.Units.Base
{
    public abstract class Unit<TEntity, TPacket, TRecord, TController> :
        IUnit<TEntity, TPacket, TRecord, TController>
        where TEntity : class, IEntity<TEntity>
        where TPacket : IPacket<TEntity>
        where TRecord : IRecord<TEntity, TPacket>
        where TController : IController<TEntity, TPacket>
    {
        #region CONSTRUCTOR

        protected Unit(TController controller, TRecord record)
        {
            Controller = controller;
            Record = record;
        }

        #endregion

        #region PROPERTIES

        public virtual TController Controller { get; init; }

        public virtual TRecord Record { get; init; }

        #endregion
    }
}
