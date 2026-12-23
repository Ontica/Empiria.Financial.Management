/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing                                      Component : Web Api                               *
*  Assembly : Empiria.Payments.WebApi.dll                  Pattern   : Web api Controller                    *
*  Type     : BillTypeController                           License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Web API used to retrive and update bill types.                                                 *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Collections.Generic;
using System.Web.Http;
using Empiria.Financial;
using Empiria.Payments;
using Empiria.WebApi;

namespace Empiria.Billing.WebApi {
  
  /// <summary></summary>
  public class SATMexicoBillController: WebApiController {

    [HttpGet]
    [Route("v2/billing-management/sat/regimenes-fiscales")]
    public CollectionModel GetRegimenesFiscales() {

      FixedList<BillTaxRegime> regimenesFiscales = BillTaxRegime.GetList();
      
      return new CollectionModel(Request, regimenesFiscales.MapToNamedEntityList(false));
    }


    [HttpGet]
    [Route("v2/billing-management/sat/usos-cfdi")]
    public CollectionModel GetUsosCfdi() {

      FixedList<BillCFDIUsage> usosCFDI = BillCFDIUsage.GetList();

      return new CollectionModel(Request, usosCFDI.MapToNamedEntityList());
    }


    [HttpGet]
    [Route("v2/billing-management/sat/metodos-pago")]
    public CollectionModel GetMetodosPagoList() {

      FixedList<PaymentMethod> metodosPago = PaymentMethod.GetList();

      return new CollectionModel(Request, metodosPago.MapToNamedEntityList(false));
    }


    [HttpGet]
    [Route("v2/billing-management/sat/formas-pago")]
    public CollectionModel GetFormasPago() {

      FixedList<BillPaymentForm> formasPago = BillPaymentForm.GetList();

      return new CollectionModel(Request, formasPago.MapToNamedEntityList(false));
    }

  } // class SATMexicoBillController

}
