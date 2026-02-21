using AirportManagementSystemASPMVC.Models.ViewModels;

namespace AirportManagementSystemASPMVC.Core.Interfaces
{
    public interface IHomeService
    {
        Task<HomeViewModel> GetHomePageDataAsync();
    }
}
