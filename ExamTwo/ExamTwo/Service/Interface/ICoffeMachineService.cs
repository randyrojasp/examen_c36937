using ExamTwo.Controllers;
using ExamTwo.Service.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ExamTwo.Service.Interface
{
    public interface ICoffeMachineService
    {
        Task<string> ByCoffee(OrderRequest request);
        Task<Dictionary<string, int>> GetCoffeePrices();
        Task<Dictionary<string, int>> GetCoffeePricesInCents();
        Task<Dictionary<int, int>> GetQuantity();
    }
}
