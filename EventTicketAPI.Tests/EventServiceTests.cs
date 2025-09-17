using AutoMapper;
using EventTicketAPI.Data;
using EventTicketAPI.Entities;
using EventTicketAPI.DTOs;
using EventTicketAPI.Interfaces;
using EventTicketAPI.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Microsoft.Identity.Client;

namespace EventTicketAPI.Tests
{
    public class EventServiceTests
    {
        private readonly IMapper _mapper;

        public EventServiceTests() //Bu constructor,her test metodu çalýþmadan önce,o testin ihtiyaç duyduðu baðýmlýlýklarý hazýrlamak için kullanýlýr
        {
            var mappingConfig = new MapperConfiguration(cfg => 
            {
                cfg.AddProfile(new MappingProfiles.EventProfile());
            });
            _mapper = mappingConfig.CreateMapper();
        }

        [Fact]
        public async Task GetEventByIdAsync_WithExistingId_ShouldReturnCorrectEventDto()
        {
            //Arrange(hazýrlýk)
            //1.Bellek-içi(In-Memory) veritabaný seçenekleri 
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                   .UseInMemoryDatabase(databaseName: "GetEventById_Success_TestDb")
                   .Options;
            //2.Test verisi
            var testEvent = new Event { Id = 1, Name = "Test Konseri", Category = Enums.EventCategory.Concert };
        
            //3. Bellek-içi veritabaný oluþturup, test verisini ekliyoruz
            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Events.Add(testEvent);
                await context.SaveChangesAsync();
            }

            //Act(Eylem)
            EventDto? result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                //4. Servisi, bellek-içi veritabaný ve gerçek mapper ile oluþturuyoruz
                var service = new EventService(context, _mapper);

                //5. Test edilecek metodu çaðýrýyoruz
                result = await service.GetEventByIdAsync(1);
            }

            //Assert (Doðrulama) -> FluentAssertions'u burda kullanýlýyor
            //6.Sonuçlarý kontrol ediyoruz
            result.Should().NotBeNull();
            result.Id.Should().Be(testEvent.Id);
            result.Name.Should().Be(testEvent.Name);
            result.Category.Should().Be(testEvent.Category.ToString());
        }

        //Ýkinci metot("Bulunamadý)
        [Fact]
        public async Task GetEventByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            //Arrange(Hazýrlýk)
            //1.Testlerin birbirini etkilememesi için yeni bir veritabaný adý kullanýyoruz
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetEventById_NotFound_TestDb") //database name'leri farklý olmasý lasým testlerin birbirinden izole olmasý için
                .Options;

            //Act(Eylem)
            EventDto? result;
            await using(var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);

                //2.Veritabanýnda kesinlikle olmayan bir ýd istiyoruz
                result = await service.GetEventByIdAsync(999);
            }

            //Assert(Doðrulama)
            //3.Sonucun null olmasý lazým
            result.Should().BeNull();
        }
        //GetAll testleri
        [Fact]
        public async Task GetAllEventAsync_WithExistingEvents_ShouldReturnEventDtoList()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetAll_WithData_TestDb")
                .Options;

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Events.Add(new Event { Id = 1, Name = "Event 1" });
                context.Events.Add(new Event { Id = 2, Name = "Event 2" });
                await context.SaveChangesAsync();
            }

            //Act
            IEnumerable<EventDto> result; //birden fazla liste ve koleksiyon dönebileði için IEnumerable deðiþken tipini kullandýk
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.GetAllEventsAsync();
            }

            //Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2); //koleksyionda 2 eleman olmalý
        }

        [Fact]
        public async Task GetAllEventsAsync_WithNoEvents_ShouldReturnEmptyList()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetAll_Empty_TestDb")
                .Options;

            //veritabanýna hiçbir þey eklemicez

            //Act
            IEnumerable<EventDto> result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.GetAllEventsAsync();
            }

            //Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task CreateEventAsync_WithValidDto_ShouldAddEventAndReturnDto()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "CreateEvent_Success_TestDb")
                .Options;

            var createDto = new CreateEventDto
            {
                Name = "Yeni Yýl Partisi",
                Location = "Balo Salonu",
                Date = new DateTime(2025, 12, 31),
                Price = 500,
                AvailableTickets = 150,
                Category = Enums.EventCategory.Festival
            };

            EventDto result;

            //Act
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.CreateEventAsync(createDto);
            }

            //Assert
            //1.Dönen sonucun özelliklerini doðrulucaz
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be(createDto.Name);

            //2.Verinin veritabanýna gerçekten kaydedildiðini doðrulucaz
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var eventInDb = await context.Events.FirstOrDefaultAsync(e => e.Id == 1);
                eventInDb.Should().NotBeNull();
                eventInDb.Name.Should().Be(createDto.Name);
                context.Events.Should().HaveCount(1);
            }
        }

        [Fact]
        public async Task UpdateEventAsync_WithExistingId_ShouldUpdateEventAndReturnTrue()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "UpdateEvent_Success_TestDb")
                .Options;

            var originalEvent = new Event { Id = 1, Name = "Eski Ýsim"};
            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Events.Add(originalEvent);
                await context.SaveChangesAsync();
            }

            var updateDto = new CreateEventDto { Name = "Yeni Ýsim", Location = "Yeni Mekan" };

            //Act
            bool result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.UpdateEventAsync(1, updateDto);
            }

            //Assert
            result.Should().BeTrue();
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var updateEvent = await context.Events.FindAsync(1);
                updateEvent.Should().NotBeNull();
                updateEvent.Name.Should().Be("Yeni Ýsim");
                updateEvent.Location.Should().Be("Yeni Mekan");
            }
        }

        [Fact]
        public async Task UpdateEventAsync_WithNonExistingId_ShouldReturnFalse()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "UpdateEvent_NotFound_TestDb")
                .Options;

            var updateDto = new CreateEventDto { Name = "Yeni Ýsim" };

            //Act
            bool result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.UpdateEventAsync(999, updateDto);
            }

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteEventAsync_WithExistingId_ShouldDeleteEventReturnTrue()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "DeleteEvent_Success_TestDb")
                .Options;

            var eventToDelete = new Event { Id = 1, Name = "Silinecek Event" };
            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Events.Add(eventToDelete);
                await context.SaveChangesAsync();
            }

            //Act
            bool result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.DeleteEventAsync(1);
            }

            //Assert
            result.Should().BeTrue();
            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Events.Should().BeEmpty(); // Veritabaný boþ olmalý
            }
        }

        [Fact]
        public async Task DeleteEventAsync_WithNonExistingId_ShouldReturnFalse()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "DeleteEvent_NotFound_TestDb")
                .Options;

            //Act
            bool result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new EventService(context, _mapper);
                result = await service.DeleteEventAsync(999);
            }

            //Assert
            result.Should().BeFalse();
        }
    }
}