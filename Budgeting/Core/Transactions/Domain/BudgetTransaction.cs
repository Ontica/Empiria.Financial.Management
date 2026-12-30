/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Budget Transactions                        Component : Domain Layer                            *
*  Assembly : Empiria.Budgeting.Transactions.dll         Pattern   : Partitioned Aggregate Root              *
*  Type     : BudgetTransaction                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Partitioned type that represents a budget transaction with its entries.                        *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Linq;

using Empiria.Financial;
using Empiria.Json;
using Empiria.Ontology;
using Empiria.Parties;
using Empiria.Products;
using Empiria.StateEnums;

using Empiria.Budgeting.Transactions.Data;

namespace Empiria.Budgeting.Transactions {

  /// <summary>Partitioned type that represents a budget transaction with its entries.</summary>
  [PartitionedType(typeof(BudgetTransactionType))]
  public class BudgetTransaction : BaseObject, INamedEntity {

    #region Fields

    private readonly string TO_ASSIGN_TRANSACTION_NO = "Por asignar";

    private Lazy<List<BudgetEntry>> _entries = new Lazy<List<BudgetEntry>>();
    private List<BudgetEntry> _deletedEntries = new List<BudgetEntry>();

    #endregion Fields

    #region Constructors and parsers

    protected BudgetTransaction(BudgetTransactionType powertype) : base(powertype) {
      // Required by Empiria Framework for all partitioned types.
    }

    public BudgetTransaction(BudgetTransactionType transactionType,
                             Budget baseBudget) : base(transactionType) {
      Assertion.Require(baseBudget, nameof(baseBudget));

      BaseBudget = baseBudget;
      EntityTypeId = -1;
      EntityId = -1;

      RecordedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);
      PostedBy = RecordedBy;
    }

    public BudgetTransaction(BudgetTransactionType transactionType,
                             Budget baseBudget,
                             IBudgetable budgetable) : this(transactionType, baseBudget) {

      Assertion.Require(budgetable, nameof(budgetable));

      EntityTypeId = budgetable.Data.BudgetableType.Id;
      EntityId = budgetable.Id;
    }


    static public BudgetTransaction Parse(int id) => ParseId<BudgetTransaction>(id);

    static public BudgetTransaction Parse(string uid) => ParseKey<BudgetTransaction>(uid);

    static public BudgetTransaction TryParse(string transactionNo) {
      return TryParse<BudgetTransaction>($"BDG_TXN_NUMBER = '{transactionNo}'");
    }


    static public FixedList<BudgetTransaction> GetFor(IBudgetable budgetable) {
      return BudgetTransactionDataService.GetTransactions(budgetable);
    }


    static public FixedList<BudgetTransaction> GetRelatedTo(BudgetTransaction transaction) {
      var txns = BudgetTransactionDataService.GetRelatedTransactions(transaction);

      if (transaction.HasEntity) {
        txns = FixedList<BudgetTransaction>.MergeDistinct(GetFor(transaction.GetEntity()), txns);
      }

      return txns.OrderBy(x => x.EntityId)
                 .ThenBy(x => x.ApplicationDate)
                 .ThenBy(x => x.PostingTime)
                 .ToFixedList();
    }


    static public BudgetTransaction Empty => ParseEmpty<BudgetTransaction>();

    protected override void OnLoad() {
      Reload();
    }

    #endregion Constructors and parsers

    #region Properties

    public BudgetTransactionType TransactionType {
      get {
        return (BudgetTransactionType) base.GetEmpiriaType();
      }
    }


    public BudgetOperationType OperationType {
      get {
        return TransactionType.OperationType;
      }
    }


    [DataField("BDG_TXN_BASE_BUDGET_ID")]
    public Budget BaseBudget {
      get; private set;
    }


    [DataField("BDG_TXN_BASE_PARTY_ID")]
    public Party BaseParty {
      get; private set;
    }


    [DataField("BDG_TXN_NUMBER")]
    public string TransactionNo {
      get; private set;
    }


    [DataField("BDG_TXN_DESCRIPTION")]
    public string Description {
      get; private set;
    }


    [DataField("BDG_TXN_JUSTIFICATION")]
    public string Justification {
      get; private set;
    }


