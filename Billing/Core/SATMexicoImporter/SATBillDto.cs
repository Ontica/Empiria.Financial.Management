/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing SATMexico Importer                 Component : Interface adapters                      *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Output DTO                              *
*  Type     : SATBillDto                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Output DTO used to return a SAT Mexico bill object.                                            *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

namespace Empiria.Billing.SATMexicoImporter {


  public interface ISATBillDto {

  }


  /// <summary>Output DTO used to return a SAT Mexico bill object.</summary>
  public class SATBillDto : ISATBillDto {

    public SATBillGeneralDataDto DatosGenerales {
      get; set;
    } = new SATBillGeneralDataDto();


    public SATBillOrganizationDto Emisor {
      get; set;
    } = new SATBillOrganizationDto();


    public SATBillOrganizationDto Receptor {
      get; set;
    } = new SATBillOrganizationDto();


    public FixedList<SATBillConceptDto> Conceptos {
      get; set;
    } = new FixedList<SATBillConceptDto>();


    public SATBillGeneralTaxesDto GeneralTaxes {
      get; set;
    } = new SATBillGeneralTaxesDto();


    public SATBillComplementDto SATComplemento {
      get; set;
    } = new SATBillComplementDto();


    public FixedList<BillComplementFiscalLegend> LeyendasFiscales {
      get; set;
    } = new FixedList<BillComplementFiscalLegend>();


    public FixedList<BillComplementLocalTax> ImpuestosLocales {
      get; set;
    } = new FixedList<BillComplementLocalTax>();


    public SATBillAddenda Addenda {
      get; set;
    }


  } // class SATBillDto


  public class SATBillConceptDto {

    public string ClaveProdServ {
      get; set;
    }


    public string ClaveUnidad {
      get; set;
    }


    public decimal Cantidad {
      get; set;
    }


    public string Unidad {
      get; set;
    }


    public string NoIdentificacion {
      get; set;
    }


    public string Descripcion {
      get; set;
    }


    public decimal ValorUnitario {
      get; set;
    }


    public decimal Importe {
      get; set;
    }


    public decimal Descuento {
      get; set;
    }


    public string ObjetoImp {
      get; set;
    }


    public FixedList<SATBillTaxDto> Impuestos {
      get; set;
    } = new FixedList<SATBillTaxDto>();


    public bool IsBonusConcept {
      get; set;
    }


    public bool IsConceptSumToTotal {
      get; set;
    }


    public bool IsSubtotalGralConcept {
      get; set;
    }

  }  // class SATBillConceptDto


  public class SATBillGeneralDataDto {

    public string CFDIVersion {
      get; set;
    } = "4.0";


    public string Folio {
      get; set;
    }


    public DateTime Fecha {
      get; set;
    }


    public string Sello {
      get; set;
    }


    public string Serie {
      get; set;
    }


    public string NoCertificado {
      get; set;
    }


    public string Certificado {
      get; set;
    }


    public string FormaPago {
      get; set;
    }


    public string MetodoPago {
      get; set;
    }


    public string CondicionesPago {
      get; set;
    }


    public string Moneda {
      get; set;
    }


    public decimal TipoCambio {
      get; set;
    }


    public string TipoDeComprobante {
      get; set;
    }


    public string Exportacion {
      get; set;
    }


    public string LugarExpedicion {
      get; set;
    }


    public decimal SubTotal {
      get; set;
    }


    public decimal Descuento {
      get; set;
    }


    public decimal Total {
      get; set;
    }


    public FixedList<SATBillCFDIRelatedDataDto> CfdiRelacionados {
      get; set;
    } = new FixedList<SATBillCFDIRelatedDataDto>();

  }  // class SATBillGeneralDataDto


  public class SATBillOrganizationDto {

    public string RegimenFiscal {
      get; set;
    }


    public string RFC {
      get; set;
    }


    public string Nombre {
      get; set;
    }


    public string DomicilioFiscal {
      get; set;
    } = string.Empty;


    public string UsoCFDI {
      get; set;
    } = string.Empty;

  }  // class SATBillOrganizationDto


  public class SATBillGeneralTaxesDto {

