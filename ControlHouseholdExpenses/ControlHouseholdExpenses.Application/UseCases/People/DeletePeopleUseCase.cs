using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.People
{
    public class DeletePeopleUseCase
    {
        private readonly IPeopleRepository _peopleRepository;

        public DeletePeopleUseCase(IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var people = await _peopleRepository.GetByIdAsync(id);

            if (people == null)
                return false;

            await _peopleRepository.DeleteAsync(people);
            return true;
        }
    }
}