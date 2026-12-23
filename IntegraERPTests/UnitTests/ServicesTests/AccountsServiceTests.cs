using Xunit;
using FakeItEasy;
using ApplicationLayer.Services;
using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class AccountsServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AccountsService _service;
        private readonly ILogger<AccountsService> _logger;

        public AccountsServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _logger = A.Fake<ILogger<AccountsService>>();
            _service = new AccountsService(_unitOfWork, _logger);
        }

        private CreateAccountDTO CreateDTO(
            string type = "Asset")
        {
            return new CreateAccountDTO
            {
                Code = 1000,
                Name = "Cash",
                Type = type,
                IsActive = true
            };
        }

        private void SetupAccount(Account account)
        {
            A.CallTo(() => _unitOfWork.Accounts.Get(account.ID))
                .Returns(Task.FromResult(account));
        }

        private void SetupJournalLines(
            IEnumerable<JournalEntryLine> lines)
        {
            A.CallTo(() => _unitOfWork.JournalEntryLines
                .GetAllByPredicate(
                    A<Expression<Func<JournalEntryLine, bool>>>._))
                .Returns(Task.FromResult(lines));
        }

        private static double GetValue(
            object model, string property)
        {
            return Convert.ToDouble(
                model.GetType().GetProperty(property)!
                    .GetValue(model));
        }

        // ---------------- GET BY ID ----------------

        [Fact]
        public async Task GetByID_AccountExists_ReturnsAccount()
        {
            var account = new Account { ID = 1, Name = "Cash" };

            SetupAccount(account);

            var result = await _service.GetByID(1);

            Assert.Equal(account, result);
        }

        [Fact]
        public async Task GetByID_AccountDoesNotExist_ReturnsNull()
        {
            A.CallTo(() => _unitOfWork.Accounts.Get(1))
                .Returns(Task.FromResult<Account>(null));

            var result = await _service.GetByID(1);

            Assert.Null(result);
        }

        // ---------------- GET BY NAME ----------------

        [Fact]
        public async Task GetByName_AccountExists_ReturnsAccount()
        {
            var account = new Account { ID = 1, Name = "Cash" };

            A.CallTo(() => _unitOfWork.Accounts.GetByPredicate(
                A<Expression<Func<Account, bool>>>._))
                .Returns(Task.FromResult(account));

            var result = await _service.GetByName("Cash");

            Assert.Equal(account, result);
        }

        [Fact]
        public async Task GetByName_AccountDoesNotExist_ReturnsNull()
        {
            A.CallTo(() => _unitOfWork.Accounts.GetByPredicate(
                A<Expression<Func<Account, bool>>>._))
                .Returns(Task.FromResult<Account>(null));

            var result = await _service.GetByName("Unknown");

            Assert.Null(result);
        }

        // ---------------- GET ALL ----------------

        [Fact]
        public async Task GetAll_AccountsExist_ReturnsAccounts()
        {
            var accounts = new List<Account>
            {
                new() { ID = 1, Name = "Cash" },
                new() { ID = 2, Name = "Bank" }
            };

            A.CallTo(() => _unitOfWork.Accounts.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Account>>(accounts));

            var result = await _service.GetAll(1, 10);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAll_NoAccounts_ReturnsEmptyCollection()
        {
            A.CallTo(() => _unitOfWork.Accounts.GetAll(
                1, 10, A<IEnumerable<Filter>>._, null, null))
                .Returns(Task.FromResult<IEnumerable<Account>>(
                    new List<Account>()));

            var result = await _service.GetAll(1, 10);

            Assert.Empty(result);
        }

        // ---------------- ADD ACCOUNT ----------------

        [Fact]
        public async Task AddAccount_ValidData_ReturnsSuccess()
        {
            var account = new Account { ID = 1, Name = "Cash" };

            A.CallTo(() => _unitOfWork.Accounts.Add(A<Account>._))
                .Returns(Task.FromResult(account));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.AddAccount(CreateDTO());

            Assert.True(result.Succeeded);
            Assert.Equal(account, result.Model);

            A.CallTo(() => _unitOfWork.Commit())
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task AddAccount_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Accounts.Add(A<Account>._))
                .Returns(Task.FromResult<Account>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddAccount(CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding account.",
                result.Error);
        }

        // ---------------- ADD ACCOUNTS ----------------

        [Fact]
        public async Task AddAccounts_ValidData_ReturnsSuccess()
        {
            var accounts = new List<Account>
            {
                new() { ID = 1, Name = "Cash" },
                new() { ID = 2, Name = "Bank" }
            };

            A.CallTo(() => _unitOfWork.Accounts.Add(
                A<IEnumerable<Account>>._))
                .Returns(Task.FromResult<IEnumerable<Account>>(accounts));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(2));

            var result = await _service.AddAccounts(
                new List<CreateAccountDTO>
                {
                    CreateDTO(),
                    CreateDTO("Asset")
                });

            Assert.True(result.Succeeded);
            Assert.Equal(accounts, result.Model);
        }

        [Fact]
        public async Task AddAccounts_FailedToAdd_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Accounts.Add(
                A<IEnumerable<Account>>._))
                .Returns(Task.FromResult<IEnumerable<Account>>(null));

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.AddAccounts(
                new List<CreateAccountDTO> { CreateDTO() });

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while adding accounts.",
                result.Error);
        }

        // ---------------- UPDATE ACCOUNT ----------------

        [Fact]
        public async Task UpdateAccount_ValidData_ReturnsSuccess()
        {
            A.CallTo(() => _unitOfWork.Accounts.Update(A<Account>._))
                .ReturnsLazily((Account account) => account);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.UpdateAccount(1, CreateDTO());

            Assert.True(result.Succeeded);

            A.CallTo(() => _unitOfWork.Accounts.Update(
                A<Account>.That.Matches(a =>
                    a.ID == 1 &&
                    a.Name == "Cash" &&
                    a.Code == 1000 &&
                    a.Type == "Asset" &&
                    a.IsActive)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task UpdateAccount_FailedToUpdate_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Accounts.Update(A<Account>._))
                .Returns((Account)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.UpdateAccount(1, CreateDTO());

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while updating account.",
                result.Error);
        }

        // ---------------- DELETE ACCOUNT ----------------

        [Fact]
        public async Task DeleteAccount_AccountDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Accounts.Get(1))
                .Returns(Task.FromResult<Account>(null));

            var result = await _service.DeleteAccount(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No account exist with id: 1.", result.Error);

            A.CallTo(() => _unitOfWork.Commit())
                .MustNotHaveHappened();
        }

        [Fact]
        public async Task DeleteAccount_AccountExists_ReturnsSuccess()
        {
            var account = new Account { ID = 1, Name = "Cash" };

            SetupAccount(account);

            A.CallTo(() => _unitOfWork.Accounts.Delete(account))
                .Returns(account);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(1));

            var result = await _service.DeleteAccount(1);

            Assert.True(result.Succeeded);
            Assert.Equal(account, result.Model);
        }

        [Fact]
        public async Task DeleteAccount_FailedToDelete_ReturnsFailure()
        {
            var account = new Account { ID = 1, Name = "Cash" };

            SetupAccount(account);

            A.CallTo(() => _unitOfWork.Accounts.Delete(account))
                .Returns((Account)null);

            A.CallTo(() => _unitOfWork.Commit())
                .Returns(Task.FromResult(0));

            var result = await _service.DeleteAccount(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Something went wrong while deleting account.",
                result.Error);
        }

        // ---------------- ACCOUNT BALANCE ----------------

        [Fact]
        public async Task AccountBalance_AccountDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.Accounts.Get(1))
                .Returns(Task.FromResult<Account>(null));

            var result = await _service.AccountBalance(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No account exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task AccountBalance_NoEntries_ReturnsZero()
        {
            var account = new Account { ID = 1, Type = "Asset" };

            SetupAccount(account);
            SetupJournalLines(new List<JournalEntryLine>());

            var result = await _service.AccountBalance(1);

            Assert.True(result.Succeeded);
            Assert.Equal(0, GetValue(result.Model, "AccountBalance"));
        }

        [Theory]
        [InlineData("Asset", 1000, 300, 700)]
        [InlineData("Expense", 1000, 300, 700)]
        [InlineData("Liability", 300, 1000, 700)]
        [InlineData("Equity", 300, 1000, 700)]
        [InlineData("Revenue", 300, 1000, 700)]
        public async Task AccountBalance_EntriesExist_ReturnsCorrectBalance(
            string type,
            double debit,
            double credit,
            double expectedBalance)
        {
            var account = new Account { ID = 1, Type = type };

            SetupAccount(account);

            SetupJournalLines(new List<JournalEntryLine>
            {
                new() { AccountID = 1, Debit = debit, Credit = credit }
            });

            var result = await _service.AccountBalance(1);

            Assert.True(result.Succeeded);
            Assert.Equal(
                expectedBalance,
                GetValue(result.Model, "AccountBalance"));
        }

        // ---------------- TRIAL BALANCE ----------------

        [Fact]
        public async Task TrialBalance_EntriesExist_ReturnsCorrectTotals()
        {
            var entries = new List<JournalEntryLine>
            {
                new() { Debit = 1000, Credit = 0 },
                new() { Debit = 0, Credit = 1000 },
                new() { Debit = 500, Credit = 0 }
            };

            A.CallTo(() => _unitOfWork.JournalEntryLines.GetAll())
                .Returns(Task.FromResult<IEnumerable<JournalEntryLine>>(entries));

            var result = await _service.TrialBalance();

            Assert.True(result.Succeeded);
            Assert.Equal(1500, GetValue(result.Model, "TotalDebit"));
            Assert.Equal(1000, GetValue(result.Model, "TotalCredit"));
        }

        [Fact]
        public async Task TrialBalance_NoEntries_ReturnsZeroTotals()
        {
            A.CallTo(() => _unitOfWork.JournalEntryLines.GetAll())
                .Returns(Task.FromResult<IEnumerable<JournalEntryLine>>(
                    new List<JournalEntryLine>()));

            var result = await _service.TrialBalance();

            Assert.True(result.Succeeded);
            Assert.Equal(0, GetValue(result.Model, "TotalDebit"));
            Assert.Equal(0, GetValue(result.Model, "TotalCredit"));
        }
    }
}
