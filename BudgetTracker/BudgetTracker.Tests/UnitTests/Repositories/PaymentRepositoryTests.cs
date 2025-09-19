using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Type;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class PaymentRepositoryTests
    {
        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsOneJanPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Name.Should().Be("Leki");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsAllJanPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyJanPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 5;
            int pageSize = 1;

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyFebPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    febBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnsPayment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentRepository
                .GetPaymentEntityAsync(dogPaymentGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Price.Should().Be(180.00m);
            result?.Refund.Should().Be(95.00m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsPaid.Should().BeFalse();
            result?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentRepository
                .GetPaymentEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByPrice()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "price";

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                janBudgetGuid,
                page,
                pageSize,
                orderBy,
                null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Leki");
            result?.ElementAt(1).Name.Should().Be("Jedzenie");
            result?.ElementAt(2).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByRefundAsc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "refund";
            string order = "Asc";

            //Act
            var result = await paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Jedzenie");
            result?.ElementAt(1).Name.Should().Be("Leki");
            result?.ElementAt(2).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsCreatedPaymentGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid categoryGuid = DbSeed.PaymentCategory.Food;
            var paymentEntity = new PaymentModel
            {
                Name = "test",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    paymentEntity,
                    categoryGuid,
                    "");

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsNull_WhenIdCategoryNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid randomCategoryGuid = Guid.NewGuid();
            var paymentEntity = new PaymentModel
            {
                Name = "test",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    paymentEntity,
                    randomCategoryGuid,
                    "");

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenOnlyPaymentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            var paymentEntity = new PaymentModel
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
            };
            var paymentAssignmentEntity = await categoryRepository
                .GetPaymentAssignmentEntityAsync(dogPaymentGuid);

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenAssignmentNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid pillsPaymentGuid = DbSeed.Payment.Pills;
            var paymentEntity = new PaymentModel
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
            };

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    null);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenOnlyPaymentAssignmentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categorySavingsGuid = DbSeed.PaymentCategory.Savings;
            var paymentEntity = await paymentRepository
                .GetPaymentEntityAsync(dogPaymentGuid);
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdCategory = categorySavingsGuid,
                IdPayment = dogPaymentGuid
            };

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity!,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenFullPaymentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categorySavingsGuid = DbSeed.PaymentCategory.Savings;
            var paymentEntity = new PaymentModel
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
            };
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdCategory = categorySavingsGuid,
                IdPayment = dogPaymentGuid
            };

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsSuccess_WithAssignment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid foodPaymentGuid = DbSeed.Payment.Food;
            var paymentEntity = await paymentRepository
                .GetPaymentEntityAsync(foodPaymentGuid);
            var paymentAssignment = await categoryRepository
                .GetPaymentAssignmentEntityAsync(foodPaymentGuid);

            //Act
            var result = await paymentRepository
                .DeletePaymentBaseAsync(
                    paymentEntity!,
                    paymentAssignment);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid pillsPaymentGuid = DbSeed.Payment.Pills;
            var paymentEntity = await paymentRepository
                .GetPaymentEntityAsync(pillsPaymentGuid);

            //Act
            var result = await paymentRepository
                .DeletePaymentBaseAsync(
                    paymentEntity!,
                    null);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsFail()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid pillsPaymentGuid = DbSeed.Payment.Pills;
            var paymentAssignment = new PaymentCategoryAssignmentModel
            {
                Id = Guid.NewGuid(),
                Comment = "",
                DateUpdated = DateTime.UtcNow,
                IdPayment = Guid.NewGuid(),
                IdCategory = Guid.NewGuid()
            };

            //Act
            var paymentEntity = await paymentRepository
                .GetPaymentEntityAsync(pillsPaymentGuid);
            var result = await paymentRepository
                .DeletePaymentBaseAsync(
                    paymentEntity!,
                    paymentAssignment);

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsJanPlannedPayments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;

            //Act
            var plannedPaymentsEntities = await paymentRepository
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(4);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimated()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "estimated";

            //Act
            var plannedPaymentsEntities = await paymentRepository
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    null);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(4);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Health);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.Vet);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.Motobike);
            plannedPaymentsEntities?.ElementAt(3)
                .Id.Should().Be(DbSeed.PlannedPayment.Electronic);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAsc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "estimated";
            string order = "asc";

            //Act
            var plannedPaymentsEntities = await paymentRepository
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(4);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Electronic);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.Motobike);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.Vet);
            plannedPaymentsEntities?.ElementAt(3)
                .Id.Should().Be(DbSeed.PlannedPayment.Health);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAscFirstPageOneElement()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 1;
            string orderBy = "estimated";
            string order = "asc";

            //Act
            var plannedPaymentsEntities = await paymentRepository
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(1);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Electronic);
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentAsync_ReturnsCreatedPaymentGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid categoryGuid = DbSeed.PaymentCategory.Food;
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    categoryGuid,
                    "");

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentAsync_ReturnsNull_WhenIdCategoryNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid randomCategoryGuid = Guid.NewGuid();
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    randomCategoryGuid,
                    "");

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenOnlyPaymentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.Motorization;
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = true,
            };
            var paymentAssignmentEntity = await categoryRepository
                .GetPaymentAssignmentEntityAsync(categoryAssignmentGuid);

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenOnlyPaymentAssignmentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categoryMotorizationGuid = DbSeed.PaymentCategory.Motorization;

            var plannedPaymentEntity = await paymentRepository
                .GetPlannedPaymentEntityAsync(motobikePaymentGuid);

            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdCategory = categoryMotorizationGuid
            };

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity!,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenFullPaymentData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categoryMotorizationGuid = DbSeed.PaymentCategory.Motorization;

            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = true,
            };
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdCategory = categoryMotorizationGuid,
                IdPayment = motobikePaymentGuid
            };

            //Act
            var result = await paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePlannedPaymentAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid vetPaymentGuid = DbSeed.PlannedPayment.Motobike;

            //Act
            var plannedPaymentEntity = await paymentRepository
                .GetPlannedPaymentEntityAsync(vetPaymentGuid);

            var paymentAssignmentEntity = await categoryRepository
                .GetPaymentAssignmentEntityAsync(vetPaymentGuid);

            var result = await paymentRepository
                .DeletePaymentBaseAsync(
                    plannedPaymentEntity!,
                    paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task CreatePaymentAssignmentAsync_ReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            var paymentAssigment = new PaymentCategoryAssignmentModel
            {
                Comment = "AA",
                DateUpdated = DateTime.UtcNow,
                IdCategory = DbSeed.PaymentCategory.Savings,
                IdPayment = DbSeed.Payment.Food
            };

            //Act
            var result = await paymentRepository
                .CreatePaymentAssignmentAsync(paymentAssigment);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetPaymentBaseAssignmentAsync_ReturnsEntity()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid paymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentRepository
                .GetPaymentBaseAssignmentAsync(paymentGuid);

            //Assert
            result!.Id.Should().Be(DbSeed.PaymentCategoryAssignment.DogsFood);
        }

        //[Fact]
        //public async Task GetBudgetPaymentWithAssignmentEntitiesAsync_ReturnsEntities()
        //{
        //    //Arrange
        //    var dbContext = await new InMemoryContext()
        //        .GetDatabaseContextAsync();
        //    var paymentRepository = new PaymentRepository(dbContext);
        //    Guid guid = DbSeed.Budget.Jan;

        //    //Act
        //    var result = await paymentRepository
        //        .GetBudgetPaymentCategoryEntitiesAsync(guid);

        //    //Assert
        //    result.Keys.Should().HaveCount(3);
        //    result.Values.Should().HaveCount(3);
        //    result.Values.Where(v => v == null).Should().HaveCount(1);
        //}

        //[Fact]
        //public async Task GetBudgetPaymentWithAssignmentEntitiesAsync_ReturnsEmpty()
        //{
        //    //Arrange
        //    var dbContext = await new InMemoryContext()
        //        .GetDatabaseContextAsync();
        //    var paymentRepository = new PaymentRepository(dbContext);
        //    Guid guid = DbSeed.Budget.Feb;

        //    //Act
        //    var result = await paymentRepository
        //        .GetBudgetPaymentCategoryEntitiesAsync(guid);

        //    //Assert
        //    result.Keys.Should().HaveCount(0);
        //    result.Values.Should().HaveCount(0);
        //}

        [Fact]
        public async Task GetBudgetPlannedPaymentWithAssignmentEntitiesAsync_ReturnsEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await paymentRepository
                .GetBudgetPlannedPaymentWithAssignmentEntitiesAsync(guid);

            //Assert
            result.Keys.Should().HaveCount(4);
            result.Values.Should().HaveCount(4);
            result.Values.Where(v => v == null).Should().HaveCount(1);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentWithAssignmentEntitiesAsync_ReturnsEmpty()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await paymentRepository
                .GetBudgetPlannedPaymentWithAssignmentEntitiesAsync(guid);

            //Assert
            result.Keys.Should().HaveCount(0);
            result.Values.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetReguralPaymentWithAssignmentEntitiesInRangeAsync_ReturnsEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            DateTime from = DateTime.Parse("01/01/2025");
            DateTime to = DateTime.Parse("01/02/2025");

            //Act
            var result = await paymentRepository
                .GetReguralPaymentWithAssignmentEntitiesInRangeAsync(
                    from,
                    to);

            //Assert
            result.Keys.Should().HaveCount(3);
            result.Values.Should().HaveCount(3);
            result.Values.Where(v => v == null).Should().HaveCount(1);
        }

        [Fact]
        public async Task GetReguralPaymentWithAssignmentEntitiesInRangeAsync_ReturnsEmpty()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            DateTime from = DateTime.Parse("01/01/1999");
            DateTime to = DateTime.Parse("01/02/2020");

            //Act
            var result = await paymentRepository
                .GetReguralPaymentWithAssignmentEntitiesInRangeAsync(
                    from,
                    to);

            //Assert
            result.Keys.Should().HaveCount(0);
            result.Values.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetPlannedPaymentWithAssignmentEntitiesInRangeAsync_ReturnsEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            DateTime from = DateTime.Parse("01/01/2025");
            DateTime to = DateTime.Parse("01/02/2025");

            //Act
            var result = await paymentRepository
                .GetPlannedPaymentWithAssignmentEntitiesInRangeAsync(
                    from,
                    to);

            //Assert
            result.Keys.Should().HaveCount(4);
            result.Values.Should().HaveCount(4);
            result.Values.Where(v => v == null).Should().HaveCount(1);
        }

        [Fact]
        public async Task GetPlannedPaymentWithAssignmentEntitiesInRangeAsync_ReturnsEmpty()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            DateTime from = DateTime.Parse("01/01/1999");
            DateTime to = DateTime.Parse("01/02/2020");

            //Act
            var result = await paymentRepository
                .GetPlannedPaymentWithAssignmentEntitiesInRangeAsync(
                    from,
                    to);

            //Assert
            result.Keys.Should().HaveCount(0);
            result.Values.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetBudgetPaymentsBaseAsync_ShouldReturnEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var paymentsBase = await paymentRepository
                .GetBudgetPaymentsBaseAsync(guid);

            //Assert
            paymentsBase
                .Where(x => x is PaymentModel).ToList().Count()
                .Should().BeGreaterThanOrEqualTo(1);
            paymentsBase
                .Where(x => x is PlannedPayment).ToList().Count()
                .Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task GetPaidPaymentsInBudgetAsync_ShouldReturnPaymentsInBudget()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var needsResult = await paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.NEEDS);
            var wantsResult = await paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.WANTS);
            var savingsResult = await paymentRepository
                .GetPaidPaymentsInBudgetAsync(
                    guid,
                    PaymentCategoryEnum.SAVINGS);

            //Assert
            needsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            needsResult.Count().Should().BeGreaterThanOrEqualTo(1);
            wantsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            wantsResult.Count().Should().BeGreaterThanOrEqualTo(0);
            savingsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            savingsResult.Count().Should().BeGreaterThanOrEqualTo(0);
        }

        [Fact]
        public async Task GetPaidPaymentsInBudgetAsync_ShouldReturnPaymentsInRange()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentRepository = new PaymentRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("01.01.2025");
            DateTime toDate = DateTime.Parse("01.02.2025");

            //Act
            var needsResult = await paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    fromDate,
                    toDate,
                    PaymentCategoryEnum.NEEDS);
            var wantsResult = await paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    fromDate,
                    toDate,
                    PaymentCategoryEnum.WANTS);
            var savingsResult = await paymentRepository
                .GePaidPaymentsInBudgetRangeAsync(
                    fromDate,
                    toDate,
                    PaymentCategoryEnum.SAVINGS);

            //Assert
            needsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            needsResult.Count().Should().BeGreaterThanOrEqualTo(1);
            wantsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            wantsResult.Count().Should().BeGreaterThanOrEqualTo(0);
            savingsResult
                .Where(x => x.Payment.IsPaid == false).ToList().Count()
                .Should().Be(0);
            savingsResult.Count().Should().BeGreaterThanOrEqualTo(0);
        }
    }
}
