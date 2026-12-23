
using ApplicationLayer.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;
using Xunit;
using FakeItEasy;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class JournalEntriesServiceTests
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<JournalEntriesService> _logger;
        private readonly JournalEntriesService _service;

        public JournalEntriesServiceTests()
        {
            _unitOfWork = A.Fake<IUnitOfWork>();
            _logger = A.Fake<ILogger<JournalEntriesService>>();

            _service = new JournalEntriesService(_unitOfWork, _logger);
        }

        // ---------------- CREATE JOURNAL ENTRY ----------------

        [Fact]
        public async Task CreateJournalEntry_WithNonExistingSalesInvoice_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.SalesInvoices.Get(10))
                .Returns(Task.FromResult<SalesInvoice>(null!));

            var result = await _service.CreateJournalEntry(10, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("No sales invoice exist with id: 10.", result.Error);
        }

        [Fact]
        public async Task CreateJournalEntry_WithValidData_ReturnsSuccess()
        {
            var journalEntry = new JournalEntry { ID = 1 };

            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .Returns(Task.FromResult(journalEntry));

            A.CallTo(() => _unitOfWork.Accounts.Get(A<int>._))
                .ReturnsLazily((int id) => Task.FromResult(new Account()));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .ReturnsLazily((JournalEntryLine line) => Task.FromResult(line));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.True(result.Succeeded);
            Assert.NotNull(result.Model);
        }

        [Fact]
        public async Task CreateJournalEntry_WhenAddingJournalEntryFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .Returns(Task.FromResult<JournalEntry>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("An error occurred while adding journal entry.", result.Error);
        }

        [Fact]
        public async Task CreateJournalEntry_WhenFirstCommitFails_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .ReturnsLazily((JournalEntry entry) => Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("An error occurred while adding journal entry.", result.Error);
        }

        [Fact]
        public async Task CreateJournalEntry_WhenAccountDoesNotExist_DeletesJournalEntryAndReturnsFailure()
        {
            var journalEntry = new JournalEntry { ID = 1 };

            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .Returns(Task.FromResult(journalEntry));

            A.CallTo(() => _unitOfWork.Accounts.Get(1))
                .Returns(Task.FromResult<Account>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            A.CallTo(() => _unitOfWork.JournalEntries.Delete(journalEntry))
                .Returns(journalEntry);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("No account exist with id: 1.", result.Error);

            A.CallTo(() => _unitOfWork.JournalEntries.Delete(journalEntry))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task CreateJournalEntry_WhenAddingJournalEntryLineFails_ReturnsFailure()
        {
            var journalEntry = new JournalEntry { ID = 1 };

            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .Returns(Task.FromResult(journalEntry));

            A.CallTo(() => _unitOfWork.Accounts.Get(A<int>._))
                .ReturnsLazily((int id) => Task.FromResult(new Account()));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .Returns(Task.FromResult<JournalEntryLine>(null!));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("No error occurred while adding journal entry line.", result.Error);
        }

        [Fact]
        public async Task CreateJournalEntry_WhenSecondCommitFails_ReturnsFailure()
        {
            var journalEntry = new JournalEntry { ID = 1 };

            A.CallTo(() => _unitOfWork.JournalEntries.Add(A<JournalEntry>._))
                .Returns(Task.FromResult(journalEntry));

            A.CallTo(() => _unitOfWork.Accounts.Get(A<int>._))
                .ReturnsLazily((int id) => Task.FromResult(new Account()));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .ReturnsLazily((JournalEntryLine line) => Task.FromResult(line));

            A.CallTo(() => _unitOfWork.Commit())
                .ReturnsNextFromSequence(1, 0);

            var result = await _service.CreateJournalEntry(null, GetValidLines());

            Assert.False(result.Succeeded);
            Assert.Equal("An error occurred while saving the operations in db.", result.Error);
        }

        // ---------------- POST JOURNAL ENTRY ----------------

        [Fact]
        public async Task PostJournalEntry_WhenJournalEntryDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult<JournalEntry>(null!));

            var result = await _service.PostJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No journal entry exist with id: 1", result.Error);
        }

        [Fact]
        public async Task PostJournalEntry_WithValidEntry_ReturnsSuccessAndSetsPostedStatus()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 },
                new JournalEntryLine { AccountID = 2, Debit = 0, Credit = 100 });

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.PostJournalEntry(1);

            Assert.True(result.Succeeded);
            Assert.Equal(JournalEntryStatus.Posted, entry.JournalEntryStatus);
        }


        [Fact]
        public async Task PostJournalEntry_WhenDebitAndCreditAreNotEqual_DeletesEntryAndReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 },
                new JournalEntryLine { AccountID = 2, Debit = 0, Credit = 50 });

            SetupJournalEntryDeletion(entry);

            var result = await _service.PostJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal(
                "Debit and credit balance aren't equal for journal entry with id: 1.",
                result.Error);
        }

        [Fact]
        public async Task PostJournalEntry_WithDuplicateAccountIDs_DeletesEntryAndReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 },
                new JournalEntryLine { AccountID = 1, Debit = 0, Credit = 100 });

            SetupJournalEntryDeletion(entry);

            var result = await _service.PostJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Account IDs can't be unequal.", result.Error);
        }

        [Fact]
        public async Task PostJournalEntry_WhenLineHasBothDebitAndCredit_DeletesEntryAndReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 100 },
                new JournalEntryLine { AccountID = 2, Debit = 0, Credit = 0 });

            SetupJournalEntryDeletion(entry);

            var result = await _service.PostJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Debit and credit balance must one of them equal zero.", result.Error);
        }

        [Fact]
        public async Task PostJournalEntry_WhenCommitFails_ReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 },
                new JournalEntryLine { AccountID = 2, Debit = 0, Credit = 100 });

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.PostJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("An error while saving the operaions in db.", result.Error);
        }

        // ---------------- REVERSE JOURNAL ENTRY ----------------

        [Fact]
        public async Task ReverseJournalEntry_WhenJournalEntryDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult<JournalEntry>(null!));

            var result = await _service.ReverseJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("No journal entry exist with id: 1.", result.Error);
        }

        [Fact]
        public async Task ReverseJournalEntry_WhenEntryIsPending_ReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 });

            entry.JournalEntryStatus = JournalEntryStatus.Pending;

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            var result = await _service.ReverseJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry with id: 1 is Pending.", result.Error);
        }

        [Fact]
        public async Task ReverseJournalEntry_WhenEntryIsReversed_ReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 });

            entry.JournalEntryStatus = JournalEntryStatus.Reversed;

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            var result = await _service.ReverseJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("Journal entry with id: 1 is Reversed.", result.Error);
        }

        [Fact]
        public async Task ReverseJournalEntry_WithValidEntry_AddsReversedLinesAndSetsReversedStatus()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 },
                new JournalEntryLine { AccountID = 2, Debit = 0, Credit = 100 });

            entry.JournalEntryStatus = JournalEntryStatus.Posted;

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .ReturnsLazily((JournalEntryLine line) => Task.FromResult(line));

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);

            var result = await _service.ReverseJournalEntry(1);

            Assert.True(result.Succeeded);
            Assert.Equal(JournalEntryStatus.Reversed, entry.JournalEntryStatus);

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(
                    A<JournalEntryLine>.That.Matches(x =>
                        x.AccountID == 1 && x.Debit == 0 && x.Credit == 100)))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(
                    A<JournalEntryLine>.That.Matches(x =>
                        x.AccountID == 2 && x.Debit == 100 && x.Credit == 0)))
                .MustHaveHappenedOnceExactly();
        }

        [Fact]
        public async Task ReverseJournalEntry_WhenAddingReversedLineFails_ReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 });

            entry.JournalEntryStatus = JournalEntryStatus.Posted;

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .Returns(Task.FromResult<JournalEntryLine>(null!));

            var result = await _service.ReverseJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("An error occurred while adding reversed journal entry line.", result.Error);
        }

        [Fact]
        public async Task ReverseJournalEntry_WhenCommitFails_ReturnsFailure()
        {
            var entry = CreateJournalEntry(
                new JournalEntryLine { AccountID = 1, Debit = 100, Credit = 0 });

            entry.JournalEntryStatus = JournalEntryStatus.Posted;

            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.JournalEntryLines.Add(A<JournalEntryLine>._))
                .ReturnsLazily((JournalEntryLine line) => Task.FromResult(line));

            A.CallTo(() => _unitOfWork.Commit()).Returns(0);

            var result = await _service.ReverseJournalEntry(1);

            Assert.False(result.Succeeded);
            Assert.Equal("An error occurred while saving the operaions in db.", result.Error);
        }

        // ---------------- HELPERS ----------------

        private static List<CreateJournalEntryLineDTO> GetValidLines()
        {
            return new List<CreateJournalEntryLineDTO>
            {
                new() { AccountID = 1, Debit = 100, Credit = 0 },
                new() { AccountID = 2, Debit = 0, Credit = 100 }
            };
        }

        private static JournalEntry CreateJournalEntry(
            params JournalEntryLine[] lines)
        {
            return new JournalEntry
            {
                ID = 1,
                JournalEntryStatus = JournalEntryStatus.Pending,
                JournalEntryLines = lines.ToList()
            };
        }

        private void SetupJournalEntryDeletion(JournalEntry entry)
        {
            A.CallTo(() => _unitOfWork.JournalEntries.Get(
                    1, A<string>._))
                .Returns(Task.FromResult(entry));

            A.CallTo(() => _unitOfWork.JournalEntries.Delete(entry))
                .Returns(entry);

            A.CallTo(() => _unitOfWork.JournalEntryLines.Delete(
                    A<IEnumerable<JournalEntryLine>>._))
                .ReturnsLazily((IEnumerable<JournalEntryLine> lines) => lines);

            A.CallTo(() => _unitOfWork.Commit()).Returns(1);
        }
    }
}
