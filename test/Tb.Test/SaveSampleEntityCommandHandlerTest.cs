using Xunit;

namespace Db2Api.Test
{

    public class SaveSampleEntityCommandHandlerTest
    {
        //private readonly Mock<IRdbmsDataStore> _dataStore;
        //private readonly Mock<IContext> _context;
        //private readonly Mock<IRepository<SampleEntity, Guid>> _repository;

        //public SaveSampleEntityCommandHandlerTest()
        //{
        //    _dataStore = new Mock<IRdbmsDataStore>();
        //    _context = new Mock<IContext>();
        //    _repository = new Mock<IRepository<SampleEntity, Guid>>();
        //}

        [Fact]
        public async Task SaveSampleEntityCommandHandler_ReturnTrue_OnSuccess()
        {
            //Arange
            SaveSampleEntityCommandHandlerFixture saveSampleEntityCommandHandlerFixture =
                new SaveSampleEntityCommandHandlerFixture()
                .Setup();

            //var command = new SaveSampleEntityCommand(name: "TestVariable");
            var handler = saveSampleEntityCommandHandlerFixture.CreateSut(); //new SaveSampleEntityCommandHandler(_dataStore.Object);

            //Act
            //var result = await handler.Handle(command, default);

            //Assert
            //Assert.Equal(Guid.NewGuid(), result);
        }
    }
}