    public Currency Currency {
      get {
        return ExtensionData.Get("currencyId", Currency.Default);
      }
      private set {
        ExtensionData.SetIf("currencyId", value.Id, value != Currency.Default && value != Currency.Empty);
      }
    }


    public decimal ExchangeRate {
      get {
        return ExtensionData.Get("exchangeRate", decimal.One);
      }
      private set {
        ExtensionData.SetIf("exchangeRate", value, value != decimal.Zero && value != decimal.One);
      }
    }


    public bool AllowsOverdrafts {
      get {
        return ExtensionData.Get("allowsOverdrafts", false);
      }
      private set {
        ExtensionData.SetIf("allowsOverdrafts", value, value);
      }
    }


    public BudgetOrderExtensionData OrderData {
      get {
        return ExtensionData.Get("orderData", BudgetOrderExtensionData.Empty);
      }
      private set {
        ExtensionData.SetIf("orderData", value, !value.IsEmptyInstance);
      }
    }


    [DataField("BDG_TXN_IDENTIFICATORS")]
    private string _identificators = string.Empty;

    public FixedList<string> Identificators {
      get {
        return EmpiriaString.Tagging(_identificators);
      }
    }


    [DataField("BDG_TXN_TAGS")]
    private string _tags = string.Empty;

    public FixedList<string> Tags {
      get {
        return EmpiriaString.Tagging(_tags);
      }
    }


    [DataField("BDG_TXN_ENTITY_TYPE_ID")]
    private int EntityTypeId {
      get; set;
    }


    [DataField("BDG_TXN_ENTITY_ID")]
    private int EntityId {
      get; set;
    }


    public bool HasEntity {
      get {
        return EntityTypeId != -1 && EntityId != -1;
      }
    }


    public IBudgetable GetEntity() {
      Assertion.Require(HasEntity, "This budget transaction has no associated budgetable entity.");

      return (IBudgetable) Parse(EntityTypeId, EntityId);
    }


    [DataField("BDG_TXN_PAYABLE_ID")]
    public int PayableId {
      get; private set;
    }


    [DataField("BDG_TXN_APPLICATION_DATE")]
    public DateTime ApplicationDate {
      get; private set;
    }


    [DataField("BDG_TXN_APPLIED_BY_ID")]
    public Party AppliedBy {
      get; private set;
    }


    [DataField("BDG_TXN_RECORDING_DATE")]
    public DateTime RecordingDate {
      get; private set;
    }


    [DataField("BDG_TXN_RECORDED_BY_ID")]
    public Party RecordedBy {
      get; private set;
    }


    [DataField("BDG_TXN_AUTHORIZATION_TIME")]
    public DateTime AuthorizationDate {
      get; private set;
    }


    [DataField("BDG_TXN_AUTHORIZED_BY_ID")]
    public Party AuthorizedBy {
      get; private set;
    }


    [DataField("BDG_TXN_REQUESTED_TIME")]
    public DateTime RequestedDate {
      get; private set;
    }


    [DataField("BDG_TXN_REQUESTED_BY_ID")]
    public Party RequestedBy {
      get; private set;
    }


    [DataField("BDG_TXN_SOURCE_ID")]
    public OperationSource OperationSource {
      get; private set;
    }


    [DataField("BDG_TXN_EXT_DATA")]
    internal protected JsonObject ExtensionData {
      get; private set;
    }


    [DataField("BDG_TXN_POSTING_TIME")]
    public DateTime PostingTime {
      get; private set;
    }


    [DataField("BDG_TXN_POSTED_BY_ID")]
    public Party PostedBy {
      get; private set;
    }


    [DataField("BDG_TXN_STATUS", Default = TransactionStatus.Pending)]
    public TransactionStatus Status {
      get; private set;
    }


    public bool WasReopened {
      get {
        return ExtensionData.Get("wasReopened", false);
      }
      private set {
        ExtensionData.SetIf("wasReopened", value, value);
      }
    }


    public virtual string Keywords {
      get {
        return TransactionNo.ToLower() + " " +
          EmpiriaString.BuildKeywords(Description,
                                      HasEntity ? GetEntity().Data.Keywords : string.Empty,
                                      _identificators, _tags,
                                      TransactionType.DisplayName,
                                      BaseBudget.Keywords, BaseParty.Keywords);
      }
    }


