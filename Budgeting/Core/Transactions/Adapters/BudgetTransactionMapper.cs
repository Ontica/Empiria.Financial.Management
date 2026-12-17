/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Transactions                        Component : Adapters Layer                          *
*  Assembly : Empiria.Budgeting.Core.dll                 Pattern   : Mapping class                           *
*  Type     : BudgetTransactionMapper                    License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Maps BudgetTransaction instances to data transfer objects.                                     *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Documents;
using Empiria.Financial;
using Empiria.History;
using Empiria.StateEnums;

using Empiria.Billing;
using Empiria.Billing.Adapters;

using Empiria.Budgeting.Adapters;
using System.Linq;

namespace Empiria.Budgeting.Transactions.Adapters {

  /// <summary>Maps BudgetTransaction instances to data transfer objects.</summary>
  static public class BudgetTransactionMapper {

    #region Public mappers

    static internal BudgetTransactionHolderDto Map(BudgetTransaction transaction) {
      var byYearTransaction = new BudgetTransactionByYear(transaction);

      FixedList<Bill> bills = FixedList<Bill>.Empty;

      FixedList<DocumentDto> documents = DocumentServices.GetAllEntityDocuments(transaction);

      if (transaction.HasEntity) {
        var payableEntities = transaction.GetEntity().GetPayableEntities();

        bills = Bill.GetListFor(payableEntities);

        var payableDocs = DocumentServices.GetAllEntityDocuments((BaseObject) transaction.GetEntity());

        if (payableDocs.Count != 0) {
          documents = FixedList<DocumentDto>.Merge(documents, payableDocs);
        }
      }

      var relatedTxns = BudgetTransaction.GetRelatedTo(transaction);

      return new BudgetTransactionHolderDto {
        Transaction = MapTransaction(transaction),
        Entries = BudgetEntryMapper.MapToDescriptor(transaction.Entries),
        GroupedEntries = new BudgetEntriesByYearTableDto(byYearTransaction.GetEntries()),
        Taxes = MapTaxes(transaction),
        Bills = BillMapper.MapToBillStructure(bills),
        RelatedTransactions = MapToDescriptor(relatedTxns),
        Documents = documents,
        History = HistoryServices.GetEntityHistory(transaction),
        Actions = MapActions(transaction)
      };
    }


    static internal FixedList<BudgetTypeForEditionDto> MapBudgetTransactionTypesForEdition(FixedList<BudgetTransactionType> txnTypes) {

      var groupedTxnTypes = txnTypes.GroupBy(x => x.BudgetType)
                                    .Select(g => new {
                                      BudgetType = g.Key,
                                      Budgets = g.ToFixedList().SelectDistinctFlat(x => x.AvailableBudgets),
                                      TxnTypes = txnTypes.Intersect(g.ToFixedList())
                                    }).ToFixedList();

      return groupedTxnTypes.Select(x => MapBudgetTypeForEdition(x.BudgetType, x.Budgets, x.TxnTypes))
                            .ToFixedList();
    }


    static public BudgetTransactionDto MapTransaction(BudgetTransaction transaction) {

      return new BudgetTransactionDto {
        UID = transaction.UID,
        TransactionType = MapTransactionTypeForEdition(transaction.TransactionType),
        TransactionNo = transaction.TransactionNo,
        BudgetType = transaction.BaseBudget.BudgetType.MapToNamedEntity(),
        Budget = transaction.BaseBudget.MapToNamedEntity(),
        Description = transaction.Description,
        Justification = transaction.Justification,
        OperationSource = transaction.OperationSource.MapToNamedEntity(),
        BaseParty = transaction.BaseParty.MapToNamedEntity(),
        BaseEntityType = transaction.HasEntity ?
            transaction.GetEntity().Data.BudgetableType.MapToNamedEntity() : NamedEntityDto.Empty,
        BaseEntity = transaction.HasEntity ?
            transaction.GetEntity().MapToNamedEntity() : NamedEntityDto.Empty,
        BaseEntityNo = GetBaseEntityNo(transaction),
        AllowsOverdrafts = transaction.AllowsOverdrafts,
        Total = transaction.GetTotal(),
        RecordingDate = transaction.RequestedDate,
        RecordedBy = transaction.RecordedBy.MapToNamedEntity(),
        RequestedDate = transaction.RequestedDate,
        RequestedBy = transaction.RequestedBy.MapToNamedEntity(),
        AuthorizationDate = transaction.AuthorizationDate,
        AuthorizedBy = transaction.AuthorizedBy.MapToNamedEntity(),
        ApplicationDate = transaction.ApplicationDate,
        AppliedBy = transaction.AppliedBy.MapToNamedEntity(),
        Status = transaction.Status.MapToNamedEntity()
      };
    }


    static public FixedList<BudgetTransactionDescriptorDto> MapToDescriptor(FixedList<BudgetTransaction> transactions) {
      return transactions.Select(x => MapToDescriptor(x))
                         .ToFixedList();
    }


