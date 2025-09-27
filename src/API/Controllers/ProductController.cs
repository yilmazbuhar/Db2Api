using System.Net;
using Db2Api.Application;
using Microsoft.AspNetCore.Mvc;
using Tb.CacheRedis;
using Tb.ExceptionHandling;

namespace db2api.API
{
    [Route("api/[controller]/[action]")]
    public class ProductController : MediatrController
    {
        /// <summary>
        /// Get Product
        /// </summary>
        /// <remarks>Get Product By Id</remarks>
        /// <param name="id">Sample Id</param>
        /// <returns></returns>
        [ProducesResponseType(200, Type = typeof(ProductDto))]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok(await Mediator.Send(new SelectProductByIdQuery(id)));
        }
        
        /// <summary>
        /// Get all products
        /// </summary>
        /// <remarks>Get all products with any filter</remarks>
        /// <returns></returns>
        [ProducesResponseType(200, Type = typeof(List<ProductDto>))]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await Mediator.Send(new SelectProductsQuery()));
        }

        /// <summary>
        /// Save Product
        /// </summary>
        /// <remarks>Save product data</remarks>
        /// <param name="name">Name value of sample data</param>
        /// <returns></returns>
        [ProducesResponseType(200, Type = typeof(Guid))]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddProductCommand saveSampleEntityCommand)
        {
            return Ok(await Mediator.Send(saveSampleEntityCommand));
        }
        
        /// <summary>
        /// Save Product
        /// </summary>
        /// <remarks>Save product data</remarks>
        /// <param name="name">Name value of sample data</param>
        /// <returns></returns>
        [ProducesResponseType(200, Type = typeof(bool))]
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateProductPriceCommand updateProductPriceCommand)
        {
            return Ok(await Mediator.Send(updateProductPriceCommand));
        }
    }
}