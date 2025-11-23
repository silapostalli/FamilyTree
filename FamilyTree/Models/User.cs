using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; // Navigation property'ler için

namespace FamilyTree.Models
{
    public class User
    {
        [Key] // Birincil Anahtar (Primary Key)
        public int UserID { get; set; }

        [Required, MaxLength(50)]
        [Index(IsUnique = true)] // EF 6'da benzersizliği belirtmenin yollarından biri
        public string Username { get; set; }

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } // Şifrenin hash'lenmiş hali

        [Required, MaxLength(100)]
        [Index(IsUnique = true)]
        public string Email { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }
        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required, MaxLength(20)]
        [Index(IsUnique = true)]
        public string IDNumber { get; set; } // TC Kimlik No/Benzersiz Kimlik

        public DateTime? DateOfBirth { get; set; }
        [MaxLength(10)]
        public string Gender { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        // ...
        public bool IsActive { get; set; } = true;
        // ********* YENİ EKLENECEK SATIRLAR *********
        // User'ın kaydettiği tüm aile üyeleri (FamilyMember tablosuna ilişki)
        public virtual ICollection<FamilyMember> FamilyMembers { get; set; }

        // User'ın oluşturduğu tüm ilişkiler (Relationship tablosuna ilk taraf olarak)
        public virtual ICollection<Relationship> RelationshipsAsUser { get; set; }

        // User'ın ilişki kurduğu kişiler (Relationship tablosuna ikinci taraf olarak)
        public virtual ICollection<Relationship> RelationshipsAsRelatedPerson { get; set; }
        // ********************************************
    }
}