/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : FinancialAccounts                          Component : Domain Layer                            *
*  Assembly : Empiria.Financial.Core.dll                 Pattern   : Aggregate Partitioned Type              *
*  Type     : FinancialAccount                           License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Partitioned type that represents a financial account as an aggregate of account operations.    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;

using Empiria.Json;
using Empiria.Ontology;
using Empiria.Parties;
using Empiria.StateEnums;

using Empiria.Financial.Data;
using Empiria.Financial.Projects;

using Empiria.Financial.Adapters;

namespace Empiria.Financial {

  /// <summary>Partitioned type that represents a financial account as
  /// an aggregate of account operations.</summary>
  [PartitionedType(typeof(FinancialAccountType))]
  public class FinancialAccount : BaseObject, INamedEntity {

    #region Fields

    private Lazy<List<FinancialAccount>> _operations = new Lazy<List<FinancialAccount>>();
    private List<FinancialAccount> _deletedOperations = new List<FinancialAccount>();

    static readonly private Lazy<List<FinancialAccount>> _cache =
                                          new Lazy<List<FinancialAccount>>(() => GetAllAccounts());

    #endregion Fields

    #region Constructors and parsers

    protected FinancialAccount(FinancialAccountType powertype) : base(powertype) {
      // Required by Empiria Framework
    }


    public FinancialAccount(FinancialAccountType accountType, StandardAccount stdAccount,
                            OrganizationalUnit orgUnit) : base(accountType) {

      Assertion.Require(stdAccount, nameof(stdAccount));
      Assertion.Require(!stdAccount.IsEmptyInstance, nameof(stdAccount));
      Assertion.Require(orgUnit, nameof(orgUnit));
      Assertion.Require(!orgUnit.IsEmptyInstance, nameof(orgUnit));

      StandardAccount = stdAccount;
      Currency = Currency.Default;

      Description = stdAccount.Description;

      Organization = Parties.Organization.Primary;
      OrganizationalUnit = orgUnit;

      StartDate = DateTime.Today;
    }


    public FinancialAccount(FinancialAccountType accountType, StandardAccount stdAccount,
                            OrganizationalUnit orgUnit, FinancialProject project)
                    : this(accountType, stdAccount, orgUnit) {

      Assertion.Require(project, nameof(project));
      Assertion.Require(!project.IsEmptyInstance, nameof(project));

      Project = project;
    }

    static public FinancialAccount Parse(int id) => ParseId<FinancialAccount>(id);

    static public FinancialAccount Parse(string uid) => ParseKey<FinancialAccount>(uid);

    static public FinancialAccount Empty => ParseEmpty<FinancialAccount>();

    static public FinancialAccount FEES_TAXES_ACCOUNT => Parse(222834);

    static public FixedList<FinancialAccount> GetList() {
      return _cache.Value.ToFixedList();
    }


    static public FixedList<FinancialAccount> GetList(Predicate<FinancialAccount> predicate) {
      Assertion.Require(predicate, nameof(predicate));

      return _cache.Value.FindAll(x => predicate.Invoke(x))
                         .ToFixedList();
    }


    static public FinancialAccount TryParseWithAccountNo(FinancialAccountType accountType,
                                                 string accountNo) {
      Assertion.Require(accountType, nameof(accountType));
      Assertion.Require(accountNo, nameof(accountNo));

      return GetList().Find(x => x.FinancialAccountType.Equals(accountType) &&
                                 x.AccountNo == accountNo);
    }


    static public FinancialAccount TryParseWithSubledgerAccount(string subledgerAccountNo) {
      Assertion.Require(subledgerAccountNo, nameof(subledgerAccountNo));

      return GetList().Find(x => x.SubledgerAccountNo == subledgerAccountNo && !x.IsOperationAccount);
    }


    protected override void OnLoad() {
      _operations = new Lazy<List<FinancialAccount>>(() =>
                        _cache.Value.FindAll(x => x._parentId == Id &&
                                                  x.Project.Equals(Project) &&
                                                  x.IsOperationAccount
                      ));
    }

    #endregion Constructors and parsers

    #region Properties

    public FinancialAccountType FinancialAccountType {
      get {
        return (FinancialAccountType) base.GetEmpiriaType();
      }
    }


    [DataField("ACCT_STD_ACCT_ID")]
    public StandardAccount StandardAccount {
      get; private set;
    }


    [DataField("ACCT_ORG_ID")]
    public Party Organization {
      get; private set;
    }


    [DataField("ACCT_ORG_UNIT_ID")]
    public OrganizationalUnit OrganizationalUnit {
      get; private set;
    }


    [DataField("ACCT_PROJECT_ID")]
    public FinancialProject Project {
      get; private set;
    }


    [DataField("ACCT_LEDGER_ID")]
    internal int LedgerId {
      get; private set;
    } = -1;


    [DataField("ACCT_CURRENCY_ID")]
    public Currency Currency {
      get; private set;
    }

    [DataField("ACCT_NUMBER")]
    public string AccountNo {
      get; private set;
    }


    public string Code {
      get {
        if (AccountNo.Length == 0) {
          return StandardAccount.StdAcctNo;
        }
        return AccountNo;
      }
    }


