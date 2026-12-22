using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    [Table("client")]
    public class client
    {
        public client()
        {
            subscription = new HashSet<subscription>();
        }

        [Key]
        [Column("client_id")]
        public int client_id { get; set; }

        [Required]
        [StringLength(150)]
        [Column("full_name")]
        public string full_name { get; set; }

        [Column("birth_date")]
        public DateTime birth_date { get; set; }

        [StringLength(200)]
        [Column("contacts")]
        public string contacts { get; set; }

        [StringLength(1)]
        [Column("gender")]
        public string gender { get; set; }

        public virtual ICollection<subscription> subscription { get; set; }
    }
}