    public FixedList<BudgetEntry> Entries {
      get {
        return _entries.Value
                       .OrderBy(x => x.BudgetAccount.OrganizationalUnit.Code)
                       .ThenBy(x => x.BudgetAccount.Code)
                       .ToFixedList();
      }
    }



    public bool HasTransactionNo {
      get {
        return TransactionNo.Length != 0 &&
               TransactionNo != TO_ASSIGN_TRANSACTION_NO;
      }
    }


    public bool HandleTaxes {
      get {
        return ExtensionData.Get("handleTaxes", true);
      }
      private set {
        ExtensionData.SetIf("handleTaxes", value, !value);
      }
    }


    public bool HasNonCurrentYearEntries {
      get {
        return _entries.Value.Any(x => x.Budget.IsBudgetable &&
                                      !x.Budget.IsCurrentYear);
      }
    }


    public bool HasPastYearBudget {
      get {
        if (Entries.Count == 0) {
          return BaseBudget.IsPastYear;
        }

        return HasPastYearEntries;
      }
    }


    public bool HasPastYearEntries {
      get {
        return _entries.Value.Any(x => x.Budget.IsPastYear);
      }
    }


    public bool IsMultiYear {
      get {
        return _entries.Value.ToFixedList()
                             .SelectDistinct(x => x.Budget.Year)
                             .Count() > 1;
      }
    }


    public string RejectedReason {
      get {
        return ExtensionData.Get("rejectedReason", string.Empty);
      }
      private set {
        ExtensionData.SetIfValue("rejectedReason", value);
      }
    }

    string INamedEntity.Name {
      get {
        return $"({TransactionNo}) {Description}";
      }
    }


    public bool InProcess {
      get {
        return Status == TransactionStatus.Pending ||
               Status == TransactionStatus.Suspended ||
               Status == TransactionStatus.OnAuthorization ||
               Status == TransactionStatus.Authorized ||
               Status == TransactionStatus.Signed;
      }
    }


    public bool IsClosed {
      get {
        return Status == TransactionStatus.Closed;
      }
    }


    internal BudgetTransactionRules Rules {
      get {
        return new BudgetTransactionRules(this);
      }
    }

    #endregion Properties

    #region Methods

    internal BudgetEntry AddEntry(BudgetEntry newEntry) {
      Assertion.Require(Rules.CanUpdate, "Current user can not update this transaction.");
      Assertion.Require(newEntry, nameof(newEntry));
      Assertion.Require(newEntry.Transaction.Equals(this), "BudgetTransaction mismatch.");

      _entries.Value.Add(newEntry);

      return newEntry;
    }


    internal BudgetEntry AddAdjustmentEntry(BudgetEntry newEntry) {
      Assertion.Require(newEntry, nameof(newEntry));
      Assertion.Require(newEntry.Transaction.Equals(this), "BudgetTransaction mismatch.");
      Assertion.Require(newEntry.IsAdjustment, "Entry must be an adjustment.");
      Assertion.Require(newEntry.BalanceColumn == BalanceColumn.Expanded || newEntry.BalanceColumn == BalanceColumn.Reduced,
                        "Entry must be an adjustment with a valid balance column.");

      _entries.Value.Add(newEntry);

      return newEntry;
    }


    public BudgetEntry AddEntry(BudgetEntryFields entryFields) {
      Assertion.Require(Rules.CanUpdate, "Current user can not update this transaction.");

      Assertion.Require(entryFields, nameof(entryFields));

      var entry = new BudgetEntry(this, entryFields.Year, entryFields.Month);

      entry.Update(entryFields);

      _entries.Value.Add(entry);

      return entry;
    }


    public void Authorize() {
      Assertion.Require(Rules.CanAuthorize, "Current user can not authorize this transaction.");

      if (!HasTransactionNo) {
        TransactionNo = BudgetTransactionDataService.GetNextTransactionNo(this);
      }

      GenerateControlCodes();

      AuthorizedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

      AuthorizationDate = CalculateApplicationDate();

      Status = TransactionStatus.Authorized;
    }


