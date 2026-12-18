/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Explorer                            Component : Data Layer                              *
*  Assembly : Empiria.Budgeting.Core.dll                 Pattern   : Data Service                            *
*  Type     : BudgetExplorerDataService                  License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Provides data access services for the budget explorer.                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Data;
using Empiria.Parties;

using Empiria.Budgeting.Transactions;

namespace Empiria.Budgeting.Explorer.Data {

  /// <summary>Provides data access services for the budget explorer.</summary>
  static internal class BudgetExplorerDataService {

    static internal FixedList<BudgetDataInMonths> GetBudgetDataInMonthsColumns(string filter) {
      Assertion.Require(filter, nameof(filter));

      var sql = "SELECT * FROM vw_Budget_By_Months " +
                $"WHERE {filter}";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<BudgetDataInMonths>(op);
    }


    static internal FixedList<BudgetDataInColumns> GetBudgetDataInMultipleColumns(BudgetExplorerCommand command) {
      Assertion.Require(command, nameof(command));

      string filter = BuildFilter(command);

      var sql = "SELECT * FROM vw_Budget_Multicolumn " +
                $"WHERE {filter}";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<BudgetDataInColumns>(op);
    }


    static internal FixedList<BudgetDataInColumns> GetBudgetDataInMultipleColumnsByMonth(BudgetExplorerCommand command) {
      Assertion.Require(command, nameof(command));

      string filter = BuildFilter(command);

      var sql = "SELECT * FROM vw_Budget_Multicolumn_By_Month " +
                $"WHERE {filter}";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<BudgetDataInColumns>(op);
    }

    static internal FixedList<BudgetDataInColumns> GetBudgetDataInMultipleColumnsByMonth(string filter) {
      Assertion.Require(filter, nameof(filter));

      var sql = "SELECT * FROM vw_Budget_Multicolumn_By_Month " +
                $"WHERE {filter}";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<BudgetDataInColumns>(op);
    }


    static internal FixedList<BudgetEntry> GetBudgetEntries(OrganizationalUnit orgUnit,
                                                            BudgetAccount account,
                                                            int year, int month) {
      var filter = new Filter();

      if (!orgUnit.IsEmptyInstance) {
        filter.AppendAnd($"ACCT_ORG_UNIT_ID = {orgUnit.Id}");
      }
      if (!account.IsEmptyInstance) {
        filter.AppendAnd($"BDG_ENTRY_BUDGET_ACCT_ID = {account.Id}");
      }
      if (year > 0) {
        filter.AppendAnd($"BDG_ENTRY_YEAR = {year}");
      }
      if (month > 0) {
        filter.AppendAnd($"BDG_ENTRY_MONTH = {month}");
      }

      filter.AppendAnd($"BDG_ENTRY_STATUS = 'C'");

      var sql = "SELECT BDG_ENTRY_ID FROM VW_BUDGET_TRANSACTIONS_GRAL " +
                $"WHERE {filter.ToString()} " +
                $"ORDER BY BDG_ENTRY_YEAR, BDG_ENTRY_MONTH, BDG_TXN_APPLICATION_DATE, " +
                $"BDG_TXN_NUMBER, BDG_ENTRY_CONTROL_NO, BDG_ENTRY_BALANCE_COLUMN_ID";

      var op = DataOperation.Parse(sql);

      var entriesIds = DataReader.GetFieldValues<int>(op).ToFixedList();

      return entriesIds.Select(x => BudgetEntry.Parse(x)).ToFixedList();
    }


    static internal FixedList<BudgetTransaction> GetBudgetTransactions(OrganizationalUnit orgUnit,
                                                                       BudgetAccount account,
                                                                       int year, int month) {
      var filter = new Filter();

      if (!orgUnit.IsEmptyInstance) {
        filter.AppendAnd($"ACCT_ORG_UNIT_ID = {orgUnit.Id}");
      }
      if (!account.IsEmptyInstance) {
        filter.AppendAnd($"BDG_ENTRY_BUDGET_ACCT_ID = {account.Id}");
      }
      if (year > 0) {
        filter.AppendAnd($"BDG_ENTRY_YEAR = {year}");
      }
      if (month > 0) {
        filter.AppendAnd($"BDG_ENTRY_MONTH = {month}");
      }

      filter.AppendAnd($"BDG_ENTRY_STATUS = 'C'");

      var sql = "SELECT BDG_ENTRY_TXN_ID FROM VW_BUDGET_TRANSACTIONS_GRAL " +
                $"WHERE {filter.ToString()} " +
                $"ORDER BY BDG_ENTRY_YEAR, BDG_ENTRY_MONTH, BDG_TXN_APPLICATION_DATE";

      var op = DataOperation.Parse(sql);

      var txnsIds = DataReader.GetFieldValues<int>(op).ToFixedList();

      return txnsIds.SelectDistinct(x => BudgetTransaction.Parse(x)).ToFixedList();
    }


    static internal FixedList<BudgetDataInColumns> GetMonthBalances(Budget budget) {
      Assertion.Require(budget, nameof(budget));

      var sql = "SELECT * FROM vw_Budget_Multicolumn_By_Year " +
                $"WHERE BUDGET_ID = {budget.Id} AND " +
                $"BUDGET_YEAR = {budget.Year} " +
                "ORDER BY BUDGET_MONTH";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<BudgetDataInColumns>(op);
    }

    #region Helpers

    static private string BuildFilter(BudgetExplorerCommand command) {
      var filter = new Filter();

      filter.AppendAnd($"BUDGET_ID = {command.Budget.Id}");

      if (command.OrganizationalUnits.Count != 0) {
        filter.AppendAnd(
          SearchExpression.ParseInSet($"ORG_UNIT_ID", command.OrganizationalUnits.Select(x => x.Id))
        );
      }

      if (command.BudgetAccounts.Length != 0) {
        filter.AppendAnd(
          SearchExpression.ParseLike("ACCT_NUMBER",
                                     command.BudgetAccounts.ToFixedList().Select(x => $"{x}%"))
        );
      }

      if (!ExecutionServer.IsMinOrMaxDate(command.FromDate) && !ExecutionServer.IsMinOrMaxDate(command.ToDate)) {
        var dateFilter = $"({command.FromDate.Month} <= BUDGET_MONTH AND BUDGET_MONTH <= {command.ToDate.Month} AND " +
                         $"{command.FromDate.Year} <= BUDGET_YEAR AND BUDGET_YEAR <= {command.ToDate.Year})";

        filter.AppendAnd(dateFilter);
      }

      return filter.ToString();
    }

    #endregion Helpers

  }  // class BudgetTransactionDataService

}  // namespace Empiria.Budgeting.Explorer.Data