    public decimal TrasladoIVA {
      get; set;
    }


    public decimal TrasladoIEPS {
      get; set;
    }


    public decimal RetencionISR {
      get; set;
    }


    public decimal RetencionIVA {
      get; set;
    }


    public decimal RetencionIEPS {
      get; set;
    }


    public decimal TotalImpuestosTrasladados {
      get; set;
    }


    public decimal TotalImpuestosRetenidos {
      get; set;
    }


    public FixedList<SATBillTaxDto> Impuestos {
      get; set;
    } = new FixedList<SATBillTaxDto>();

  }


  public class SATBillCFDIRelatedDataDto {

    public string TipoRelacion {
      get; internal set;
    } = string.Empty;


    public string UUID {
      get; internal set;
    } = string.Empty;

  } // class SATBillRelatedDataDto


  public class SATBillTaxDto {

    public BillTaxMethod MetodoAplicacion {
      get; set;
    }


    public decimal Base {
      get; set;
    }


    public string Impuesto {
      get; set;
    }


    public string TipoFactor {
      get; set;
    }


    public decimal TasaOCuota {
      get; set;
    }


    public decimal Importe {
      get; set;
    }


    public bool IsBonusTax {
      get; set;
    }


    public bool IsSubtotalGeneralTax {
      get; set;
    }

  }  // class SATBillTaxDto


  public class BillComplementLocalTax {

    public BillTaxMethod MetodoAplicacion {
      get; internal set;
    }


    public string ImpLocalDescripcion {
      get; internal set;
    }


    public string Impuesto {
      get; internal set;
    }


    public string TipoFactor {
      get; internal set;
    }


    public decimal TasaDe {
      get; internal set;
    }


    public decimal CuotaDe {
      get; internal set;
    }


    public decimal Importe {
      get; internal set;
    }

  } // class BillComplementLocalTax


  /// <summary>BillComplementFiscalLegend</summary>
  public class BillComplementFiscalLegend {

    public string DisposicionFiscal {
      get; internal set;
    }


    public string Norma {
      get; internal set;
    }


    public string TextoLeyenda {
      get; internal set;
    }

  } // BillComplementFiscalLegend


  public class SATBillComplementDto {


    public string Xmlns_Tfd {
      get; internal set;
    }


    public string Xmlns_Xsi {
      get; internal set;
    }


    public string Xsi_SchemaLocation {
      get; internal set;
    }


    public string Tfd_Version {
      get; internal set;
    }


    public string UUID {
      get; internal set;
    }


    public DateTime FechaTimbrado {
      get; internal set;
    }


    public string RfcProvCertif {
      get; internal set;
    }


    public string SelloCFD {
      get; internal set;
    }


    public string NoCertificadoSAT {
      get; internal set;
    }


    public string SelloSAT {
      get; internal set;
    }

  }  // class SATBillComplementDto


  public class SATBillAddenda {

    public string NoEstacion {
      get; internal set;
    } = string.Empty;


    public string ClavePemex {
      get; internal set;
    } = string.Empty;


    public string Serie {
      get; internal set;
    } = string.Empty;


    public string Folio {
      get; internal set;
    } = string.Empty;


    public DateTime FechaEmision {
      get; internal set;
    }


    public SATBillConceptDto Concepto {
      get; internal set;
    }


    public FixedList<SATBillAddendaConcept> AddendaConcepts {
      get; internal set;
    } = new FixedList<SATBillAddendaConcept>();


    public FixedList<SATBillConceptDto> Conceptos {
      get; internal set;
    } = new FixedList<SATBillConceptDto>();

  } // class SATBillAddenda


  public class SATBillAddendaConcept {

    public decimal TasaIEPS {
      get; internal set;
    }


    public decimal IEPS {
      get; internal set;
    }


    public decimal TasaIVA {
      get; internal set;
    }


    public decimal IVA {
      get; internal set;
    }


    public string NoIdentificacion {
      get; internal set;
    } = string.Empty;


    public decimal TasaAIEPS {
      get; internal set;
    }


    public decimal AIEPS {
      get; internal set;
    }

  }

} // namespace Empiria.Billing.SATMexicoImporter
