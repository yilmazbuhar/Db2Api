using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        /// <summary>
        /// Speficies product name
        /// </summary>
        public string ProductName { get; set; }
        
        /// <summary>
        /// Tags
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// Product description
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// Product Price
        /// </summary>
        public decimal Price { get; set; }
    }
}
