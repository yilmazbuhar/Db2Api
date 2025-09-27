using Db2Api.Core;
using MediatR;
using Tb.Database.EntityFramework;

namespace Db2Api.Application
{
    /// <summary>
    /// Save Product Model
    /// </summary>
    public class AddProductCommand : IRequest<Guid>
    {
        /// <summary>
        /// Product Name
        /// </summary>
        public string ProductName { get; set; }
        
        /// <summary>
        /// Products tags, comma seperated
        /// </summary>
        public string Tags { get; set; }
        
        /// <summary>
        /// Product html description
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// Product price
        /// </summary>
        public decimal Price { get; set; }
    }

    /// <summary>
    /// Save tour to db
    /// </summary>
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand, Guid>
    {
        private readonly IRdbmsDataStore _rdbmsDataStore;
        private readonly IRepository<Product, Guid> _repository;
        private readonly IPublisher _publisher;

        public AddProductCommandHandler(
            IRdbmsDataStore rdbmsDataStore, 
            IPublisher publisher)
        {
            _rdbmsDataStore = rdbmsDataStore;
            _publisher = publisher;
            _repository = rdbmsDataStore.GetRepository<Product, Guid>();
        }

        public async Task<Guid> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            Product entity = new()
            {
                ProductName = request.ProductName,
                Description = request.Description,
                Price = request.Price,
                Tags = request.Tags
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _rdbmsDataStore.SaveChangesAsync();

            return entity.Id;
        }
    }
}