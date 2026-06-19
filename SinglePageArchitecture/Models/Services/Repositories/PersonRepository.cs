using Microsoft.EntityFrameworkCore;
using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Frameworks;
using SinglePageArchitecture.Models.DomainModels.PersonAggregates;
using SinglePageArchitecture.Models.Services.Contracts;
using System.Net;

namespace SinglePageArchitecture.Models.Services.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public PersonRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public async Task<IResponse<Person>> Insert(Person person)
        {
            try
            {
                _context.Set<Person>().Add(person);
                await _context.SaveChangesAsync();
                return new Response<Person>
                    (
                       true,
                       HttpStatusCode.Created,
                       ResponseMessages.SuccessfullOperation,
                       person
                    );
            }
            catch (Exception)
            {
                return new Response<Person>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- Update() -]
        public async Task<IResponse<Person>> UpdateAsync(Person person)
        {
            try
            {
                var existingPerson = await _context.Set<Person>().FindAsync(person.Id);

                _context.Entry(existingPerson!).CurrentValues.SetValues(person);
                await _context.SaveChangesAsync();
                return new Response<Person>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       person
                    );
            }
            catch (Exception)
            {
                return new Response<Person>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<Person>> DeleteAsync(Person person)
        {
            try
            {
                _context.Entry(person).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                return new Response<Person>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       person
                    );
            }
            catch (Exception)
            {
                return new Response<Person>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }

        #endregion

        #region [- SelectAll() -]
        public async Task<IResponse<IEnumerable<Person>>> SelectAll()
        {
            try
            {
                var person = await _context.Set<Person>().AsNoTracking().ToListAsync();
                return new Response<IEnumerable<Person>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       person
                    );
            }
            catch (Exception)
            {
                return new Response<IEnumerable<Person>>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- SelectById() -]
        public async Task<IResponse<Person>> SelectById(Person person)
        {
            try
            {
                var responseValue = await _context.Set<Person>().FindAsync(person.Id);
                return responseValue is null ?
                    new Response<Person>
                    (
                        false,
                        HttpStatusCode.UnprocessableContent,
                        ResponseMessages.NullInput,
                        null
                    ) :
                    new Response<Person>
                    (
                        true,
                        HttpStatusCode.OK,
                        ResponseMessages.SuccessfullOperation,
                        responseValue
                    );
            }
            catch (Exception)
            {
                return new Response<Person>
                    (
                       false,
                       HttpStatusCode.UnprocessableContent,
                       ResponseMessages.NullInput,
                       null
                    );
            }
        }
        #endregion
    }
}
