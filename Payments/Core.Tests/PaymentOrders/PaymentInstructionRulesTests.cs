/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Payments Management                        Component : Test cases                              *
*  Assembly : Empiria.Payments.Core.Tests.dll            Pattern   : Unit tests                              *
*  Type     : PaymentInstructionRulesTests               License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for PaymentInstructionRules.                                                        *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;

using Xunit;

using Empiria.Budgeting;

using Empiria.Payments;

namespace Empiria.Tests.Payments {

  /// <summary>Unit tests for PaymentInstructionRules.</summary>
  public class PaymentInstructionRulesTests {

    #region Facts

    [Fact]
    public void Should_Allow_Confirmation_Of_Previously_Sent_Past_Year_Payments() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
          .Find(x => {
            if (!x.WasSent ||
                x.Status != PaymentInstructionStatus.PaymentConfirmation ||
                !x.TimeControl.PaymentRequestTimeElapsed) {
              return false;
            }

            var approval = x.PaymentOrder.TryGetApprovedBudget();

            return approval != null &&
                   approval.IsClosed &&
                   approval.HasPastYearEntries;
          });

      var sut = instruction?.Rules;

      Assert.True(sut == null || sut.IsReadyToBeMarkedAsPayed);
    }


    [Fact]
    public void Should_Allow_Non_Electronic_Payments_With_Current_Year_DueTime() {

      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => x.Status == PaymentInstructionStatus.Programmed &&
                                            !x.WasSent &&
                                            !x.PaymentOrder.PaymentMethod.IsElectronic &&
                                            x.PaymentOrder.HasDueTime &&
                                            x.PaymentOrder.DueTime.Year == Budget.CurrentBudgetingYear &&
                                            x.PaymentOrder.MeetsBudgetingYearPaymentRequirements);

      var sut = instruction?.Rules;

      Assert.True(sut == null || sut.CanRequestPayment());
    }


    [Fact]
    public void Should_Allow_Requesting_Payment_With_Current_Year_Budget_Approval() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => {
                                    if (x.Status != PaymentInstructionStatus.Programmed ||
                                        x.WasSent ||
                                        !x.PaymentOrder.PaymentMethod.IsElectronic ||
                                        !((Budget) x.PaymentOrder.PayableEntity.Budget).IsBudgetable) {
                                      return false;
                                    }

                                    var approval = x.PaymentOrder.TryGetApprovedBudget();

                                    return approval != null &&
                                           approval.IsClosed &&
                                           approval.Entries.Count > 0 &&
                                           approval.Entries.All(y => y.Budget.IsCurrentYear);
                                  });

      var sut = instruction?.Rules;

      Assert.True(sut == null || sut.CanRequestPayment());
    }


    [Fact]
    public void Should_Allow_Sending_Payment_With_Current_Year_Budget_Approval() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => {
                                    if (x.Status != PaymentInstructionStatus.WaitingRequest ||
                                        x.WasSent ||
                                        !x.TimeControl.WaitingRequestTimeElapsed ||
                                        !((Budget) x.PaymentOrder.PayableEntity.Budget).IsBudgetable) {
                                      return false;
                                    }

                                    var approval = x.PaymentOrder.TryGetApprovedBudget();

                                    return approval != null &&
                                           approval.IsClosed &&
                                           approval.Entries.Count > 0 &&
                                           approval.Entries.All(y => y.Budget.IsCurrentYear);
                                  });

      var sut = instruction?.Rules;

      Assert.True(sut == null || sut.IsReadyToBeRequested);
    }


    [Fact]
    public void Should_Reject_Non_Electronic_Payments_With_Past_Year_DueTime() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => x.Status == PaymentInstructionStatus.Programmed &&
                                            !x.WasSent &&
                                            !x.PaymentOrder.PaymentMethod.IsElectronic &&
                                            x.PaymentOrder.HasDueTime &&
                                            x.PaymentOrder.DueTime.Year < Budget.CurrentBudgetingYear &&
                                            x.PaymentOrder.MeetsBudgetingYearPaymentRequirements);

      var sut = instruction?.Rules;

      Assert.False(sut?.CanRequestPayment() ?? false);
    }


    [Fact]
    public void Should_Reject_Non_Electronic_Payments_With_Future_Year_DueTime() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => x.Status == PaymentInstructionStatus.Programmed &&
                                            !x.WasSent &&
                                            !x.PaymentOrder.PaymentMethod.IsElectronic &&
                                            x.PaymentOrder.HasDueTime &&
                                            x.PaymentOrder.DueTime.Year > Budget.CurrentBudgetingYear &&
                                            x.PaymentOrder.MeetsBudgetingYearPaymentRequirements);

      var sut = instruction?.Rules;

      Assert.False(sut?.CanRequestPayment() ?? false);
    }


    [Fact]
    public void Should_Reject_Requesting_Payment_With_Past_Year_Budget_Approval() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => {
                                    if (x.Status != PaymentInstructionStatus.Programmed ||
                                        x.WasSent ||
                                        !x.PaymentOrder.PaymentMethod.IsElectronic ||
                                        !((Budget) x.PaymentOrder.PayableEntity.Budget).IsBudgetable) {
                                      return false;
                                    }

                                    var approval = x.PaymentOrder.TryGetApprovedBudget();

                                    return approval != null &&
                                           approval.IsClosed &&
                                           approval.HasPastYearEntries;
                                  });

      var sut = instruction?.Rules;

      Assert.False(sut?.CanRequestPayment() ?? false);
    }


    [Fact]
    public void Should_Reject_Sending_Payment_With_Past_Year_Budget_Approval() {
      var instruction = BaseObject.GetFullList<PaymentInstruction>()
                                  .Find(x => {
                                    if (x.Status != PaymentInstructionStatus.WaitingRequest ||
                                        x.WasSent ||
                                        !x.TimeControl.WaitingRequestTimeElapsed ||
                                        !((Budget) x.PaymentOrder.PayableEntity.Budget).IsBudgetable) {
                                      return false;
                                    }

                                    var approval = x.PaymentOrder.TryGetApprovedBudget();

                                    return approval != null &&
                                           approval.IsClosed &&
                                           approval.HasPastYearEntries;
                                  });

      var sut = instruction?.Rules;

      Assert.False(sut?.IsReadyToBeRequested ?? false);
    }

    #endregion Facts

  }  // class PaymentInstructionRulesTests

}  // namespace Empiria.Tests.Payments
