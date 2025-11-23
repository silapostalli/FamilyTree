using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace FamilyTree.Models
{
    // EF 6'da DbContext sınıfı System.Data.Entity'den gelir.
    public class DataContext : DbContext
    {
        // DefaultConnection, Web.config'deki bağlantı dizesinin adıdır.
        public DataContext() : base("DefaultConnection")
        {
        }

        // --- DbSet'ler (Veritabanı Tabloları) ---
        public DbSet<User> Users { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<Relationship> Relationships { get; set; }
        public DbSet<FamilyMember> FamilyMembers { get; set; }


        // Modellerin veritabanı ile eşleştirme kurallarını EF 6'ya göre özelleştirme
        // ... DataContext.cs dosyasında OnModelCreating metodunun içindekiler:
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // FamilyMember'daki Foreign Key ilişkisi
            // [Hata 45 ve 47 burada olabilir]
            modelBuilder.Entity<FamilyMember>()
                .HasRequired(m => m.OwnerUser)
                .WithMany(u => u.FamilyMembers) // User.cs'ye eklediğimiz FamilyMembers koleksiyonunu kullanıyoruz.
                .HasForeignKey(m => m.OwnerUserID)
                .WillCascadeOnDelete(true);

            // Relationships tablosundaki kendini referans alan (Self-Referencing) ilişkileri tanımlıyoruz.

            // 1. UserID ilişkisi (İlişkiyi Kuran) [Hata 38 ve 40 burada olabilir]
            modelBuilder.Entity<Relationship>()
                .HasRequired(r => r.User)
                .WithMany(u => u.RelationshipsAsUser) // User.cs'ye eklediğimiz RelationshipsAsUser koleksiyonunu kullanıyoruz.
                .HasForeignKey(r => r.UserID)
                .WillCascadeOnDelete(false);

            // 2. RelatedPersonID ilişkisi (İlişki Kurulan) [Hata 38 ve 40 burada olabilir]
            modelBuilder.Entity<Relationship>()
                .HasRequired(r => r.RelatedPerson)
                .WithMany(u => u.RelationshipsAsRelatedPerson) // User.cs'ye eklediğimiz RelationshipsAsRelatedPerson koleksiyonunu kullanıyoruz.
                .HasForeignKey(r => r.RelatedPersonID)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}