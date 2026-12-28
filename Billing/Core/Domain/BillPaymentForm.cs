/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing                                    Component : Domain Layer                            *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Power type                              *
*  Type     : BillPaymentForm                            License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a bill payment form type.                                                           *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

namespace Empiria.Billing {

  /// <summary>Represents a bill payment form type.</summary>
  public class BillPaymentForm : CommonStorage {

    #region Constructor and parsers

    public BillPaymentForm() {
      //no-op
    }

    static public BillPaymentForm Parse(int id) => ParseId<BillPaymentForm>(id);

    static public BillPaymentForm Parse(string uid) => ParseKey<BillPaymentForm>(uid);

    static public BillPaymentForm Empty => ParseEmpty<BillPaymentForm>();

    static public FixedList<BillPaymentForm> GetList() {

      return CommonStorage.GetList<BillPaymentForm>().ToFixedList();
    }

    #endregion Constructor and parsers


    #region Properties

    public new string Code {
      get {
        return base.Code;
      }
    }

    #endregion Properties

  } // class BillPaymentForm : CommonStorage

} // namespace Empiria.Billing.Domain
