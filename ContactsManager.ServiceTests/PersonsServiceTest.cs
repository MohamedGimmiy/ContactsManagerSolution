
using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using Xunit.Abstractions;
using AutoFixture;
using FluentAssertions;
using RepositoryContracts;
using Moq;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Serilog;

namespace CRUDTests
{
    public class PersonsServiceTest
    {
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsSorterService _personsSorterService;

        private readonly ITestOutputHelper _testOutputHelper;
        private readonly IPersonsRepository _personsRepository;
        private readonly Mock<IPersonsRepository> _personsRepositoryMock;
        private readonly IFixture _fixture;

        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {

            var diagnosticContextMock = new Mock<IDiagnosticContext>();
            var loggerMock = new Mock<ILogger<PersonsGetterService>>();
            _personsRepositoryMock = new Mock<IPersonsRepository>();

            _personsRepository = _personsRepositoryMock.Object;

            _personsGetterService = new PersonsGetterService(_personsRepository,
                loggerMock.Object,
                diagnosticContextMock.Object);
            _personsAdderService = new PersonsAdderService(_personsRepository,
                loggerMock.Object,
                diagnosticContextMock.Object);
            _personsUpdaterService = new PersonsUpdaterService(_personsRepository,
                loggerMock.Object,
                diagnosticContextMock.Object);
            _personsDeleterService = new PersonsDeleterService(_personsRepository,
                loggerMock.Object,
                diagnosticContextMock.Object);
            _personsSorterService = new PersonsSorterService(_personsRepository,
                loggerMock.Object,
                diagnosticContextMock.Object);
            _testOutputHelper = testOutputHelper;
            _fixture = new Fixture();
        }

        #region AddPerson
        [Fact]
        public async Task AddPerson_NullPerson_ToBeArgumentNullException()
        {
            //Arrange
            PersonAddRequest? personAddRequest = null;

            //Act
            Func<Task> action =  async () => await _personsAdderService.AddPerson(personAddRequest);

            await action.Should().ThrowAsync<ArgumentNullException>();
            //await Assert.ThrowsAsync<ArgumentNullException>
        }


        [Fact]
        public async Task AddPerson_PersonNameIsNull_ToBeArgumentException()
        {
            //Arrange
            PersonAddRequest? personAddRequest = _fixture
                .Build<PersonAddRequest>()
                .With(temp => temp.PersonName , null as string)
                .Create();


            Person person = personAddRequest.ToPerson();

            _personsRepositoryMock
                .Setup(temp => temp.AddPerson(It.IsAny<Person>()))
                .ReturnsAsync(person);


            //Act
            Func<Task> action = async () => await _personsAdderService.AddPerson(personAddRequest);

            await action.Should().ThrowAsync<ArgumentException>();

            //Act
            /*await Assert.ThrowsAsync<ArgumentException>(async ()
                => await _personsService.AddPerson(personAddRequest));*/

        }

        [Fact]
        public async Task AddPerson_FullPersonDetails_ToBeSuccessful()
        {
            //Arrange
            PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
                .With(temp => temp.Email, "email@example.com")
                .Create();

            Person person = personAddRequest.ToPerson();
            PersonResponse personResponseToBeExpected = person.ToPersonResponse();

            _personsRepositoryMock
                .Setup(temp => temp.AddPerson(It.IsAny<Person>()))
                .ReturnsAsync(person);
            //Act
            PersonResponse personResponseFromAdd = await  _personsAdderService.AddPerson(personAddRequest);
            //Assert
            personResponseToBeExpected.PersonID = personResponseFromAdd.PersonID;
            //Assert.True(personResponse.PersonID != Guid.Empty);
            personResponseFromAdd.PersonID.Should().NotBe(Guid.Empty);

           personResponseFromAdd.Should().Be(personResponseToBeExpected);
        }
        #endregion

        #region GetPersonByPersonID

        [Fact]
        public async Task GetPersonByPersonID_NullPersonID_ToBeNull()
        {
            //Arrange
            Guid? personID = null;

            //Act
            PersonResponse? personResponse = await _personsGetterService.GetPersonByPersonID(personID);

            //Assert.Null(personResponse);
            personResponse.Should().BeNull();
        }

        [Fact]
        public async Task GetPersonByPersonID_WithPersonID_ToBeSuccessful()
        {
            
            //Act
            Person person = _fixture
                .Build<Person>()
                .With(temp => temp.Email, "email@exampl.com")
                .With(temp => temp.Country, null as Country)
                .Create();

            PersonResponse personResponse_Expected = person.ToPersonResponse();

            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);

