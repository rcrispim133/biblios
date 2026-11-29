using Br.Bibliography.Data.Contexts.Base;
using Br.Bibliography.Model.Entities.Base;

namespace Br.Bibliography.Data.Repositories.Base
{
    public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region CONSTRUCTOR

        protected Repository(IContext<TEntity> context) => Context = context;

        #endregion

        #region CONTEXT

        public virtual IContext<TEntity> Context { get; init; }

        #endregion

        #region CREATE

        public virtual TEntity? Create(TEntity? entity)
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    if (entity == null) throw new ArgumentNullException();
                    var create = Context.DbSet.Add(entity);
                    Context.SaveChanges();
                    t.Commit();
                    return create.Entity;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    return null;
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

        #region READ

        public virtual TEntity? Read(int? key)
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    if (key == null) throw new ArgumentNullException();
                    var read = Context.DbSet.Find(key);
                    if (read == null) throw new InvalidOperationException();
                    Context.SaveChanges();
                    t.Commit();
                    return read;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    return null;
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

        #region UPDATE

        public virtual TEntity? Update(int? key, TEntity? entity)
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    if (key == null) throw new ArgumentNullException();
                    if (entity == null) throw new ArgumentNullException();
                    var read = Context.DbSet.Find(key);
                    if (read == null) throw new InvalidOperationException();
                    // TODO: DO UPDATE
                    Context.SaveChanges();
                    t.Commit();
                    return read;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    return null;
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

        #region DELETE

        public virtual TEntity? Delete(int? key)
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    if (key == null) throw new ArgumentNullException();
                    var read = Context.DbSet.Find(key);
                    if (read == null) throw new InvalidOperationException();
                    Context.DbSet.Remove(read); // TODO: LOGICAL DELETE
                    Context.SaveChanges();
                    t.Commit();
                    return read;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    return null;
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

        #region ENUMERABLE

        public virtual IEnumerable<TEntity>? Enumerable()
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    var enumerable = Context.DbSet.AsEnumerable();
                    if (enumerable == null) throw new InvalidOperationException();
                    Context.SaveChanges();
                    t.Commit();
                    return enumerable;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    return [];
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

        #region SINGLE

        public virtual TEntity Single(int? key)
        {
            using (var t = Context.Database.BeginTransaction())
            {
                try
                {
                    if (key == null) throw new ArgumentNullException();
                    var read = Context.DbSet.Find(key);
                    if (read == null) throw new InvalidOperationException();
                    Context.SaveChanges();
                    t.Commit();
                    return read;
                }
                catch // TODO: Our Exception
                {
                    t.Rollback();
                    throw;
                }
                finally
                {
                    t.Dispose();
                }
            }
        }

        #endregion

    }
}
