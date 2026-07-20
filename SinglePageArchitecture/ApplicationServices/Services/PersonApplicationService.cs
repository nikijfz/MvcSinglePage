using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.Models.DomainModels.PersonAggregates;
using SinglePageArchitecture.ApplicationServices.Dtos.PersonDtos;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Models.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using System.Net;

namespace SinglePageArchitecture.ApplicationServices.Services
{
    public class PersonApplicationService : IPersonApplicationService
    {
        #region [- Private Fields -]
        private readonly IPersonRepository _personRepository;
        #endregion

        #region [- Ctor() -]
        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        #endregion

        #region [- PostAsync() -]
        public async Task<IResponse<PostPersonDto>> PostAsync(PostPersonDto postPersonDto)
        {
            if (postPersonDto == null)
            {
                return new Response<PostPersonDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }
            else
            {
                var person = new Person()
                {
                    GuidKey = postPersonDto.GuidKey,
                    FirstName = postPersonDto.FirstName,
                    LastName = postPersonDto.LastName
                };
                var response = await _personRepository.Insert(person);

                if (!response.IsSuccessful)
                {
                    return new Response<PostPersonDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<PostPersonDto>
               (
                  true,
                  HttpStatusCode.Created,
                  ResponseMessages.SuccessfullOperation,
                  postPersonDto
               );
                }
            }
        }
        #endregion

        #region [- PutAsync() -]
        public async Task<IResponse<PutPersonDto>> PutAsync(PutPersonDto putPersonDto)
        {
            if (putPersonDto is null)
            {
                return new Response<PutPersonDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            else
            {
                var person = new Person()
                {
                    Id = putPersonDto.Id,
                    FirstName = putPersonDto.FirstName,
                    LastName = putPersonDto.LastName
                };
                var response = await _personRepository.UpdateAsync(person);

                if (!response.IsSuccessful)
                {
                    return new Response<PutPersonDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<PutPersonDto>
                  (
                     true,
                     HttpStatusCode.OK,
                     ResponseMessages.SuccessfullOperation,
                     putPersonDto
                  );
                }
            }
        }
        #endregion

        #region [- DeleteAsync() -]
        public async Task<IResponse<DeletePersonDto>> DeleteAsync(DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto is null || deletePersonDto.Id == Guid.Empty)
            {
                return new Response<DeletePersonDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }
            else
            {
                var person = new Person()
                {
                    Id = deletePersonDto.Id
                };
                var response = await _personRepository.DeleteAsync(person);

                if (!response.IsSuccessful)
                {
                    return new Response<DeletePersonDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<DeletePersonDto>
               (
                  true,
                  HttpStatusCode.OK,
                  ResponseMessages.SuccessfullOperation,
                  deletePersonDto
               );
                }
            }
        }
        #endregion

        #region [- GetAllAsync() -]
        public async Task<IResponse<List<GetAllPersonDto>>> GetAllAsync()
        {
            var persons = await _personRepository.SelectAll();
            if (!persons.IsSuccessful || persons.Value == null)
            {
                return new Response<List<GetAllPersonDto>>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            else
            {
                var result = persons.Value.Select(person => new GetAllPersonDto()
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName
                }).ToList();

                return new Response<List<GetAllPersonDto>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       result
                    );
            }
        }
        #endregion

        #region [- GetAsync() -]
        public async Task<IResponse<GetPersonDto>> GetByIdAsync(GetPersonDto getPersonDto)
        {
            var person = new Person()
            {
                Id = getPersonDto.Id
            };
            var response = await _personRepository.SelectById(person);

            if (!response.IsSuccessful || response.Value == null)
            {
                return new Response<GetPersonDto>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            var result = new GetPersonDto()
            {
                Id = response.Value!.Id,
                FirstName = response.Value.FirstName,
                LastName = response.Value.LastName
            };
            return new Response<GetPersonDto>
                (
                   true,
                   HttpStatusCode.OK,
                   ResponseMessages.SuccessfullOperation,
                   result
                );
        }
        #endregion
    }
}
