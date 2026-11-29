using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderState : Base.Builder
    {
        #region Constructor

        private BuilderState() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderState();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.STATE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<Model.Entities.Impl.EntityState>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyCountry)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.STATE, Constant.Entity.COUNTRY]))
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

            e.Property(x => x.KeyCountry)
                .HasColumnName(Fluent.TextColumnNameFromParams([Constant.Entity.COUNTRY]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityCountry)
                .WithMany(x => x.EnumerableStates)
                .HasForeignKey(x => x.KeyCountry)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.STATE, Constant.Entity.COUNTRY]));

            e.HasMany(x => x.EnumerableCity)
                .WithOne(x => x.EntityState)
                .HasForeignKey(x => x.KeyState)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.STATE, Constant.Entity.CITY]));

            #endregion
        }
    }
}
