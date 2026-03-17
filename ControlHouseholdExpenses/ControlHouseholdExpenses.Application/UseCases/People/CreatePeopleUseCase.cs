using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.People
{
    public class CreatePeopleUseCase
    {
        private readonly IPeopleRepository _peopleRepository;

        public CreatePeopleUseCase(IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task ExecuteAsync(CreatePeopleDto dto)
        {
            var people = new Domain.Entities.People(dto.Name.Trim(), dto.Age);

            await _peopleRepository.AddAsync(people);
        }
    }
}