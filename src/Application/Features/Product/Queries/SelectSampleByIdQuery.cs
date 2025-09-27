using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application
{
    /// <summary>
    /// Get sample data by id request
    /// </summary>
    /// <remarks></remarks>
    /// <param name="id">Sample Id</param>
    public record SelectProductByIdQuery(Guid id) : IRequest<ProductDto>;

    public record SelectProductsQuery : IRequest<IEnumerable<ProductDto>>;

    /// <summary>
    /// Select tour by id request handler
    /// </summary>
    public class SelectProductsHandler : IRequestHandler<SelectProductByIdQuery, ProductDto>,
        IRequestHandler<SelectProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IRepository<Product, Guid> _repository;

        public SelectProductsHandler(IRdbmsDataStore rdbmsDataStore)
        {
            _repository = rdbmsDataStore.GetRepository<Product, Guid>();
        }

        public async Task<ProductDto> Handle(SelectProductByIdQuery request, CancellationToken cancellationToken)
        {
            var dao = await _repository.GetFirstOrDefaultAsync(x => x.Id == request.id
                , cancellationToken: cancellationToken);

            return new ProductDto
            {
                Id = dao.Id,
                ProductName = dao.ProductName,
            };
        }

        public async Task<IEnumerable<ProductDto>> Handle(SelectProductsQuery request,
            CancellationToken cancellationToken)
        {
            var data = await _repository
                .GetAllAsync(withNoTracking: true, cancellationToken: cancellationToken);

            return data.Select(d => new ProductDto()
                { ProductName = d.ProductName, Tags = d.Tags, Description = d.Description });
        }
    }
}