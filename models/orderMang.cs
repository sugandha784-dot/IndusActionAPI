using Microsoft.EntityFrameworkCore;

using System;

using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

using System.Linq;

using System.Threading.Tasks;

namespace IndusActionAPI.models
{
    public class orderMang
    {
        [Key]
        public int Id { get; set; }  //Unique Identifier

        [StringLength(100)]
        public string? ProductName { get; set; } = "";      //Name of the product

        [StringLength(50)]
        public string? Category { get; set; } = "";   //Product category to group 


        [StringLength(50)]
        public string? Status { get; set; } = "pending";           // product status 

       
    }
}
