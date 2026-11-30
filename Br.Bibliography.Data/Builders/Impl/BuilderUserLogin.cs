using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderUserLogin : Base.Builder
    {
        #region Constructor

        private BuilderUserLogin() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderUserLogin();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.USER, Constant.Entity.LOGIN];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityUserLogin>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();


            e.HasIndex(x => x.UserId)
                .HasDatabaseName(Fluent.IdentityDatabaseNameFromParams(
                    [Constant.Entity.USER, Constant.Entity.LOGIN, Constant.Entity.USER]))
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

            e.Property(x => x.UserId)
                .HasColumnName(Fluent.IdentityColumnNameFromParams([Constant.Entity.USER]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.LoginProvider)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Entity.LOGIN, Constant.Properties.PROVIDER]))
                .HasMaxLength(Constant.Max.Provider)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.ProviderKey)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.PROVIDER, Constant.Prefix.KeyPrefix]))
                .HasMaxLength(Constant.Max.Provider)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.ProviderDisplayName)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.PROVIDER, Constant.Properties.DISPLAY, Constant.Properties.NAME]))
                .HasMaxLength(Constant.Max.Provider)
                .HasColumnOrder(order++)
                .IsRequired(false);

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityUser)
                .WithMany(x => x.EnumerableUserLogin)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.USER, Constant.Entity.LOGIN, Constant.Entity.USER]));

            #endregion
        }
    }
}
