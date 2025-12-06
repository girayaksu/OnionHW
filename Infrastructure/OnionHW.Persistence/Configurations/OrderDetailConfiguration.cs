using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnionHW.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHW.Persistence.Configurations
{
    public class OrderDetailConfiguration : BaseConfiguration<OrderDetail>
    {
        public override void Configure(EntityTypeBuilder<OrderDetail> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => new
            {
                x.OrderId,
                x.ProductId
            }).IsUnique();

        }
    }
}
