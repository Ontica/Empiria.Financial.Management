/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Accounts                            Component : Test cases                              *
*  Assembly : Empiria.Budgeting.Core.Tests.dll           Pattern   : Unit tests                              *
*  Type     : BudgetTests                                License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for Budget type.                                                                    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Xunit;

using Empiria.Budgeting;

namespace Empiria.Tests.Budgeting {

  /// <summary>Unit tests for Budget type.</summary>
  public class BudgetTests {

    #region Facts

    [Fact]
    public void Should_Identify_Budgetable_Budgets() {
      var budgets = Budget.GetList();

      Assert.NotEmpty(budgets);

      foreach (var budget in budgets) {
        Assert.Equal(!budget.BudgetType.Equals(BudgetType.None),
                     budget.IsBudgetable);
      }
    }


    [Fact]
    public void Should_Identify_Current_Year_Budgets() {
      var budgets = Budget.GetList();
      int currentYear = Budget.CURRENT_BUDGETING_YEAR;

      Assert.NotEmpty(budgets);

      foreach (var budget in budgets) {
        Assert.Equal(budget.Year == currentYear,
                     budget.IsCurrentYear);
      }
    }


    [Fact]
    public void Should_Identify_Past_Year_Budgets() {
      var budgets = Budget.GetList();
      int currentYear = Budget.CURRENT_BUDGETING_YEAR;

      Assert.NotEmpty(budgets);

      foreach (var budget in budgets) {
        Assert.Equal(budget.Year < currentYear,
                     budget.IsPastYear);
      }
    }


    [Fact]
    public void Should_Not_Identify_Non_Budgetable_Budgets_As_Budgetable() {
      var sut = Budget.Empty;

      Assert.False(sut.IsBudgetable);
      Assert.False(sut.IsCurrentYear);
      Assert.False(sut.IsPastYear);
    }


    [Fact]
    public void Should_Not_Identify_Future_Budgets_As_Current_Or_Past() {
      var budgets = Budget.GetList()
                          .FindAll(x => x.Year > Budget.CURRENT_BUDGETING_YEAR);

      Assert.NotEmpty(budgets);

      foreach (var budget in budgets) {
        Assert.False(budget.IsCurrentYear);
        Assert.False(budget.IsPastYear);
      }
    }


    [Fact]
    public void Should_Read_Empty_Budget() {
      var sut = Budget.Empty;

      Assert.NotNull(sut);
      Assert.Equal(-1, sut.Id);
    }


    [Fact]
    public void Should_Read_All_Budgets() {
      var sut = BaseObject.GetList<Budget>();

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }

    #endregion Facts

  }  // class BudgetTests

}  // namespace Empiria.Tests.Budgeting