            PersonResponse personResponseFromGet = await _personsGetterService.GetPersonByPersonID(person.PersonID);

            //Assert.Equal(personResponse, personResponse1);
            personResponseFromGet.Should().Be(personResponse_Expected);

        }
        #endregion

        #region GetAllPersons
        [Fact]
            public async Task GetAllPersons_ToBeEmptyList()
            {

            _personsRepositoryMock.Setup(temp => temp.GetAllPersons()).ReturnsAsync(new List<Person>());
                List<PersonResponse> people =  await _personsGetterService.GetAllPersons();

            //Assert.Empty(people);
            people.Should().BeEmpty();
            }

        [Fact]
        public async Task GetAllPersons_WithFewPersons_ToBeSuccessful()
        {
            List<Person> persons = new List<Person>(){
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture.Build<Person>()
                .With(temp => temp.Email, "m2@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m3@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create()
                };

            
            

            List<PersonResponse> person_list_expected = persons
                .Select(temp => temp.ToPersonResponse())
                .ToList();



            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_list_expected)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            _personsRepositoryMock.Setup(temp => temp.GetAllPersons()).ReturnsAsync(persons);

            List<PersonResponse> person_list_from_get = await _personsGetterService.GetAllPersons();


            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in person_list_from_get)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            /*foreach (var person_response in person_list_from_add)
            {
                Assert.Contains(person_response, person_list_from_get);
            }*/
            person_list_from_get.Should().BeEquivalentTo(person_list_expected);

        }

        #endregion

        #region GetFilteredPersons
        [Fact]
        public  async Task GetFilteredPersons_EmptySearchText_ToBeSuccessful  ()
        {
            List<Person> persons = new List<Person>(){
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture.Build<Person>()
                .With(temp => temp.Email, "m2@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m3@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .Create()
                };
            List<PersonResponse> person_response_list_from_add = persons
                .Select(temp => temp.ToPersonResponse())
                .ToList();


            
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            _personsRepositoryMock
                .Setup(temp => temp.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            List<PersonResponse> person_list_from_search = await _personsGetterService.GetFilteredPersons(nameof(Person.PersonName),"");


            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in person_list_from_search)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            /*foreach (var person_response in person_response_list_from_add)
            {
                Assert.Contains(person_response, person_list_from_search);
            }*/

            person_list_from_search.Should().BeEquivalentTo(person_response_list_from_add);
        }


        [Fact]
        public async Task GetFilteredPersons_SearchByPersonName_ToBeSuccessful()
        {
            List<Person> persons = new List<Person>(){
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.PersonName, "mohamed")
                .Create(),
                _fixture.Build<Person>()
                .With(temp => temp.Email, "m2@yahoo.com")
                .With(temp => temp.PersonName, "mohanad")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m3@yahoo.com")
                .With(temp => temp.PersonName, "mido")
                .With(temp => temp.Country, null as Country)
                .Create()
                };
            List<PersonResponse> person_response_list_from_add = persons
                .Select(temp => temp.ToPersonResponse())
                .ToList();



            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            _personsRepositoryMock
                .Setup(temp => temp.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            List<PersonResponse> person_list_from_search = await _personsGetterService
                .GetFilteredPersons(nameof(Person.PersonName), "mo");


            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in person_list_from_search)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }

            /*foreach (var person_response in person_response_list_from_add)
            {
                Assert.Contains(person_response, person_list_from_search);
            }*/

            person_list_from_search.Should().BeEquivalentTo(person_response_list_from_add);
        }

        #endregion

        #region GetSortedPersons
        [Fact]
        public async Task GetSortedpersons_ToBeSuccessful()
        {
            List<Person> persons = new List<Person>(){
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.PersonName, "mohamed")
                .Create(),
                _fixture.Build<Person>()
                .With(temp => temp.Email, "m2@yahoo.com")
                .With(temp => temp.PersonName, "mohanad")
                .With(temp => temp.Country, null as Country)
                .Create(),
                _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m3@yahoo.com")
                .With(temp => temp.PersonName, "mido")
                .With(temp => temp.Country, null as Country)
                .Create()
                };
            List<PersonResponse> person_response_list_from_add = persons
                .Select(temp => temp.ToPersonResponse())
                .ToList();

             _personsRepositoryMock.Setup(temp => temp.GetAllPersons()).ReturnsAsync(persons);



            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse personResponse in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }
            List<PersonResponse> person_list = await _personsGetterService.GetAllPersons();
            List<PersonResponse> person_list_from_sort = await _personsSorterService.GetSortedPersons(
                person_list
                ,nameof(Person.PersonName)
                ,SortedOrderOptions.DESC);


            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse personResponse in person_list_from_sort)
            {
                _testOutputHelper.WriteLine(personResponse.ToString());
            }
            //person_response_list_from_add = person_response_list_from_add.OrderByDescending(temp => temp.PersonName).ToList();

            /* for (int i = 0; i < person_response_list_from_add.Count; i++)
             {
                 Assert.Equal(person_response_list_from_add[i], person_list_from_sort[i]);
             }*/

            //person_list_from_sort.Should().BeEquivalentTo(person_response_list_from_add);

            person_list_from_sort.Should().BeInDescendingOrder(temp => temp.PersonName);
        }
        #endregion

        #region UpdatePerson
        [Fact]
        public async Task UpdatePerson_NullPerson_ToBeArgumentNullException()
        {
            PersonUpdateRequest? personUpdateRequest = null;

             Func<Task> action =   async() =>
            {
                await _personsUpdaterService.updatePerson(personUpdateRequest);
            };
            await action.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task UpdatePerson_InvalidPersonID_ToBeArgumentException()
        {
            PersonUpdateRequest? personUpdateRequest = _fixture.Create<PersonUpdateRequest>();


            Func<Task> action = async () =>
            {
                await _personsUpdaterService.updatePerson(personUpdateRequest);

            };

            await action.Should().ThrowAsync<ArgumentException>();
            /*await Assert.ThrowsAsync<ArgumentException>( async() =>
            {
                await _personsService.updatePerson(personUpdateRequest);

            });*/

        }

        [Fact]
        public async Task UpdatePerson_PersonNameIsNull_ToBeArgumentException()
        {
            Person person = _fixture
                 .Build<Person>()
                 .With(temp => temp.PersonName, null as string)
                 .With(temp => temp.Email, "m@yahoo.com")
                 .With(temp => temp.Country, null as Country)
                 .With(temp => temp.Gender, "Male")
                .Create();

            PersonResponse person_response_from_add =  person.ToPersonResponse();

            PersonUpdateRequest personUpdateRequest = person_response_from_add.ToPersonUpdateRequest();
            personUpdateRequest.PersonName = null;

            /*await Assert.ThrowsAsync<ArgumentException>(async() =>
            {
                await _personsService.updatePerson(personUpdateRequest);
            });*/

            Func<Task> action = async () =>
            {
                await _personsUpdaterService.updatePerson(personUpdateRequest);
            };
            await action.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task UpdatePerson_PersonFullDetails_ToBeSuccessful()
        {
            Person person = _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Gender, "Male")
                .With(temp => temp.Country, null as Country)
                .Create();

            PersonResponse? person_response_expected = person.ToPersonResponse();

            PersonUpdateRequest personUpdateRequest = person_response_expected.ToPersonUpdateRequest();
            _personsRepositoryMock
                .Setup(temp => temp.UpdatePerson(It.IsAny<Person>()))
                .ReturnsAsync(person);
            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);
            
            PersonResponse personResponse_from_update = await  _personsUpdaterService.updatePerson(personUpdateRequest);



            //Assert.Equal(personResponse_from_update, person_response_from_get);

            personResponse_from_update.Should().Be(person_response_expected);
        }
        #endregion


        #region DeletePerson
        [Fact]
        public async Task DeletePerson_ValidPersonID_ToBeSuccessful()
        {
            Person person = _fixture
                .Build<Person>()
                .With(temp => temp.Email, "m@yahoo.com")
                .With(temp => temp.Country, null as Country)
                .With(temp => temp.Gender, "Female")
                .Create();


            _personsRepositoryMock
                .Setup(temp => temp.DeletePersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(true);

            _personsRepositoryMock
                .Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid>()))
                .ReturnsAsync(person);

            bool isDeleted = await _personsDeleterService.DeletePerson(person.PersonID);

            //Assert.True(isDeleted);
            isDeleted.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePerson_InvalidPersonID()
        {
            
            bool isDeleted = await _personsDeleterService.DeletePerson(Guid.NewGuid());

            //Assert.False(isDeleted);
            isDeleted.Should().BeFalse();
        }
        #endregion
    }
}
