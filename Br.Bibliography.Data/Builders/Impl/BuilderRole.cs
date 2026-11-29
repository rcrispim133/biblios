using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderRole : Base.Builder
    {
        #region Constructor

        private BuilderRole() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderRole();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.ROLE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityRole>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.Id)
                .HasDatabaseName(Fluent.IdentityDatabaseNameFromParams(
                    [Constant.Entity.ROLE]))
                .IsUnique();

            e.HasIndex(x => x.Name).HasDatabaseName(
                Fluent.IndexDatabaseNameFromParams(
                    [ Constant.Entity.ROLE, Constant.Properties.NAME ]))
                .IsUnique(true);

            #endregion

            #region Order

            var order = Constant.Math.Zero;

            #endregion

            #region Properties

            e.Property(x => x.Id)
                .HasColumnName(Fluent.IdentityColumnNameFromParams([Constant.Entity.ROLE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Key)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.ROLE]))
                .HasColumnOrder(order++)
                .UseAutoincrement()
                .IsRequired();

            e.Property(x => x.Name)
                .HasColumnName(Fluent.NameColumnNameFromParams([Constant.Entity.ROLE]))
                .HasMaxLength(Constant.Max.Name)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasMany(x => x.EnumerableUserRole)
                .WithOne(x => x.EntityRole)
                .HasForeignKey(x => x.RoleId)
                .HasPrincipalKey(x => x.Id)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.USER, Constant.Entity.ROLE, Constant.Entity.ROLE]));

            #endregion
        }
    }
}