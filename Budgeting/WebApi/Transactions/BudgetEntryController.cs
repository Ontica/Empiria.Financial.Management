/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Explorer                              Component : Web Api                               *
*  Assembly : Empiria.Budgeting.WebApi.dll                 Pattern   : Web Api Controller                    *
*  Type     : BudgetEntryController                        License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Web API used to retrieve and edit budget transaction's entries.                                *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Web.Http;

using Empiria.DynamicData;
using Empiria.WebApi;

using Empiria.Financial.Adapters;

using Empiria.Budgeting.Explorer.UseCases;

using Empiria.Budgeting.Transactions.Adapters;
using Empiria.Budgeting.Transactions.UseCases;

namespace Empiria.Budgeting.Transactions.WebApi {

  /// <summary>Web API used to retrieve and edit budget transaction's entries.</summary>
  public class BudgetEntryController : WebApiController {

    #region Query Web Apis

    [HttpGet]
    [Route("v2/budgeting/transactions/{transactionUID:guid}/entries/{entryUID:guid}")]
    public SingleObjectModel GetBudgetEntry([FromUri] string transactionUID,
                                            [FromUri] string entryUID) {

      using (var usecases = BudgetTransactionUseCases.UseCaseInteractor()) {

        BudgetEntryDto budgetEntry = usecases.GetBudgetEntry(transactionUID, entryUID);

        return new SingleObjectModel(base.Request, budgetEntry);
      }
    }


    [HttpPost]
    [Route("v1/tooling/record-search/budget-control-no-entries")]
    public SingleObjectModel SearchBudgetControlNoEntries([FromBody] RecordsSearchQuery query) {

      query.QueryType = RecordSearchQueryType.BudgetControlNoEntries;

      using (var services = BudgetExplorerUseCases.UseCaseInteractor()) {
        DynamicDto<BudgetEntryDto> entries = services.SearchBudgetControlNoEntries(query);

        return new SingleObjectModel(base.Request, entries);
      }
    }


    #endregion Query Web Apis

    #region Command Web Apis

    [HttpPost]
    [Route("v2/budgeting/transactions/{transactionUID:guid}/entries")]
    public SingleObjectModel CreateBudgetEntry([FromUri] string transactionUID,
                                               [FromBody] BudgetEntryFields fields) {

      fields.TransactionUID = transactionUID;

      var txn = BudgetTransaction.Parse(transactionUID);

      Assertion.Require(!txn.WasReopened, "No se pueden crear nuevas entradas en una transacción reabierta.");

      using (var usecases = BudgetTransactionEditionUseCases.UseCaseInteractor()) {

        BudgetEntryDto budgetEntry = usecases.CreateBudgetEntry(fields);

        return new SingleObjectModel(base.Request, budgetEntry);
      }
    }


    [HttpDelete]
    [Route("v2/budgeting/transactions/{transactionUID:guid}/entries/{entryUID:guid}")]
    public NoDataModel RemoveBudgetEntry([FromUri] string transactionUID,
                                         [FromUri] string entryUID) {

      var txn = BudgetTransaction.Parse(transactionUID);

      Assertion.Require(!txn.WasReopened, "No se pueden eliminar entradas en una transacción reabierta.");

      using (var usecases = BudgetTransactionEditionUseCases.UseCaseInteractor()) {
        _ = usecases.RemoveBudgetEntry(transactionUID, entryUID);

        return new NoDataModel(base.Request);
      }
    }


    [HttpPut, HttpPatch]
    [Route("v2/budgeting/transactions/{transactionUID:guid}/entries/{entryUID:guid}")]
    public SingleObjectModel UpdateBudgetEntry([FromUri] string transactionUID,
                                               [FromUri] string entryUID,
                                               [FromBody] BudgetEntryFields fields) {

      fields.TransactionUID = transactionUID;

      var txn = BudgetTransaction.Parse(transactionUID);

      using (var usecases = BudgetTransactionEditionUseCases.UseCaseInteractor()) {

        BudgetEntryDto budgetEntry;

        if (txn.WasReopened) {
          budgetEntry = usecases.UpdateReopenedBudgetEntry(entryUID, fields);
        } else {
          budgetEntry = usecases.UpdateBudgetEntry(entryUID, fields);
        }

        return new SingleObjectModel(base.Request, budgetEntry);
      }
    }


    [HttpPost]
    [Route("v2/budgeting/transactions/{transactionUID:guid}/update-budget-programs")]
    public SingleObjectModel UpdateBudgetPrograms([FromUri] string transactionUID,
                                                  [FromBody] UpdateBudgetProgramsFields fields) {

      var txn = BudgetTransaction.Parse(transactionUID);

      var budgetProgram = BudgetProgram.Parse(fields.BudgetProgramUID);

      var txnEntries = fields.BudgetEntries.ToFixedList()
                                           .Select(x => BudgetEntry.Parse(x))
                                           .ToFixedList();

      using (var usecases = BudgetTransactionEditionUseCases.UseCaseInteractor()) {

        BudgetTransactionHolderDto holder = usecases.UpdateBudgetPrograms(txn, budgetProgram, txnEntries);

        return new SingleObjectModel(base.Request, holder);
      }
    }

    #endregion Command Web Apis

  }  // class BudgetEntryController



  public class UpdateBudgetProgramsFields {

    public string BudgetProgramUID {
      get; set;
    } = string.Empty;


    public string[] BudgetEntries {
      get; set;
    } = new string[0];

  }  // class UpdateBudgetProgramsFields

}  // namespace Empiria.Budgeting.Transactions.WebApi
