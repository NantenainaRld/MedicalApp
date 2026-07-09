using System.Collections.Generic;
using System.Threading.Tasks;

namespace MedicalApp.API.Services
{
    public interface IDashboardService
    {
        Task<object> GetDashboardStatsAsync();
        Task<IEnumerable<object>> GetDailyTrendsAsync(int days);
        Task<IEnumerable<object>> GetTopMedecinsAsync(int limit);
        Task<object> GetHospitalisationsStatsAsync();
    }
}
