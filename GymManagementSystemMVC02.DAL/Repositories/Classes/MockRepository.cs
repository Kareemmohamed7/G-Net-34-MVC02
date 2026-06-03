using GymManagementSystemMVC02.DAL.Models;
using GymManagementSystemMVC02.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemMVC02.DAL.Repositories.Classes
{
    public class MockRepository : IPlanRepository
    {
        public Task<int> AddAsync(Plan plan)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(Plan plan)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        //public Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        //{
        //    List<Plan> plans = new List<Plan>()
        //    {
        //        new(){ Name="Test"}
        //    };
        //    return plans;

        //}

        public Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(Plan plan)
        {
            throw new NotImplementedException();
        }
    }
}