    [DataField("ACCT_DESCRIPTION")]
    public string Description {
      get; set;
    }


    public string Name {
      get {

        if (IsOperationAccount && OperationName.Length != 0) {

          return OperationName;

        } else if (IsOperationAccount) {

          return OperationType.Name;
        }

        string name = string.Empty;

        if (Description.Length == 0) {
          name = StandardAccount.Description;

        } else {
          name = Description;
        }

        return name;
      }
    }


    string INamedEntity.Name {
      get {
        if (!IsOperationAccount) {
          return $"({Code}) {Name}";
        }

        if (OperationName.Length != 0) {
          return $"({Code}) {OperationName}";
        } else {
          return $"({Code}) {OperationType.Name}";
        }
      }
    }


    public string OperationName {
      get {
        return ExtData.Get("operationName", string.Empty);
      }
      private set {
        ExtData.SetIfValue("operationName", value);
      }
    }


    [DataField("ACCT_IDENTIFIERS")]
    private string _identifiers = string.Empty;

    public FixedList<string> Identifiers {
      get {
        return EmpiriaString.Tagging(_identifiers);
      }
    }


    [DataField("ACCT_TAGS")]
    private string _tags = string.Empty;

    public FixedList<string> Tags {
      get {
        return EmpiriaString.Tagging(_tags);
      }
    }


    [DataField("ACCT_SUBLEDGER_ACCT_NO")]
    public string SubledgerAccountNo {
      get; private set;
    }


    [DataField("ACCT_ATTRIBUTES")]
    private JsonObject _attributes = new JsonObject();

    public AccountAttributes Attributes {
      get {
        return new CreditAttributes(_attributes);
      }
    }


    [DataField("ACCT_FINANCIAL_DATA")]
    private JsonObject _financialData = new JsonObject();

    public FinancialData FinancialData {
      get {
        return new CreditFinancialData(_financialData);
      }
    }


    [DataField("ACCT_CONFIG_DATA")]
    internal protected JsonObject ConfigData {
      get; private set;
    }


    [DataField("ACCT_EXT_DATA")]
    protected JsonObject ExtData {
      get; private set;
    }


    public virtual string Keywords {
      get {
        return EmpiriaString.BuildKeywords(Code, Name, OperationName, _identifiers, _tags,
                                           SubledgerAccountNo, Project.Keywords,
                                           StandardAccount.Keywords, OrganizationalUnit.Keywords);
      }
    }


    [DataField("ACCT_PARENT_ID")]
    private int _parentId = -1;

    public FinancialAccount Parent {
      get {
        if (IsEmptyInstance) {
          return this;
        }
        return Parse(_parentId);
      }
      private set {
        if (IsEmptyInstance) {
          return;
        }
        _parentId = value.Id;
      }
    }


    [DataField("ACCT_START_DATE")]
    public DateTime StartDate {
      get; private set;
    }


    [DataField("ACCT_END_DATE")]
    public DateTime EndDate {
      get; private set;
    }


    [DataField("ACCT_POSTED_BY_ID")]
    public Party PostedBy {
      get; private set;
    }


    [DataField("ACCT_POSTING_TIME")]
    public DateTime PostingTime {
      get; private set;
    }


    [DataField("ACCT_STATUS", Default = EntityStatus.Pending)]
    public EntityStatus Status {
      get; private set;
    } = EntityStatus.Pending;


    public bool IsInflowAccount {
      get {
        if (!IsOperationAccount) {
          return false;
        }
        return OperationType.Tags.Contains("INFLOW");
      }
    }


    public bool IsOperationAccount {
      get {
        return FinancialAccountType.Equals(FinancialAccountType.OperationAccount);
      }
    }


    public StandardAccountSegment OperationType {
      get {
        if (!IsOperationAccount) {
          return StandardAccountSegment.Empty;
        }

        var operationCode = StandardAccount.StdAcctNo.Substring(15, 2);

        return StandardAccountSegment.Parse(StandardAccountCategory.ParseWithNamedKey("operationType"),
                                            operationCode);
      }
    }

    #endregion Properties

    #region Methods

    internal void Activate() {
      SetStatus(EntityStatus.Active);
    }


    internal FinancialAccount AddOperation(OperationAccountFields fields) {
      Assertion.Require(fields, nameof(fields));

      fields.EnsureValid();

      Assertion.Require(fields.AccountNo, nameof(fields.AccountNo));

      var stdAccount = StandardAccount.Parse(fields.StandardAccountUID);
      var currency = Currency.Parse(fields.CurrencyUID);

      Assertion.Require(!HasOperation(stdAccount, currency),
                       $"Esta cuenta ya contiene la operación {stdAccount.Name} para la moneda {currency.Name}.");

      var operation = new FinancialAccount(FinancialAccountType.OperationAccount,
                                           stdAccount, OrganizationalUnit, Project);

      operation.AccountNo = fields.AccountNo;
      operation.Currency = currency;
      operation.OperationName = EmpiriaString.Clean(fields.OperationName);
      operation.Parent = this;

      operation.SetStatus(EntityStatus.Pending);

      _operations.Value.Add(operation);

      return operation;
    }


