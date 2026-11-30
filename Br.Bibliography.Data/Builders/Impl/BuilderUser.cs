using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderUser : Base.Builder
    {
        #region Constructor

        private BuilderUser() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderUser();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.USER];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityUser>();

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
                    [Constant.Entity.USER]))
                .IsUnique();

            e.HasIndex(x => x.Email).HasDatabaseName(
                Fluent.IndexDatabaseNameFromParams(
                    [Constant.Properties.EMAIL]))
                .IsUnique(true);

            e.HasIndex(x => x.UserName).HasDatabaseName(
                Fluent.IndexDatabaseNameFromParams(
                    [Constant.Properties.USERNAME]))
                .IsUnique(true);

            #endregion

            #region Order

            var order = Constant.Math.Zero;

            #endregion

            #region Properties

            e.Property(x => x.Id)
                .HasColumnName(Fluent.IdentityColumnNameFromParams([Constant.Entity.USER]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Key)
                .HasColumnName(Fluent.KeyColumnNameFromParams(EntityNameParts))
                .HasColumnOrder(order++)
                .UseAutoincrement()
                .IsRequired();

            e.Property(x => x.UserName)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.USERNAME]))
                .HasMaxLength(Constant.Max.Username)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Email)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.EMAIL]))
                .HasMaxLength(Constant.Max.Email)
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.EmailConfirmed)
                .HasColumnName(Fluent.LogicalColumnNameFromParams([Constant.Properties.EMAIL, Constant.Properties.CONFIRMED ]))
                .HasColumnOrder(order++)
                .IsRequired()
                .HasDefaultValue(false);

            e.Property(x => x.PasswordHash)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Properties.PASSWORD]))
                .HasMaxLength(Constant.Max.Password)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasMany(x => x.EnumerableUserClaim)
                .WithOne(x => x.EntityUser)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.USER, Constant.Entity.USER, Constant.Entity.CLAIM ]));

            e.HasMany(x => x.EnumerableUserRole)
                .WithOne(x => x.EntityUser)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.USER, Constant.Entity.USER, Constant.Entity.ROLE]));

            e.HasMany(x => x.EnumerableUserLogin)
                .WithOne(x => x.EntityUser)
                .HasForeignKey(x => x.UserId)
                .HasPrincipalKey(x => x.Id)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.USER, Constant.Entity.USER, Constant.Entity.LOGIN]));

            #endregion
        }
    }
}
