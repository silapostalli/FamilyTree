using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FamilyTree.Models
{
    public class FamilyMember
    {
        [Key]
        public int MemberID { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }
        [Required, MaxLength(50)]
        public string LastName { get; set; }

        public DateTime? DateOfBirth { get; set; }
        [MaxLength(10)]
        public string Gender { get; set; }

        // Aile üyesini kimin eklediği (Foreign Key)
        // ...
        public int OwnerUserID { get; set; } // Önceki adı AddedByUserID idi.
        [ForeignKey("OwnerUserID")]
        public virtual User OwnerUser { get; set; }
        // ...
    }
}