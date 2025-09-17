using AutoMapper;
using EventTicketAPI.Data;
using EventTicketAPI.DTOs;
using EventTicketAPI.Entities;
using EventTicketAPI.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Sdk;

namespace EventTicketAPI.Tests
{
    public class BookingServiceTests
    {
        private readonly IMapper _mapper;

        public BookingServiceTests()
        {
            var mappingConfig = new MapperConfiguration(cfg =>
            {
                //Artık birden fazla profilimiz olduğu için hepsini eklemeliyiz
                cfg.AddProfile(new MappingProfiles.EventProfile());
                cfg.AddProfile(new MappingProfiles.BookingProfile());
                cfg.AddProfile(new MappingProfiles.AuthProfile());
            });
            _mapper = mappingConfig.CreateMapper();
        }

        [Fact]
        public async Task CreateBookingAsync_WithValidData_ShouldCreateBookingAndReturnDto()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "CreateBooking_Success_TestDb")
                .Options;

            var testUser = new User { Id = "test-user-1", UserName = "testuser" };
            var testEvent = new Event { Id = 1, Name = "Test Event", Price = 100, AvailableTickets = 10 };
            var createDto = new CreateBookingDto { EventId = 1, NumberOfTickets = 2 };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.Add(testUser);
                context.Events.Add(testEvent);
                await context.SaveChangesAsync();
            }

            BookingDto? result;

            //Act
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.CreateBookingAsync(createDto, testUser.Id);
            }

            //Assert
            result.Should().NotBeNull();
            result.EventId.Should().Be(testEvent.Id);
            result.NumberOfTickets.Should().Be(createDto.NumberOfTickets);
            result.TotalPrice.Should().Be(200);

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Bookings.Should().HaveCount(1);
                var updatedEvent = await context.Events.FindAsync(1);
                updatedEvent.Should().NotBeNull();
                updatedEvent.AvailableTickets.Should().Be(8);
            }
        }

        [Fact]
        public async Task CreateBookingAsync_WithNoEnoughTickets_ShouldReturnNull()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "CreateBooking_NoTickets_TestDb")
                .Options;

            var testUser = new User { Id = "test-user-1", UserName = "testuser" };
            var testEvent = new Event { Id = 1, Name = "Test Event", AvailableTickets = 1 };
            var createDto = new CreateBookingDto { EventId = 1, NumberOfTickets = 2 };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.Add(testUser);
                context.Events.Add(testEvent);
                await context.SaveChangesAsync();
            }

            BookingDto? result;

            //Act
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.CreateBookingAsync(createDto, testUser.Id);
            }

            //Assert
            result.Should().BeNull();

            await using (var context = new EventTicketAPIDbContext(options))
            {
                var eventInDb = await context.Events.FindAsync(1);
                eventInDb.Should().NotBeNull();
                eventInDb.AvailableTickets.Should().Be(1);
                context.Bookings.Should().BeEmpty();
            }
        }

        [Fact]
        public async Task GetUserBookingsAsync_WithExistingBookings_ShouldReturnOnlyUserBookings()
        {
            //Arrange 
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetUserBookings_WithData_TestDb")
                .Options;

            var user1 = new User { Id = "user-1", UserName = "user1" };
            var user2 = new User { Id = "user2", UserName = "user2" };
            var testEvent = new Event { Id = 1 };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.AddRange(user1, user2);
                context.Events.Add(testEvent);

                context.Bookings.AddRange(
                    new Booking { Id = 1, EventId = 1, UserId = user1.Id },
                    new Booking { Id = 2, EventId = 1, UserId = user1.Id},
                    new Booking { Id = 3, EventId = 1, UserId = user2.Id}
                );
                await context.SaveChangesAsync();
            }

            //Act
            IEnumerable<BookingDto> result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                //user1'in rezervasyonları
                result = await service.GetUserBookingsAsync(user1.Id);
            }

            //Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetUserBookingsAsync_WithNoBookings_ShouldReturnEmptyList()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetUserBookings_Empty_TestDb")
                .Options;

            var testUser = new User { Id = "user-with-no-bookings", UserName = "nobookingsuser" };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.Add(testUser);
                await context.SaveChangesAsync();
            }

            //Act
            IEnumerable<BookingDto> result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.GetUserBookingsAsync(testUser.Id);
            }

            //Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetBookingByIdAsync_WithValidAndCorrectUser_ShouldReturnBookingDto()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetBookingById_Success_TestDb")
                .Options;

            var testUser = new User { Id = "test-user-1" };
            var testEvent = new Event { Id = 1 };
            var testBooking = new Booking { Id = 101, EventId = 1, UserId = testUser.Id };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.Add(testUser);
                context.Events.Add(testEvent);
                context.Bookings.Add(testBooking);
                await context.SaveChangesAsync();
            }

            //Act
            BookingDto? result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.GetBookingByIdAsync(101, testUser.Id);
            }

            //Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(101);
        }

        [Fact]
        public async Task GetBookingByIdAsync_WithNonExistentId_ShouldReturnNull()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetBookingById_NotFound_TestDb")
                .Options;

            var testUser = new User { Id = "test-user-1" };
            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.Add(testUser);
                await context.SaveChangesAsync();
            }

            //Act
            BookingDto? result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.GetBookingByIdAsync(999, testUser.Id);
            }

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBookingByIdAsync_WithValidButWrongUser_ShouldReturnNull()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<EventTicketAPIDbContext>()
                .UseInMemoryDatabase(databaseName: "GetBookingById_WrongUser_TestDb")
                .Options;

            var ownerUser = new User { Id = "owner-user" };
            var attackerUser = new User { Id = "attacker-user" };
            var testEvent = new Event { Id = 1 };
            var testBooking = new Booking { Id = 101, EventId = 1, UserId = ownerUser.Id };

            await using (var context = new EventTicketAPIDbContext(options))
            {
                context.Users.AddRange(ownerUser, attackerUser);
                context.Events.Add(testEvent);
                context.Bookings.Add(testBooking);
                await context.SaveChangesAsync();
            }

            //Act
            BookingDto? result;
            await using (var context = new EventTicketAPIDbContext(options))
            {
                var service = new BookingService(context, _mapper);
                result = await service.GetBookingByIdAsync(101, attackerUser.Id);
            }

            result.Should().BeNull();
        }

    }
}