    internal void ChangeProject(FinancialProject newProject) {
      Assertion.Require(newProject, nameof(newProject));

      Project = newProject;

      MarkAsDirty();
    }


    internal void ConvertTo(FinancialAccountType newAccountType, string newAccountNo) {
      Assertion.Require(newAccountType, nameof(newAccountType));
      Assertion.Require(newAccountNo, nameof(newAccountNo));
      Assertion.Require(!newAccountType.Equals(this.FinancialAccountType),
                        "No se puede convertir al mimo tipo de cuenta.");

      Assertion.Require(!this.FinancialAccountType.ControlledByExternalSystem,
                        "No se puede convertir una cuenta que ya está controlada por un sistema externo.");

      Assertion.Require(newAccountType.ControlledByExternalSystem,
                        "No se puede convertir una cuenta a un tipo " +
                        "que no está controlado por un sistema externo.");

      base.ReclassifyAs(newAccountType);

      this.AccountNo = newAccountNo;
    }


    internal void Delete() {
      Status = EntityStatus.Deleted;

      MarkAsDirty();
    }


    static private List<FinancialAccount> GetAllAccounts() {
      var allAccounts = GetFullList<FinancialAccount>("ACCT_STATUS <> 'X'");

      return new List<FinancialAccount>(allAccounts);
    }


    internal FixedList<StandardAccount> GetAvailableOperations() {
      return StandardAccount.GetAllChildren()
                            .FindAll(x => x.IsLastLevel);
    }


    public FixedList<FinancialAccount> GetOperations() {
      return _operations.Value.ToFixedList();
    }


    private bool HasOperation(StandardAccount stdAccount, Currency currency) {
      return GetOperations()
            .Contains(x => x.StandardAccount.Equals(stdAccount) && x.Currency.Equals(currency));
    }


    protected override void OnSave() {
      if (base.IsNew) {
        StartDate = ExecutionServer.DateMinValue;
        EndDate = ExecutionServer.DateMaxValue;

        PostedBy = Party.ParseWithContact(ExecutionServer.CurrentContact);
        PostingTime = DateTime.Now;

        _cache.Value.Add(this);
      }

      if (AccountNo.Length == 0) {
        AccountNo = FinancialAccountDataService.GetNextAccountNo(this);
      }

      FinancialAccountDataService.WriteAccount(this, ExtData.ToString());

      if (Status == EntityStatus.Deleted) {
        _cache.Value.Remove(this);
      }

      foreach (var operation in _operations.Value) {
        if (operation.IsDirty) {
          operation.Save();
        }
      }
      foreach (var deletedOperation in _deletedOperations) {
        deletedOperation.Save();
      }
      _deletedOperations.Clear();

      if (!Project.IsEmptyInstance) {
        Project.Refresh();
      }
    }


    internal FinancialAccount RemoveOperation(string operationAccountUID) {
      Assertion.Require(operationAccountUID, nameof(operationAccountUID));

      FinancialAccount operation = GetOperations().Find(x => x.UID == operationAccountUID);

      Assertion.Require(operation, "La operación que se intentó remover no existe.");

      operation.Delete();

      _deletedOperations.Add(operation);

      _operations.Value.Remove(operation);

      return operation;
    }


    internal protected void SetStatus(EntityStatus newStatus) {
      Status = newStatus;

      MarkAsDirty();
    }


    internal void Suspend() {
      SetStatus(EntityStatus.Suspended);
    }


    internal void Update(FinancialAccountFields fields) {
      Assertion.Require(fields, nameof(fields));

      fields.EnsureValid();

      if (AccountNo.Length == 0) {
        AccountNo = Patcher.PatchClean(fields.AccountNo, AccountNo);
      }

      Description = Patcher.PatchClean(fields.Description, Description);
      StandardAccount = Patcher.Patch(fields.StandardAccountUID, StandardAccount);
      SubledgerAccountNo = Patcher.PatchClean(fields.SubledgerAccountNo, SubledgerAccountNo);
      Currency = Patcher.Patch(fields.CurrencyUID, Currency);
      OrganizationalUnit = Patcher.Patch(fields.OrganizationalUnitUID, OrganizationalUnit);

      _attributes = JsonObject.Parse(fields.Attributes);
      _financialData = JsonObject.Parse(fields.FinancialData);
      _tags = EmpiriaString.Tagging(fields.Tags);


      MarkAsDirty();
    }


    internal void Update(ICreditAccountData accountData) {
      Assertion.Require(accountData, nameof(accountData));

      AccountNo = accountData.CreditNo;
      StandardAccount = StandardAccount.TryParseAccountNo(accountData.StandardAccount) ?? StandardAccount;
      Currency = accountData.Currency;

      SubledgerAccountNo = accountData.SubledgerAccountNo;

      Status = EntityStatus.Active;

      _attributes = new CreditAttributes(accountData).ToJson();
      _financialData = new CreditFinancialData(accountData).ToJson();

      MarkAsDirty();
    }

    #endregion Methods

  } // class FinancialAccount

} // namespace Empiria.Financial
