using CoreApiForAngular.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoreApiForAngular.Models.Configurations
{
    public class CategoryConfiguration : BaseConfiguration<Category>    
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            base.Configure(builder);
        }
    }
}
