using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;


namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderLecturePre : Base.Builder
    {
        #region Constructor

        private BuilderLecturePre() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderLecturePre();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.LECTURE, Constant.Entity.PRE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityLecturePre>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyLecture)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.PRE, Constant.Entity.LECTURE]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyPre)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.LECTURE, Constant.Entity.PRE, Constant.Entity.PRE]))
                .IsUnique(false);

            #endregion

            #region Order

            var order = Constant.Math.Zero;

            #endregion

            #region Properties

            e.Property(x => x.Key)
                .HasColumnName(Fluent.KeyColumnNameFromParams(EntityNameParts))
                .HasColumnOrder(order++)
                .UseAutoincrement()
                .IsRequired();

            e.Property(x => x.KeyLecture)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.LECTURE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyPre)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.PRE]))
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relatiionships

            e.HasOne(x => x.EntityLecture)
                .WithMany(x => x.EnumerableLecturePre)
                .HasForeignKey(x => x.KeyLecture)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.LECTURE, Constant.Entity.PRE, Constant.Entity.LECTURE ]));

            e.HasOne(x => x.EntityPre)
                .WithMany(x => x.EnumerableLecturePre)
                .HasForeignKey(x => x.KeyPre)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.LECTURE, Constant.Entity.PRE, Constant.Entity.PRE]));

            #endregion
        }
    }
}