    public void Cancel(string reason) {
      Assertion.Require(reason, nameof(reason));

      Assertion.Require(Rules.CanCancel,
                        $"Can not cancel this budget transaction. Its status is {Status.GetName()}.");


      if (this.OperationType == BudgetOperationType.Request) {
        var txns = GetRelatedTo(this)
                   .FindAll(x => x.ApplicationDate >= this.ApplicationDate &&
                                 x.Id > this.Id &&
                                 x.Status != TransactionStatus.Canceled &&
                                 x.Status != TransactionStatus.Rejected);

        if (txns.Count != 0) {
          Assertion.RequireFail("Para cancelar esta transacción se requiere cancelar " +
                                $"primero la transacción {txns.Last().TransactionNo}.");
        }

      } else {

        var txns = GetRelatedTo(this)
           .FindAll(x => x.ApplicationDate >= this.ApplicationDate &&
                         x.Id > this.Id &&
                         x.Status != TransactionStatus.Canceled &&
                         x.Status != TransactionStatus.Rejected &&
                         x.EntityId == this.EntityId);

        if (txns.Count != 0) {
          Assertion.RequireFail("Para cancelar esta transacción se requiere cancelar " +
                                $"primero la transacción {txns.Last().TransactionNo}.");
        }

      }

      RejectedReason = EmpiriaString.Clean(reason);

      Status = TransactionStatus.Canceled;

      Entries.ToList()
             .ForEach(x => x.Reject());
    }


    public void Close() {
      Assertion.Require(!HasPastYearBudget,
                        "No es posible cerrar una transacción presupuestal " +
                        "que corresponde a ejercicios presupuestales anteriores.");

      if (OperationType != BudgetOperationType.Adjustment &&
          OperationType != BudgetOperationType.Exercise) {

        Assertion.Require(Rules.CanClose, "Current user can not close this transaction.");

        AppliedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

        ApplicationDate = CalculateApplicationDate();
      }

      Status = TransactionStatus.Closed;

      Entries.ToList()
             .ForEach(x => x.Close());
    }


    public void Close(IIdentifiable payable, Party applicationParty) {

      Assertion.Require(OperationType == BudgetOperationType.Exercise,
                       "Invalid operation type for closing budget transaction.");

      if (this.IsNew) {
        Save();
      }

      if (!HasTransactionNo) {
        TransactionNo = BudgetTransactionDataService.GetNextTransactionNo(this);
      }

      PostingTime = DateTime.Now;
      RequestedDate = ApplicationDate;
      AuthorizationDate = ApplicationDate;
      RecordingDate = ApplicationDate;

      PostedBy = applicationParty;
      RecordedBy = applicationParty;
      AuthorizedBy = applicationParty;
      AppliedBy = applicationParty;
      RequestedBy = applicationParty;

      SetPayable(payable);

      GenerateControlCodes();

      Status = TransactionStatus.Closed;

      Entries.ToList()
             .ForEach(x => x.Close());
    }


    internal void DeleteOrCancel() {
      Assertion.Require(Rules.CanDelete, "Current user can not delete or cancel this transaction.");

      Assertion.Require(Status == TransactionStatus.Pending,
                       $"Can not delete or cancel budget transaction. Its status is {Status.GetName()}.");

      if (HasTransactionNo) {
        Status = TransactionStatus.Canceled;
      } else {
        TransactionNo = "Eliminada";
        Status = TransactionStatus.Deleted;
      }

      Entries.ToList()
             .ForEach(x => x.Reject());
    }


    internal BudgetEntry GetEntry(string budgetEntryUID) {
      Assertion.Require(budgetEntryUID, nameof(budgetEntryUID));

      BudgetEntry entry = _entries.Value.Find(x => x.UID == budgetEntryUID);

      Assertion.Require(entry, $"Budget entry with UID '{budgetEntryUID}' not found.");

      return entry;
    }


    [DataField("BDG_TXN_TOTAL")]
    private decimal _total = 0;

    public decimal GetTotal() {
      if (_entries.IsValueCreated) {
        return _entries.Value.FindAll(x => x.NotAdjustment).Sum(x => x.Deposit);
      } else {
        return _total;
      }
    }


    internal void SetHandleTaxesFlag(bool flag) {
      HandleTaxes = flag;
    }


