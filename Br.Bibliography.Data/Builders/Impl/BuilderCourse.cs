using Br.Bibliography.Data.Builders.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Br.Bibliography.Util.Fluent.Base;
using Microsoft.EntityFrameworkCore;

namespace Br.Bibliography.Data.Builders.Impl
{
    public class BuilderCourse : Base.Builder
    {
        #region Constructor

        private BuilderCourse() { }

        #endregion

        #region Factory

        private static IBuilder CreateSingleton() => new BuilderCourse();

        #endregion

        #region Singleton

        private static IBuilder? _builder = null;

        public static IBuilder Singleton => _builder = _builder ?? CreateSingleton();

        #endregion

        #region Fluent

        public override string[] EntityNameParts => [Constant.Entity.COURSE];

        #endregion

        public override void Build(ModelBuilder builder)
        {
            #region Entity

            var e = builder.Entity<EntityCourse>();

            #endregion

            #region Table

            e.ToTable(Fluent.TableNameFromParams(EntityNameParts));

            #endregion

            #region Keys

            e.HasKey(x => x.Key).HasName(Fluent.PrimaryKeyConstraintFromParams(EntityNameParts));

            #endregion

            #region Index

            e.HasIndex(x => x.Key).HasDatabaseName(Fluent.PrimaryKeyIndexFromParams(EntityNameParts)).IsUnique();

            e.HasIndex(x => x.KeyUnit)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.COURSE, Constant.Entity.UNIT]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyPeriod)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.COURSE, Constant.Entity.PERIOD]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyCycle)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.COURSE, Constant.Entity.CYCLE]))
                .IsUnique(false);

            e.HasIndex(x => x.KeyDuration)
                .HasDatabaseName(Fluent.IndexDatabaseNameFromParams(
                    [Constant.Entity.COURSE, Constant.Entity.DURATION]))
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

            e.Property(x => x.KeyUnit)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.UNIT]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyPeriod)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.PERIOD]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyCycle)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.CYCLE]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.KeyDuration)
                .HasColumnName(Fluent.ForeignKeyColumnNameFromParams([Constant.Entity.DURATION]))
                .HasColumnOrder(order++)
                .IsRequired();

            e.Property(x => x.Text)
                .HasColumnName(Fluent.TextColumnNameFromParams(EntityNameParts))
                .HasMaxLength(Constant.Max.Text)
                .HasColumnOrder(order++)
                .IsRequired();

            #endregion

            #region Relationships

            e.HasOne(x => x.EntityUnit)
                .WithMany(x => x.EnumerableCourse)
                .HasForeignKey(x => x.KeyUnit)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.COURSE, Constant.Entity.UNIT]));

            e.HasOne(x => x.EntityPeriod)
                .WithMany(x => x.EnumerableCourse)
                .HasForeignKey(x => x.KeyPeriod)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.COURSE, Constant.Entity.PERIOD]));

            e.HasOne(x => x.EntityCycle)
                .WithMany(x => x.EnumerableCourse)
                .HasForeignKey(x => x.KeyCycle)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.COURSE, Constant.Entity.CYCLE]));

            e.HasOne(x => x.EntityDuration)
                .WithMany(x => x.EnumerableCourse)
                .HasForeignKey(x => x.KeyDuration)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.COURSE, Constant.Entity.DURATION]));

            e.HasMany(x => x.EnumerableLectureCourse)
                .WithOne(x => x.EntityCourse)
                .HasForeignKey(x => x.KeyCourse)
                .HasPrincipalKey(x => x.Key)
                .HasConstraintName(Fluent.ForeignKeyConstraintNameFromParams([Constant.Entity.COURSE, Constant.Entity.LECTURE, Constant.Entity.COURSE]));

            #endregion
        }
    }
}