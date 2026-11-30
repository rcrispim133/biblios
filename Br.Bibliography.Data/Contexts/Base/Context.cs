using Br.Bibliography.Data.Builders.Impl;
using Br.Bibliography.Model.Entities.Base;
using Br.Bibliography.Model.Entities.Impl;
using Br.Bibliography.Util.Constants.Base;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using EntityState = Br.Bibliography.Model.Entities.Impl.EntityState;

namespace Br.Bibliography.Data.Contexts.Base
{
    public abstract class Context<TEntity> : IContext<TEntity> where TEntity : class, IEntity<TEntity>
    {
        #region Context

        public abstract DbSet<TEntity> DbSet { get; init; }

        public abstract DatabaseFacade Database { get; init; }

        public abstract Func<int> SaveChanges { get; init; }

        #endregion
    }

    public class Context : IdentityDbContext<
        EntityUser,
        EntityRole,
        int,
        EntityUserClaim,
        EntityUserRole,
        EntityUserLogin,
        IdentityRoleClaim<int>,
        IdentityUserToken<int>,
        IdentityUserPasskey<int>>
    {
        #region CONSTRUCTOR

        public Context() { }

        #endregion

        #region Singleton

        private static Context? _context = null;

        public static Context CreateContext() => _context = _context ?? new Context();

        #endregion

        #region DbSets

        public DbSet<EntityAuthor> DbSetAuthor { get; set; }

        public DbSet<EntityBiblio> DbSetBiblio { get; set; }

        public DbSet<EntityBiblioAuthor> DbSetBiblioAuthor { get; set; }

        public DbSet<EntityBiblioImage> DbSetBiblioImage { get; set; }

        public DbSet<EntityBiblioLecture> DbSetBiblioLecture { get; set; }

        public DbSet<EntityCity> DbSetCity { get; set; }

        public DbSet<EntityCountry> DbSetCountry { get; set; }

        public DbSet<EntityCourse> DbSetCourse { get; set; }

        public DbSet<EntityCredit> DbSetCredit { get; set; }

        public DbSet<EntityCycle> DbSetCycle { get; set; }

        public DbSet<EntityDetail> DbSetDetail { get; set; }

        public DbSet<EntityDisclaimer> DbSetDisclaimer { get; set; }

        public DbSet<EntityDuration> DbSetDuration { get; set; }

        public DbSet<EntityEdition> DbSetEdition { get; set; }

        public DbSet<EntityEffort> DbSetEffort { get; set; }

        public DbSet<EntityImage> DbSetImage { get; set; }

        public DbSet<EntityLanguage> DbSetLanguage { get; set; }

        public DbSet<EntityLecture> DbSetLecture { get; set; }

        public DbSet<EntityLectureCourse> DbSetLectureCourse { get; set; }

        public DbSet<EntityLecturePre> DbSetLecturePre { get; set; }

        public DbSet<EntityLectureTeacher> DbSetLectureTeacher { get; set; }

        public DbSet<EntityLine> DbSetLine { get; set; }

        public DbSet<EntityPeriod> DbSetPeriod { get; set; }

        public DbSet<EntityPre> DbSetPre { get; set; }

        public DbSet<EntityPublisher> DbSetPublisher { get; set; }

        public DbSet<EntityRole> DbSetRole => Roles;

        public DbSet<EntitySection> DbSetSection { get; set; }

        public DbSet<EntityState> DbSetState { get; set; }

        public DbSet<EntityTeacher> DbSetTeacher { get; set; }

        public DbSet<EntityTitle> DbSetTitle { get; set; }

        public DbSet<EntityTitleBiblio> DbSetTitleBiblio { get; set; }

        public DbSet<EntityTitleUrl> DbSetTitleUrl { get; set; }

        public DbSet<EntityType> DbSetType { get; set; }

        public DbSet<EntityUnit> DbSetUnit { get; set; }

        public DbSet<EntityUrl> DbSetUrl { get; set; }

        public DbSet<EntityUser> DbSetUser => Users;

        public DbSet<EntityUserClaim> DbSetUserClaim => UserClaims;

        public DbSet<EntityUserLogin> DbSetUserLogin => UserLogins;

        public DbSet<EntityUserRole> DbSetUserRole => UserRoles;

        public DbSet<EntityWork> DbSetWork { get; set; }

        public DbSet<EntityYear> DbSetYear { get; set; }

        #endregion

        #region Configure

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string basePath = Path.GetFullPath(Constant.Default.RelativePathDatabaseName);
            if (!Directory.Exists(basePath)) Directory.CreateDirectory(basePath);
            string filePath = $"{basePath}/{Constant.Default.DatabaseName}";
            string connectionString = $"Data Source={filePath}";
            optionsBuilder.UseSqlite(connectionString);
        }

        #endregion

        #region MODEL CREATING

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // TODO: DONT RUN THAT

            #region Builders

            BuilderAuthor.Singleton.Build(builder);
            BuilderBiblio.Singleton.Build(builder);
            BuilderBiblioAuthor.Singleton.Build(builder);
            BuilderBiblioImage.Singleton.Build(builder);
            BuilderBiblioLecture.Singleton.Build(builder);
            BuilderCity.Singleton.Build(builder);
            BuilderCountry.Singleton.Build(builder);
            BuilderCourse.Singleton.Build(builder);
            BuilderCredit.Singleton.Build(builder);
            BuilderCycle.Singleton.Build(builder);
            BuilderDetail.Singleton.Build(builder);
            BuilderDetail.Singleton.Build(builder);
            BuilderDisclaimer.Singleton.Build(builder);
            BuilderDuration.Singleton.Build(builder);
            BuilderEdition.Singleton.Build(builder);
            BuilderEffort.Singleton.Build(builder);
            BuilderImage.Singleton.Build(builder);
            BuilderLanguage.Singleton.Build(builder);
            BuilderLecture.Singleton.Build(builder);
            BuilderLectureCourse.Singleton.Build(builder);
            BuilderLecturePre.Singleton.Build(builder);
            BuilderLectureTeacher.Singleton.Build(builder);
            BuilderLine.Singleton.Build(builder);
            BuilderPeriod.Singleton.Build(builder);
            BuilderPre.Singleton.Build(builder);
            BuilderPublisher.Singleton.Build(builder);
            BuilderRole.Singleton.Build(builder);
            BuilderSection.Singleton.Build(builder);
            BuilderState.Singleton.Build(builder);
            BuilderTeacher.Singleton.Build(builder);
            BuilderTitle.Singleton.Build(builder);
            BuilderTitleBiblio.Singleton.Build(builder);
            BuilderTitleUrl.Singleton.Build(builder);
            BuilderType.Singleton.Build(builder);
            BuilderUnit.Singleton.Build(builder);
            BuilderUrl.Singleton.Build(builder);
            BuilderUser.Singleton.Build(builder);
            BuilderUserClaim.Singleton.Build(builder);
            BuilderUserLogin.Singleton.Build(builder);
            BuilderUserRole.Singleton.Build(builder);
            BuilderWork.Singleton.Build(builder);
            BuilderYear.Singleton.Build(builder);

            #endregion
        }

        #endregion
    }
}