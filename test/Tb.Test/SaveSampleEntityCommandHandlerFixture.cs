using Db2Api.Application;
using Db2Api.Core;
using Moq;
using Tb.Database.EntityFramework;

namespace Db2Api.Test
{
    public class SaveSampleEntityCommandHandlerFixture
    {
        private readonly Mock<IRdbmsDataStore> _dataStore;
        private readonly Mock<IContext> _context;
        private readonly Mock<IRepository<Product, Guid>> _repository;

        public SaveSampleEntityCommandHandlerFixture()
        {
            _dataStore = new Mock<IRdbmsDataStore>();
            _context = new Mock<IContext>();
            _repository = new Mock<IRepository<Product, Guid>>();
        }

        public SaveSampleEntityCommandHandlerFixture Setup()
        {
            // _repository.Setup(x => x.AddAsync(It.IsAny<SampleEntity>()))
            //     .Returns(Task.CompletedTask);

            _context.Setup(x => x.SaveChangesAsync(default))
                .ReturnsAsync(1);

            _dataStore.Setup(x => x.GetRepository<Product, Guid>())
                .Returns(_repository.Object);

            return this;
        }

        public AddProductCommandHandler CreateSut()
        {
            return new AddProductCommandHandler(_dataStore.Object, null);
        }
    }
}