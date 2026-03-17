using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Domain.Common;
using ControlHouseholdExpenses.Domain.Entities;
using ControlHouseholdExpenses.Domain.Interfaces;

namespace ControlHouseholdExpenses.Application.UseCases.People
{
    public class GetAllPeopleUseCase
    {
        private readonly IPeopleRepository _peopleRepository;

        public GetAllPeopleUseCase(IPeopleRepository peopleRepository)
        {
            _peopleRepository = peopleRepository;
        }

        public async Task<PagedResult<Domain.Entities.People>> ExecuteAsync(PeopleFilterDto dto)
        {
            var filter = new PeopleFilter
            {
                id = dto.id,
                PageNumber = dto.PageNumber <= 0 ? 1 : dto.PageNumber,
                PageSize = dto.PageSize <= 0 ? 10 : dto.PageSize,
                Age = dto.Age,
                Status = dto.Status,
                Name = dto.Name
            };

            return await _peopleRepository.GetAllAsync(filter);
        }
    }
}