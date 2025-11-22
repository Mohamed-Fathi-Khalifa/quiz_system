using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories
{
    public class ResultRepository : GeneralRepository<Result> , IResultRepository
    {
        public ResultRepository(ApplicationDbContext context) : base(context) { }
    }
}
