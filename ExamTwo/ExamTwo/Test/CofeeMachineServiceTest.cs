/*
using ExamTwo.Service;
using ExamTwo.Service.DTO;
using Mapster;
using Moq;
using NUnit.Framework;


namespace ExamTwo.Test
{
    [TestFixture]
    public class CoffeMachineServiceTest
    {
        private Mock<_db> _dbMock;
    

        private ICoffeMachine _service = null!;

        [SetUp]
        public void SetUp()
        {
            var config = TypeAdapterConfig.GlobalSettings;

            _dbMock = new Mock<_db>();
            _service = new CoffeMachineService(
                _CoffeMachineService.Object);
        }

        [Test]
        public async Task ByCoffee_DoesNotHave_Coins_ThrowsNotFound()
        {


        }

        private static OrderRequest BuildValidOrderRequest()
        {
            return new OrderRequest
            {
                
            };
        }
        private static Payment BuildValidPayment() 
        {
            return new Payment
            {
                Change = 500,
                Message = "No me dio tiempo para esto"
            };
        }
    }
}
*/

