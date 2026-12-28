/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing                                    Component : Domain Layer                            *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Power type                              *
*  Type     : BillCFDIUsage                              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a bill CFDI usage type.                                                             *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

namespace Empiria.Billing {

  /// <summary>Represents a bill CFDI usage type.</summary>
  public class BillCFDIUsage : CommonStorage {

    #region Constructor and parsers

    public BillCFDIUsage() {
      //no-op
    }

    static public BillCFDIUsage Parse(int id) => ParseId<BillCFDIUsage>(id);

    static public BillCFDIUsage Parse(string uid) => ParseKey<BillCFDIUsage>(uid);

    static public BillCFDIUsage Empty => ParseEmpty<BillCFDIUsage>();

    static public FixedList<BillCFDIUsage> GetList() {

      return CommonStorage.GetList<BillCFDIUsage>().ToFixedList();
    }

    #endregion Constructor and parsers


    #region Properties

    public new string Code {
      get {
        return base.Code;
      }
    }

    #endregion Properties

  } // class BillCFDIUsage

} // namespace Empiria.Billing
