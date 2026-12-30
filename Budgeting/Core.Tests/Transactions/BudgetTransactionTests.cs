/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Transactions                        Component : Test cases                              *
*  Assembly : Empiria.Budgeting.Transactions.Tests.dll   Pattern   : Unit tests                              *
*  Type     : BudgetTransactionTests                     License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for BudgetTransaction instances.                                                    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;
using Empiria.Budgeting;
using Empiria.Budgeting.Transactions;
using Empiria.Parties;
using Xunit;

namespace Empiria.Tests.Budgeting.Transactions {

  /// <summary>Unit tests for BudgetTransaction instances.</summary>
  public class BudgetTransactionTests {

    #region Facts

    [Fact]
    public void Should_Get_All_Budget_Transactions() {
      var sut = BaseObject.GetFullList<BudgetTransaction>();

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public void Should_Get_Empty_BudgetTransaction() {
      var sut = BudgetTransaction.Empty;

      Assert.NotNull(sut);
    }


    [Fact]
    public void Should_Identify_Past_Year_Budget_On_Empty_Transaction() {
      var budget = Budget.GetList()
                         .First(x => x.IsPastYear);

      var transactionType = BudgetTransactionType.GetFor(
          budget.BudgetType, BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var sut = new BudgetTransaction(transactionType, budget);

      Assert.Empty(sut.Entries);
      Assert.True(sut.HasPastYearBudget);
      Assert.False(sut.HasPastYearEntries);
    }


    [Fact]
    public void Should_Identify_Transactions_With_Non_Current_Year_Entries() {
      var transactions = BaseObject.GetFullList<BudgetTransaction>();

      Assert.NotEmpty(transactions);

      foreach (var sut in transactions) {
        bool expected = sut.Entries.Any(x => x.Budget.IsBudgetable &&
                                            !x.Budget.IsCurrentYear);

        Assert.Equal(expected, sut.HasNonCurrentYearEntries);
      }
    }


    [Fact]
    public void Should_Identify_Transactions_With_Past_Year_Entries() {
      var transactions = BaseObject.GetFullList<BudgetTransaction>();

      Assert.NotEmpty(transactions);

      foreach (var sut in transactions) {
        bool expected = sut.Entries.Any(x => x.Budget.IsPastYear);

        Assert.Equal(expected, sut.HasPastYearEntries);
      }
    }


    [Fact]
    public void Should_Initialize_New_Transaction_Authorship() {
      var budget = Budget.GetList()
                         .First(x => x.IsCurrentYear);

      var transactionType = BudgetTransactionType.GetFor(budget.BudgetType,
                                                         BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var currentUser = Party.ParseWithContact(ExecutionServer.CurrentContact);

      var sut = new BudgetTransaction(transactionType, budget);

      Assert.True(sut.IsNew);
      Assert.Equal(currentUser, sut.RecordedBy);
      Assert.Equal(currentUser, sut.PostedBy);
    }


    [Fact]
    public void Should_Not_Assign_Transaction_Number_When_Created() {
      var budget = Budget.GetList()
                         .First(x => x.IsCurrentYear);

      var transactionType = BudgetTransactionType.GetFor(budget.BudgetType,
                                                         BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var sut = new BudgetTransaction(transactionType, budget);

      Assert.False(sut.HasTransactionNo);
    }


    [Fact]
    public void Should_Not_Identify_Current_Year_Budget_As_Past() {
      var budget = Budget.GetList()
                         .First(x => x.IsCurrentYear);

      var transactionType = BudgetTransactionType.GetFor(budget.BudgetType,
                                                         BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var sut = new BudgetTransaction(transactionType, budget);

      Assert.False(sut.HasPastYearBudget);
    }


    [Fact]
    public void Should_Reject_Closing_A_Past_Year_Transaction() {
      var budget = Budget.GetList()
                         .First(x => x.IsPastYear);

      var transactionType = BudgetTransactionType.GetFor(budget.BudgetType,
                                                         BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var sut = new BudgetTransaction(transactionType, budget);

      var originalStatus = sut.Status;

      var exception = Assert.Throws<AssertionFailsException>(() => sut.Close());

      Assert.Contains("ejercicios presupuestales anteriores",
                      exception.Message);

      Assert.Equal(originalStatus, sut.Status);
    }


    [Fact]
    public void Should_Reject_Sending_An_Empty_Transaction_To_Authorization() {
      var budget = Budget.GetList()
                         .First(x => x.IsCurrentYear);

      var transactionType = BudgetTransactionType.GetFor(budget.BudgetType,
                                                         BudgetOperationType.Modify);

      TestsCommonMethods.Authenticate();

      var sut = new BudgetTransaction(transactionType, budget);

      Assert.Empty(sut.Entries);

      Assert.Throws<AssertionFailsException>(() => sut.SendToAuthorization());

      Assert.False(sut.HasTransactionNo);
    }

    #endregion Facts

  }  // class BudgetTransactionTests

}  // namespace Empiria.Tests.Budgeting.Transactions
