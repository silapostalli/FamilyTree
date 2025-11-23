using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FamilyTree.Models
{
    // Password Reset Tokens tablosuna karşılık gelir.
    public class PasswordResetToken
    {
        [Key]
        public int TokenID { get; set; }

        // İlişkili Kullanıcı (Foreign Key)
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        [Required]
        [MaxLength(255)]
        public string ResetToken { get; set; } // E-posta ile gönderilen benzersiz token

        [Required]
        public DateTime ExpiryDate { get; set; } // Token'ın geçerlilik süresi

        public bool IsUsed { get; set; } = false; // Token kullanıldı mı?

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}