    static public BudgetTransactionDescriptorDto MapToDescriptor(BudgetTransaction transaction) {

      return new BudgetTransactionDescriptorDto {
        UID = transaction.UID,
        TransactionTypeName = transaction.TransactionType.DisplayName,
        BudgetTypeName = transaction.BaseBudget.BudgetType.DisplayName,
        BudgetName = transaction.BaseBudget.Name,
        TransactionNo = transaction.TransactionNo,
        Description = transaction.Description,
        Total = transaction.GetTotal(),
        BaseEntityNo = GetBaseEntityNo(transaction),
        OperationSourceName = transaction.OperationSource.Name,
        BasePartyName = transaction.BaseParty.Name,
        RecordingDate = transaction.RecordingDate,
        RecordedBy = transaction.RecordedBy.Name,
        RequestedDate = transaction.RequestedDate,
        RequestedBy = transaction.RequestedBy.Name,
        AuthorizationDate = transaction.AuthorizationDate,
        AuthorizedBy = transaction.AuthorizedBy.Name,
        ApplicationDate = transaction.ApplicationDate,
        AppliedBy = transaction.AppliedBy.Name,
        StatusName = transaction.Status.GetName(),
        RejectedReason = transaction.RejectedReason
      };
    }

    #endregion Public mappers

    #region Helpers

    static private string GetBaseEntityNo(BudgetTransaction transaction) {

      if (transaction.HasEntity && !transaction.GetEntity().Data.Provider.IsEmptyInstance) {
        return $"{transaction.GetEntity().Data.BudgetableNo} - " +
               $"{transaction.GetEntity().Data.Description} " +
               $"{transaction.GetEntity().Data.Provider.Name}";

      } else if (transaction.HasEntity) {
        return $"{transaction.GetEntity().Data.BudgetableNo} - " +
               $"{transaction.GetEntity().Data.Description}";

      } else {
        return "No aplica";
      }
    }

    static private BudgetTransactionActions MapActions(BudgetTransaction transaction) {

      var rules = new BudgetTransactionRules(transaction);

      decimal availableAmount = 0;

      if (rules.CanReleaseBudget) {

        var validator = new BudgetTransactionValidator(transaction);

        availableAmount = validator.AvailableAmount(transaction.OperationType.DepositColumn());
      }

      return new BudgetTransactionActions {
        CanAuthorize = rules.CanAuthorize,
        CanCancel = rules.CanCancel,
        CanClose = rules.CanClose,
        CanDelete = rules.CanDelete,
        CanEditDocuments = rules.CanEditDocuments,
        CanEditBudgetPrograms = rules.CanEditBudgetPrograms,
        CanReleaseBudget = rules.CanReleaseBudget && availableAmount > 0,
        CanReject = rules.CanReject,
        CanReopen = rules.CanReopen,
        CanReturnToEdition = rules.CanReturnToEdition,
        CanSendToAuthorization = rules.CanSendToAuthorization,
        CanUpdate = rules.CanUpdate,
        RequiresRelatedEntity = transaction.HasEntity ||
                                transaction.TransactionType.RequiresRelatedEntity,
      };
    }


    static private BudgetTypeForEditionDto MapBudgetTypeForEdition(BudgetType budgetType,
                                                                   FixedList<Budget> budgets,
                                                                   FixedList<BudgetTransactionType> txnTypes) {

      return new BudgetTypeForEditionDto {
        UID = budgetType.UID,
        Name = budgetType.DisplayName,
        Multiyear = budgetType.Multiyear,
        Budgets = MapBudgetsForEdition(budgets, txnTypes)
      };
    }


    static private FixedList<BudgetForEditionDto> MapBudgetsForEdition(FixedList<Budget> budgets, FixedList<BudgetTransactionType> txnTypes) {

      return budgets.Select(x => new BudgetForEditionDto {
        UID = x.UID,
        Name = x.Name,
        Year = x.Year,
        Type = x.BudgetType.MapToNamedEntity(),
        TransactionTypes = txnTypes.FindAll(y => y.AvailableBudgets.Contains(x))
                                   .Select(y => MapTransactionTypeForEdition(y))
                                   .ToFixedList(),
        SegmentTypes = BudgetSegmentTypesMapper.Map(x.BudgetType.StdAccountCategories),
      }).ToFixedList();
    }


    static private FixedList<TaxEntryDto> MapTaxes(BudgetTransaction transaction) {
      if (!transaction.HasEntity) {
        return FixedList<TaxEntryDto>.Empty;
      }
      FixedList<ITaxEntry> taxes = transaction.GetEntity().Taxes;

      return taxes.Select(x => MapTaxes(x))
                  .ToFixedList();
    }


    static private TaxEntryDto MapTaxes(ITaxEntry taxEntry) {
      return new TaxEntryDto {
        TaxType = taxEntry.TaxType.MapToNamedEntity(),
        Total = taxEntry.Total
      };
    }


    static private TransactionTypeForEditionDto MapTransactionTypeForEdition(BudgetTransactionType txnType) {
      return new TransactionTypeForEditionDto {
        UID = txnType.UID,
        Name = txnType.DisplayName,
        AskForAllowsOverdrafts = txnType.AllowsOverdrafts,
        ManualEdition = txnType.ManualEdition,
        OperationSources = txnType.OperationSources.MapToNamedEntityList(),
        RelatedEntityTypes = txnType.RelatedEntityTypes.MapToNamedEntityList(),
        EntriesRules = MapTransactionTypeEntriesRules(txnType)
      };
    }


    static private TransactionTypeEntriesRulesDto MapTransactionTypeEntriesRules(BudgetTransactionType txnType) {
      return new TransactionTypeEntriesRulesDto {
        BalanceColumns = txnType.BalanceColumns.MapToNamedEntityList(),
        SelectProduct = txnType.SelectProduct,
        SelectParty = txnType.SelectParty,
        Years = txnType.AvailableYears
      };
    }

    #endregion Helpers

  }  // class BudgetTransactionMapper

}  // namespace Empiria.Budgeting.Transactions.Adapters
