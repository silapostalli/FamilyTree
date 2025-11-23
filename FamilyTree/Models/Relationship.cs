using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FamilyTree.Models
{
    public class Relationship
    {
        [Key]
        public int RelationshipID { get; set; }

        // 1. İlişkiyi Kuran Kullanıcı (User)
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        // 2. İlişki Kurulan Kişi (Related Person) - Hata aldığınız alan budur!
        public int RelatedPersonID { get; set; }
        [ForeignKey("RelatedPersonID")]
        public virtual User RelatedPerson { get; set; }

        [Required]
        [MaxLength(50)]
        public string RelationType { get; set; } // 'Parent', 'Child', 'Spouse', etc.

        public DateTime? StartDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}