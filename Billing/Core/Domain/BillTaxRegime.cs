/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing                                    Component : Domain Layer                            *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Power type                              *
*  Type     : BillTaxRegime                              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a bill tax regime type.                                                             *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

namespace Empiria.Billing {

  /// <summary>Represents a bill tax regime type.</summary>
  public class BillTaxRegime : CommonStorage {

    #region Constructor and parsers


    public BillTaxRegime() {
      //no-op
    }

    static public BillTaxRegime Parse(int id) => ParseId<BillTaxRegime>(id);

    static public BillTaxRegime Parse(string uid) => ParseKey<BillTaxRegime>(uid);

    static public BillTaxRegime Empty => ParseEmpty<BillTaxRegime>();

    static public FixedList<BillTaxRegime> GetList() {

      return CommonStorage.GetList<BillTaxRegime>().ToFixedList();
    }

    #endregion Constructor and parsers


    #region Properties

    public new string Code {
      get {
        return base.Code;
      }
    }

    #endregion Properties

  } // class BillTaxRegime

} // namespace Empiria.Billing
