/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Accounts                              Component : Web Api                               *
*  Assembly : Empiria.Budgeting.WebApi.dll                 Pattern   : Query Controller                      *
*  Type     : BudgetTypesQueryController                   License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Query web API used to retrieve budget types.                                                   *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Web.Http;

using Empiria.StateEnums;
using Empiria.WebApi;

using Empiria.Budgeting.Adapters;
using Empiria.Budgeting.UseCases;

using Empiria.Budgeting.Transactions;
using Empiria.Budgeting.Transactions.Adapters;
using Empiria.Budgeting.Transactions.UseCases;

namespace Empiria.Budgeting.WebApi {

  /// <summary>Query web API used to retrieve budget types.</summary>
  public class BudgetTypesQueryController : WebApiController {

    #region Web Apis

    [HttpGet]
    [Route("v2/budgeting/budget-types")]
    public CollectionModel GetBudgetTypes() {

      using (var usecases = BudgetTypesUseCases.UseCaseInteractor()) {
        FixedList<BudgetTypeDto> list = usecases.BudgetTypesList();

        return new CollectionModel(base.Request, list);
      }
    }


    [HttpGet]
    [Route("v2/budgeting/budget-types/for-transaction-edition")]
    public CollectionModel GetBudgetTypesForTransactionEdition([FromUri] TransactionStage stage = TransactionStage.All) {

      using (var usecases = BudgetTransactionUseCases.UseCaseInteractor()) {
        FixedList<BudgetTypeForEditionDto> list = usecases.GetBudgetTypesForTransactionEdition(stage);

        return new CollectionModel(base.Request, list);
      }
    }


    [HttpGet]
    [Route("v2/budgeting/organizational-units/for-transaction-edition")]
    public CollectionModel GetOrgUnitsForTransactionEdition([FromUri] string budgetUID,
                                                            [FromUri] string transactionTypeUID,
                                                            [FromUri] TransactionStage stage = TransactionStage.All) {

      using (var usecases = BudgetTransactionUseCases.UseCaseInteractor()) {
        FixedList<NamedEntityDto> list = usecases.GetOrgUnitsForTransactionEdition(budgetUID, transactionTypeUID, stage);

        return new CollectionModel(base.Request, list);
      }
    }


    [HttpGet]
    [Route("v2/budgeting/budget-programs")]
    public CollectionModel GetBudgetPrograms() {

      var programs = BudgetProgram.GetList()
                                  .Sort((x, y) => x.Code.CompareTo(y.Code));


      var namedList = programs.Select(x => new NamedEntityDto(x.UID, $"{x.Code} - {x.Name}"))
                              .ToFixedList();

      return new CollectionModel(base.Request, namedList);
    }


    [HttpGet]
    [Route("v2/budgeting/transaction-types")]
    public CollectionModel GetTransactionTypes() {

      var list = BudgetTransactionType.GetList()
                                      .FindAll(x => x.OperationType != BudgetOperationType.None);

      return new CollectionModel(base.Request, list.MapToNamedEntityList());
    }


    [HttpGet]
    [Route("v2/budgeting/budget-types/{budgetTypeUID}/transaction-types")]
    public CollectionModel GetTransactionTypes([FromUri] string budgetTypeUID) {

      using (var usecases = BudgetTransactionUseCases.UseCaseInteractor()) {
        FixedList<NamedEntityDto> transactionTypes = usecases.GetTransactionTypes(budgetTypeUID);

        return new CollectionModel(base.Request, transactionTypes);
      }
    }

    #endregion Web Apis

  }  // class BudgetTypesQueryController

}  // namespace Empiria.Budgeting.WebApi
