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
using Empiria.Budgeting.Transactions;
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

    #endregion Facts

  }  // class BudgetTransactionTests

}  // namespace Empiria.Tests.Budgeting.Transactions