    protected override void OnSave() {

      if (IsNew && Status != TransactionStatus.Closed) {

        if (!HasTransactionNo) {
          TransactionNo = TO_ASSIGN_TRANSACTION_NO;
        }

        RecordedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

        RecordingDate = CalculateApplicationDate();

        PostedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);
        PostingTime = DateTime.Now;

      } else if (Status == TransactionStatus.Pending) {
        RecordedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

        RecordingDate = CalculateApplicationDate();
      }

      BudgetTransactionDataService.WriteTransaction(this);

      foreach (var entry in _entries.Value) {
        entry.Save();
      }
      foreach (var deletedEntry in _deletedEntries) {
        deletedEntry.Save();
      }
      _deletedEntries.Clear();
    }


    public void Reopen() {
      Assertion.Require(Rules.CanReopen, "Current user can not reopen this transaction.");

      AppliedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

      ApplicationDate = CalculateApplicationDate();

      WasReopened = true;

      Status = TransactionStatus.OnAuthorization;
    }


    public void ReturnToEdition() {
      Assertion.Require(Rules.CanReturnToEdition,
                        "Current user can not return this transaction to edition.");

      AppliedBy = Party.Empty;
      AuthorizedBy = Party.Empty;
      RequestedBy = Party.Empty;

      ApplicationDate = ExecutionServer.DateMaxValue;
      AuthorizationDate = ExecutionServer.DateMaxValue;
      RequestedDate = ExecutionServer.DateMaxValue;

      Status = TransactionStatus.Pending;

      Entries.ToList()
             .ForEach(x => x.SetAsPending());
    }


    internal void Reject(string reason) {
      Assertion.Require(reason, nameof(reason));

      Assertion.Require(Rules.CanReject,
                        $"Can not reject this budget transaction. Its status is {Status.GetName()}.");

      TransactionNo = "Rechazada";

      RejectedReason = EmpiriaString.Clean(reason);

      Status = TransactionStatus.Rejected;

      Entries.ToList()
             .ForEach(x => x.Reject());
    }


    public void SendToAuthorization() {
      Assertion.Require(Rules.CanSendToAuthorization,
                        "Current user can not send this transaction to authorization.");

      if (!HasTransactionNo) {
        TransactionNo = BudgetTransactionDataService.GetNextTransactionNo(this);
      }

      PostedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);

      RequestedBy = PostedBy;

      RequestedDate = CalculateApplicationDate();

      Status = TransactionStatus.OnAuthorization;

      if (OperationType == BudgetOperationType.Request) {
        Entries.ToList()
               .ForEach(x => x.Close());
      }
    }


    public void SetPayable(IIdentifiable payable) {
      Assertion.Require(OperationType == BudgetOperationType.ApprovePayment ||
                        OperationType == BudgetOperationType.Exercise, "Invalid operation type.");

      PayableId = payable.Id;

      MarkAsDirty();
    }


    internal void RemoveEntry(BudgetEntry entry) {
      Assertion.Require(Rules.CanUpdate, "Current user can not update this transaction.");
      Assertion.Require(entry, nameof(entry));
      Assertion.Require(_entries.Value.Contains(entry),
                        "Entry to remove does not belong to this transaction.");

      entry.Delete();

      _deletedEntries.Add(entry);
      _entries.Value.Remove(entry);
    }


    internal BudgetEntry TryGetEntry(BudgetEntryFields fields) {
      var column = Patcher.Patch(fields.BalanceColumnUID, BalanceColumn.Empty);
      var account = Patcher.Patch(fields.BudgetAccountUID, BudgetAccount.Empty);
      var product = Patcher.Patch(fields.ProductUID, Product.Empty);
      var productUnit = Patcher.Patch(fields.ProductUnitUID, ProductUnit.Empty);
      var costObject = Patcher.Patch(fields.CostObjectUID, FinancialCostObject.Empty);
      var currency = Patcher.Patch(fields.CurrencyUID, BaseBudget.BudgetType.Currency);

      return _entries.Value.Find(x => x.BalanceColumn.Equals(column) &&
                                      x.BudgetAccount.Equals(account) &&
                                      x.Product.Equals(product) &&
                                      x.ProductUnit.Equals(productUnit) &&
                                      x.CostObject.Equals(costObject) &&
                                      x.Currency.Equals(currency) &&
                                      x.Year == fields.Year &&
                                      x.Month == fields.Month);
    }


    public void Update(BudgetTransactionFields fields) {
      Assertion.Require(Rules.CanUpdate, "Current user can not update this transaction.");
      Assertion.Require(fields, nameof(fields));

      fields.EnsureValid();

      Description = EmpiriaString.Clean(fields.Description);
      Justification = EmpiriaString.Clean(fields.Justification);
      BaseParty = Patcher.Patch(fields.BasePartyUID, BaseParty);
      Currency = Patcher.Patch(fields.CurrencyUID, Currency);
      ExchangeRate = Patcher.Patch(fields.ExchangeRate, ExchangeRate);
      AllowsOverdrafts = fields.AllowsOverdrafts && TransactionType.AllowsOverdrafts;
      RequestedBy = Patcher.Patch(fields.RequestedByUID, RequestedBy);
      PayableId = fields.PayableId;
      OperationSource = Patcher.Patch(fields.OperationSourceUID, OperationSource);
      ApplicationDate = Patcher.Patch(fields.ApplicationDate, ApplicationDate);
    }


    internal void UpdateBudgetPrograms(BudgetProgram budgetProgram,
                                       FixedList<BudgetEntry> budgetEntries) {
      Assertion.Require(budgetProgram, nameof(budgetProgram));
      Assertion.Require(budgetEntries, nameof(budgetEntries));

      foreach (var toUpdateEntry in budgetEntries) {
        var entry = GetEntry(toUpdateEntry.UID);

        entry.SetBudgetProgram(budgetProgram);
      }
    }


    internal void UpdateEntry(BudgetEntry budgetEntry, BudgetEntryFields fields) {
      Assertion.Require(Rules.CanUpdate,
                        "Current user can not update this transaction.");

      var currentEntry = TryGetEntry(fields);

      budgetEntry.Update(fields);
    }


    internal void UpdateReopenedEntry(BudgetEntry budgetEntry,
                                      BudgetEntryFields fields) {

      Assertion.Require(!HasPastYearBudget,
                  "No es posible modificar una transacción presupuestal " +
                  "que corresponde a ejercicios presupuestales anteriores.");


      budgetEntry.UpdateReopened(fields);

      if (HasEntity) {
        var entity = GetEntity();

        ((BaseObject) entity).RestoreCache();
      }

      Reload();
    }


    internal void UpdateEntries(FixedList<BudgetEntry> entries) {
      Assertion.Require(Rules.CanUpdate, "Current user can not update this transaction.");
      Assertion.Require(entries, nameof(entries));

      Assertion.Require(entries.CountAll(x => x.Transaction.Equals(this)) == entries.Count,
                        "All entries must belong to this transaction.");

      foreach (var entry in entries) {
        if (entry.IsNew) {
          _entries.Value.Add(entry);
        } else if (entry.Status == TransactionStatus.Deleted) {
          _deletedEntries.Add(entry);
          _entries.Value.Remove(entry);
        }
      }
    }

    #endregion Methods

    #region Helpers

    private DateTime CalculateApplicationDate() {
      return ApplicationDate.Date < DateTime.Now.Date &&
                            ApplicationDate.Year == BaseBudget.Year ? ApplicationDate.Date : DateTime.Now;
    }


    private void GenerateControlCodes() {

      if (WasReopened) {
        return;
      }

      if (OperationType == BudgetOperationType.Request) {

        BudgetTransactionDataService.GenerateRequestControlCodes(this);


      } else if (OperationType == BudgetOperationType.Commit) {

        BudgetTransactionDataService.CopyRelatedEntryControlCodes(this);

      } else if (OperationType == BudgetOperationType.ApprovePayment) {

        BudgetTransactionDataService.GenerateApprovedPaymentControlCodes(this);

      } else if (OperationType == BudgetOperationType.Exercise) {

        BudgetTransactionDataService.CopyRelatedEntryControlCodes(this);
      }
    }


    private void Reload() {
      _entries = new Lazy<List<BudgetEntry>>(() => BudgetTransactionDataService.GetTransactionEntries(this));
    }

    #endregion Helpers

  }  // class BudgetTransaction

}  // namespace Empiria.Budgeting.Transactions
