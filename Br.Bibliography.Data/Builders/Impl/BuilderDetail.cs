using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderDetail : Base.Builder
    {
        #region Constructor

        private BuilderDetail() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderDetail();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.DETAIL];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityDetail>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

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

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Detail

            e.HasMany(x => x.EnumerableSection)
                .WithOne(x => x.EntityDetail)
                .HasForeignKey(x => x.KeyDetail)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.DETAIL, Constant.Entity.SECTION]));

            #endregion
        }
    }
}
