using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieApi.Persistence.Identity;

namespace MovieApi.Persistence.Context
{
    public class MovieContext:IdentityDbContext<AppUser>//app user bir tablo olmak zorunda değil
                                                        //appuser git ve miras aldığın hangi sınıftan
                                                        //miaras aldıysan bu sınıfa karşılık gelen ıdentity tablosuna dahil et
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //bağlanti adresi buraya yazılır
            optionsBuilder.UseSqlServer("Server=DESKTOP-JSHUUEK\\SQLEXPRESS;initial catalog=MovieContext;integrated" +
                " security=true;TrustServerCertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Review>()
                .HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(r=>r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        public DbSet<Category>Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Cast> Casts { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Tag> Tags { get; set; }

        public DbSet<Series> Serieses { get; set; }
    }
}
