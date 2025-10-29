using Microsoft.EntityFrameworkCore;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Threading.Tasks;

/* Context objects allow querying and saving of data. It is created to coordinates Entity Framework functionality for a data model */

namespace IndusActionAPI.models
{
    public class ProductContext : DbContext
    {
        //this object is configuration of the context.

        public ProductContext(DbContextOptions<ProductContext> options)
        : base(options)
        {
        }

        public DbSet<orderMang> OrderMangs { get; set; } 
    }
}
