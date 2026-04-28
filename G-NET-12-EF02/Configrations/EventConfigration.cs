using G_NET_12_EF02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Configrations
{
    internal class EventConfigration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.Parent).WithMany(e => e.Sessions).HasForeignKey(e => e.ParentId);

            builder.HasOne(e => e.Organizer).WithMany(o => o.Events).HasForeignKey(e => e.OrganizerId);

            builder.Property<DateTime>("CreationDate").HasDefaultValueSql("getdate()");
            builder.Property<DateTime>("ModifedDate").HasDefaultValueSql("getdate()");


        }
    }
}
