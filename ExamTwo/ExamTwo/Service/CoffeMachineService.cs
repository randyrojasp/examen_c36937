using ExamTwo.Controllers;
using ExamTwo.Service.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using static ExamTwo.Service.CoffeMachineService;
using Microsoft.AspNetCore.Http;
using ExamTwo.Service.DTO;


namespace ExamTwo.Service
{
    public class CoffeMachineService: ICoffeMachineService
    {

        private readonly Database _db;

        public CoffeMachineService(Database db)
        {
            _db = db;
        }

        private void validatorOrder(OrderRequest request)
        { 
            if (request.Order == null || request.Order.Count == 0)
                throw new ArgumentException("Ordem vacia");

            if (request.Payment.TotalAmount <= 0)
                throw new ArgumentException("Dinero insuficiente ");
        }

        private int TotalPayment(OrderRequest request) {
            return request.Order.Sum(o => _db.keyValues2.First(c => c.Key == o.Key).Value * o.Value);
        }

        private string ValidatorStock(Dictionary<string, int> Order) 
        {
            var result= "";
            foreach (var cafe in Order)
            {
                var selected = _db.keyValues.First(c => c.Key == cafe.Key).Key;
                if (cafe.Value > _db.keyValues[selected])
                {
                    result = $"No hay suficientes {selected} en la máquina.";
                    return result;
                }
                _db.keyValues[selected] -= cafe.Value;
            }
            return result;

        }

        private ChangeDTO CalculateTotalChange(int TotalAmount, int totalPayment) 
        {
            return new ChangeDTO { 
                Change = TotalAmount - totalPayment,
                Message = $"Su vuelto es de: {TotalAmount - totalPayment} colones. Desglose:"
            };
        }
        private ChangeDTO CalculateTotalCoins(ChangeDTO changeData)
        {
            foreach (var coin in _db.keyValues3.Keys.OrderByDescending(c => c))
            {
                var count = Math.Min(changeData.Change / coin, _db.keyValues3[coin]);
                if (count > 0)
                {
                    changeData.Message += $" {count} moneda de {coin},  ";
                    changeData.Change -= coin * count;
                }
            }
            return changeData;
        }
        public async Task<string> ByCoffee(OrderRequest request) 
        {
            validatorOrder(request);
            var totalPayment = TotalPayment(request);

            if (request.Payment.TotalAmount < totalPayment)
            {
                throw new ArgumentNullException("Dinero insuficiente ");
            }
            if (ValidatorStock(request.Order) != "") {
                return ValidatorStock(request.Order);
            }

            var changeData = CalculateTotalChange(request.Payment.TotalAmount, totalPayment);

            changeData = CalculateTotalCoins(changeData);


            if (changeData.Change > 0)
            {
                throw new Exception("No hay suficiente cambio en la máquina.");
            }

            return changeData.Message;
        }

        public async Task<Dictionary<string, int>> GetCoffeePrices() 
        {
            return _db.keyValues;
        }
        
        public async Task<Dictionary<string, int>> GetCoffeePricesInCents() 
        {
            return _db.keyValues2;
        }

        public async Task<Dictionary<int, int>> GetQuantity()
        {
            return _db.keyValues3;
        }
    }
}
