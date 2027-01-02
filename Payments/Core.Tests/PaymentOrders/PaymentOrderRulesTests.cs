/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Payments Management                        Component : Test cases                              *
*  Assembly : Empiria.Payments.Core.Tests.dll            Pattern   : Unit tests                              *
*  Type     : PaymentOrderRulesTests                     License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for PaymentOrderRules.                                                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;

using Xunit;

using Empiria.Budgeting;

using Empiria.Payments;

namespace Empiria.Tests.Payments {

  /// <summary>Unit tests for PaymentOrderRules.</summary>
  public class PaymentOrderRulesTests {

    #region Facts

    [Fact]
    public void Should_Allow_Generating_Payment_Instruction_For_Current_Year() {
      var paymentOrder = BaseObject.GetFullList<PaymentOrder>()
                                   .Find(x => {
                                     if (x.Status != PaymentOrderStatus.Pending ||
                                         x.HasActivePaymentInstruction ||
                                         !((Budget) x.PayableEntity.Budget).IsBudgetable) {
                                       return false;
                                     }

                                     var approval = x.TryGetApprovedBudget();

                                     return approval != null &&
                                            approval.IsClosed &&
                                            approval.Entries.Count > 0 &&
                                            approval.Entries.All(y => y.Budget.IsCurrentYear);
                                   });

      var sut = paymentOrder?.Rules;

      Assert.True(sut == null || sut.CanGeneratePaymentInstruction());
    }


    [Fact]
    public void Should_Reject_Generating_Payment_Instruction_For_Past_Year() {
      var paymentOrder = BaseObject.GetFullList<PaymentOrder>()
                                   .Find(x => {
                                     if (x.Status != PaymentOrderStatus.Pending ||
                                         x.HasActivePaymentInstruction ||
                                         !((Budget) x.PayableEntity.Budget).IsBudgetable) {
                                       return false;
                                     }

                                     var approval = x.TryGetApprovedBudget();

                                     return approval != null &&
                                             approval.IsClosed &&
                                             approval.HasPastYearEntries;
                                   });

      var sut = paymentOrder?.Rules;

      Assert.False(sut?.CanGeneratePaymentInstruction() ?? false);
    }

    #endregion Facts

  }  // class PaymentOrderRulesTests

}  // namespace Empiria.Tests.Payments
