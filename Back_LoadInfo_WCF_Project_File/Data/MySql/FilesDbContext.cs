using Microsoft.EntityFrameworkCore;

namespace Back_LoadInfo_WCF_Project_File.Data.MySql
{
    public class FilesDbContext : DbContext
    {
        public FilesDbContext(DbContextOptions<FilesDbContext> options)
            : base(options) { }

        public DbSet<FileDocumentEntity> FileDocuments => Set<FileDocumentEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileDocumentEntity>()
                .HasIndex(x => x.Uuid)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
