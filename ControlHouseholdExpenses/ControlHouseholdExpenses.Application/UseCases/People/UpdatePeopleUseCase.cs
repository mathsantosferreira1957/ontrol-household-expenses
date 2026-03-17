using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.Transaction
{
    public class UpdatePeopleUseCase
    {
        private readonly IPeopleRepository _peopleRepository;


        public UpdatePeopleUseCase(
            IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task<bool> ExecuteAsync(int id, UpdatePeopleDto dto)
        {

            var people = await _peopleRepository.GetByIdAsync(id);

            if (people == null)
                throw new ArgumentException("Pessoa não encontrada.");

            people.Update(
                dto.Name.Trim(),
                dto.Age
            );

            await _peopleRepository.UpdateAsync(people);

            return true;
        }
    }
}