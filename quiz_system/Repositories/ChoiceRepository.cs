using quiz_system.Data;
using quiz_system.Interfaces;
using quiz_system.Models;

namespace quiz_system.Repositories;

public class ChoiceRepository : GeneralRepository<Choice> , IChoiceRepository
{
    public ChoiceRepository(ApplicationDbContext context) : base(context)
    {

    }
}
