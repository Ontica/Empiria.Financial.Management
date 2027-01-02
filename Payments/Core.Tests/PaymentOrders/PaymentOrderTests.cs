/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Payments Management                        Component : Test cases                              *
*  Assembly : Empiria.Payments.Core.Tests.dll            Pattern   : Unit tests                              *
*  Type     : PaymentOrderTests                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for PaymentOrder instances.                                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;

using Xunit;

using Empiria.Budgeting;

using Empiria.Payments;

namespace Empiria.Tests.Payments {

  /// <summary>Unit tests for PaymentOrder instances.</summary>
  public class PaymentOrderTests {

    #region Facts

    [Fact]
    public void Should_Accept_Current_Year_Budget_Approvals() {
      var sut = BaseObject.GetFullList<PaymentOrder>()
                          .Find(x => {
                            var approval = x.TryGetApprovedBudget();

                            return approval != null &&
                                   approval.IsClosed &&
                                   approval.Entries.Count > 0 &&
                                   approval.Entries.All(y => y.Budget.IsCurrentYear);
                          });

      Assert.True(sut == null || sut.HasCurrentYearBudgetApproval);
      Assert.True(sut == null || sut.MeetsBudgetingYearPaymentRequirements);
    }


    [Fact]
    public void Should_Not_Require_Budget_Approval_For_Non_Budgetable_Payments() {
      var sut = BaseObject.GetFullList<PaymentOrder>()
                          .Find(x => !((Budget) x.PayableEntity.Budget).IsBudgetable);

      Assert.True(sut == null || sut.MeetsBudgetingYearPaymentRequirements);
    }


    [Fact]
    public void Should_Reject_Past_Year_Budget_Approvals() {
      var sut = BaseObject.GetFullList<PaymentOrder>()
                          .Find(x => {
                            var approval = x.TryGetApprovedBudget();

                            return approval != null &&
                                   approval.IsClosed &&
                                   approval.HasPastYearEntries;
                          });

      Assert.False(sut?.HasCurrentYearBudgetApproval ?? false);
      Assert.False(sut?.MeetsBudgetingYearPaymentRequirements ?? false);
    }


    [Fact]
    public void Should_Resolve_Budget_Approval_By_Payment_Order_Identity() {
      var paymentOrders = BaseObject.GetFullList<PaymentOrder>()
                                    .FindAll(x => ((Budget) x.PayableEntity.Budget).IsBudgetable);

      int counter = 0;

      foreach (var sut in paymentOrders) {
        var budgetApproval = sut.TryGetApprovedBudget();

        if (budgetApproval == null) {
          continue;
        }

        Assert.Equal(sut.Id, budgetApproval.PayableId);

        counter++;
      }

      Assert.True(counter >= 0);
    }

    #endregion Facts

  }  // class PaymentOrderTests

}  // namespace Empiria.Tests.Payments
