using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.People
{
    public class GetPeopleByIdUseCase
    {
        private readonly IPeopleRepository _peopleRepository;

        public GetPeopleByIdUseCase(IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task<Domain.Entities.People?> ExecuteAsync(int id)
        {
            return await _peopleRepository.GetByIdAsync(id);
        }
    }
}