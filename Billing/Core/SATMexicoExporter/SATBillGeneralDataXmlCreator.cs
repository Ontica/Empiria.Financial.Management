/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing SATMexico Importer                 Component : Domain Layer                            *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Service provider                        *
*  Type     : SATBillGeneralDataXmlCreator               License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Service used to create xml string object.                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Globalization;
using System.Linq;
using System.Xml;
using Empiria.Billing.SATMexicoImporter;

namespace Empiria.Billing.SATMexicoExporter {

  /// <summary>Service used to create xml string object.</summary>
  internal class SATBillGeneralDataXmlCreator {

    private readonly string namespaceURI = "http://www.sat.gob.mx/cfd/4";

    #region Public methods

    internal void CreateConceptosNode(XmlDocument xmlDocument, XmlElement factura,
                                      FixedList<SATBillConceptDto> billConcepts) {

      XmlElement conceptos = xmlDocument.CreateElement("cfdi", "Conceptos", namespaceURI);
      factura.AppendChild(conceptos);

      foreach (var billConcept in billConcepts) {

        CreateConceptoNode(xmlDocument, conceptos, billConcept);
      }

    }


    internal void CreateEmisorNode(XmlDocument xmlDocument, XmlElement factura,
                                    SATBillOrganizationDto billEmisor) {

      XmlElement emisor = xmlDocument.CreateElement("cfdi", "Emisor", namespaceURI);

      emisor.SetAttribute("Rfc", billEmisor.RFC);
      emisor.SetAttribute("Nombre", billEmisor.Nombre);
      emisor.SetAttribute("RegimenFiscal", billEmisor.RegimenFiscal);
      factura.AppendChild(emisor);
    }


    internal void CreateGeneralDataNode(XmlDocument xmlDocument, XmlElement factura,
                                    SATBillGeneralDataDto datosGenerales) {

      factura.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
      factura.SetAttribute("xsi:schemaLocation", "http://www.sat.gob.mx/cfd/4 http://www.sat.gob.mx/sitio_internet/cfd/4/cfdv40.xsd");
      factura.SetAttribute("Version", datosGenerales.CFDIVersion);
      factura.SetAttribute("Serie", datosGenerales.Serie);
      factura.SetAttribute("Folio", datosGenerales.Folio);
      factura.SetAttribute("Fecha", DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss"));
      factura.SetAttribute("Moneda", datosGenerales.Moneda);
      factura.SetAttribute("SubTotal", datosGenerales.SubTotal.ToString("N2").Replace(",", ""));
      factura.SetAttribute("Total", datosGenerales.Total.ToString("N2").Replace(",", ""));
      factura.SetAttribute("Descuento", datosGenerales.Descuento.ToString("N2").Replace(",", ""));
      factura.SetAttribute("TipoCambio", datosGenerales.TipoCambio.ToString().Replace(",", ""));
      factura.SetAttribute("TipoDeComprobante", datosGenerales.TipoDeComprobante);
      factura.SetAttribute("FormaPago", datosGenerales.FormaPago);
      factura.SetAttribute("MetodoPago", datosGenerales.MetodoPago);
      factura.SetAttribute("CondicionesDePago", datosGenerales.CondicionesPago);
      factura.SetAttribute("LugarExpedicion", datosGenerales.LugarExpedicion);
      factura.SetAttribute("Exportacion", datosGenerales.Exportacion);
      factura.SetAttribute("NoCertificado", datosGenerales.NoCertificado);
      factura.SetAttribute("Certificado", datosGenerales.Certificado);
      factura.SetAttribute("Sello", datosGenerales.Sello);

      xmlDocument.AppendChild(factura);
    }


    internal void CreateImpuestosTotalesNode(XmlDocument xmlDocument, XmlElement factura,
                                             SATBillGeneralTaxesDto billImpuestosGenerales) {

      XmlElement cfdiImpuestos = xmlDocument.CreateElement("cfdi", "Impuestos", namespaceURI);
      factura.AppendChild(cfdiImpuestos);

      var metodosAplicacion = billImpuestosGenerales.Impuestos.GroupBy(x => x.MetodoAplicacion);

      foreach (var metodoAplicacion in metodosAplicacion) {

        if (metodoAplicacion.Key == BillTaxMethod.Traslado) {

          CreateImpuestoTrasladoTotalNode(xmlDocument, cfdiImpuestos, billImpuestosGenerales, metodoAplicacion.Key);
        }

        if (metodoAplicacion.Key == BillTaxMethod.Retencion) {

          CreateImpuestoRetencionTotalNode(xmlDocument, cfdiImpuestos, billImpuestosGenerales, metodoAplicacion.Key);
        }
      }
    }

    
    internal void CreateReceptorNode(XmlDocument xmlDocument, XmlElement factura,
                                      SATBillOrganizationDto billReceptor) {

      XmlElement receptor = xmlDocument.CreateElement("cfdi", "Receptor", namespaceURI);

      receptor.SetAttribute("Rfc", billReceptor.RFC);
      receptor.SetAttribute("Nombre", billReceptor.Nombre);
      receptor.SetAttribute("RegimenFiscalReceptor", billReceptor.RegimenFiscal);
      receptor.SetAttribute("DomicilioFiscalReceptor", billReceptor.DomicilioFiscal);
      receptor.SetAttribute("UsoCFDI", billReceptor.UsoCFDI);
      factura.AppendChild(receptor);
    }

    #endregion Public methods


    #region Private methods

    public decimal MilesParser(decimal quantity) {

      string texto = $"{quantity}";
      string noCommas = texto.Replace(",", "");
      decimal output = quantity;

      if (decimal.TryParse(noCommas, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value)) {
        output = value;
      }
      return output;
    }


    private void CreateConceptoNode(XmlDocument xmlDocument, XmlElement conceptos, SATBillConceptDto billConcept) {

      XmlElement concepto = xmlDocument.CreateElement("cfdi", "Concepto", namespaceURI);
      concepto.SetAttribute("ClaveProdServ", billConcept.ClaveProdServ);
      concepto.SetAttribute("Cantidad", billConcept.Cantidad.ToString("N2").Replace(",", ""));
      concepto.SetAttribute("ClaveUnidad", billConcept.ClaveUnidad);
      concepto.SetAttribute("Unidad", billConcept.Unidad);
      concepto.SetAttribute("Descripcion", billConcept.Descripcion);
      concepto.SetAttribute("ValorUnitario", billConcept.ValorUnitario.ToString("N2").Replace(",", ""));
      concepto.SetAttribute("Importe", billConcept.Importe.ToString("N2").Replace(",", ""));
      concepto.SetAttribute("Descuento", billConcept.Descuento.ToString("N2").Replace(",", ""));
      concepto.SetAttribute("NoIdentificacion", billConcept.NoIdentificacion);
      concepto.SetAttribute("ObjetoImp", billConcept.ObjetoImp);
      conceptos.AppendChild(concepto);

      XmlElement impuestos = xmlDocument.CreateElement("cfdi", "Impuestos", namespaceURI);
      concepto.AppendChild(impuestos);

      CreateImpuestosPorConceptosNode(xmlDocument, impuestos, billConcept.Impuestos);
    }

    
    private void CreateImpuestosPorConceptosNode(XmlDocument xmlDocument, XmlElement impuestos,
                                                  FixedList<SATBillTaxDto> billConceptImpuestos) {

      var metodoAplicacion = billConceptImpuestos.GroupBy(x => x.MetodoAplicacion);

      foreach (var metodoImpuesto in metodoAplicacion) {

        if (metodoImpuesto.Key == BillTaxMethod.Traslado) {

          CreateImpuestoTrasladoNode(xmlDocument, impuestos, billConceptImpuestos);
        }

        if (metodoImpuesto.Key == BillTaxMethod.Retencion) {

          CreateImpuestoRetencionNode(xmlDocument, impuestos, billConceptImpuestos);
        }
      }
    }


    private void CreateImpuestoRetencionNode(XmlDocument xmlDocument, XmlElement impuestos,
                                             FixedList<SATBillTaxDto> billConceptImpuestos) {

      XmlElement retenciones = xmlDocument.CreateElement("cfdi", "Retenciones", namespaceURI);
      impuestos.AppendChild(retenciones);

      foreach (var billRetencion in billConceptImpuestos.Where(x => x.MetodoAplicacion == BillTaxMethod.Retencion)) {

        XmlElement retencion = xmlDocument.CreateElement("cfdi", "Retencion", namespaceURI);
        retenciones.SetAttribute("Base", billRetencion.Base.ToString("N2").Replace(",", ""));
        retenciones.SetAttribute("Impuesto", billRetencion.Impuesto);
        retenciones.SetAttribute("TipoFactor", billRetencion.TipoFactor);
        retenciones.SetAttribute("TasaOCuota", billRetencion.TasaOCuota.ToString().Replace(",", ""));
        retenciones.SetAttribute("Importe", billRetencion.Importe.ToString().Replace(",", ""));
        retenciones.AppendChild(retencion);
      }
    }


    private void CreateImpuestoRetencionTotalNode(XmlDocument xmlDocument, XmlElement cfdiImpuestos,
                      SATBillGeneralTaxesDto billImpuestosGenerales, BillTaxMethod metodoAplicacion) {

      cfdiImpuestos.SetAttribute("TotalImpuestosRetenidos",
                                  billImpuestosGenerales.TotalImpuestosRetenidos.ToString("N2")
                                                                                .Replace(",", ""));

      XmlElement cfdiRetenciones = xmlDocument.CreateElement("cfdi", "Retenciones", namespaceURI);
      cfdiImpuestos.AppendChild(cfdiRetenciones);

      var retencionesTotales = billImpuestosGenerales.Impuestos
                                                     .FindAll(x => x.MetodoAplicacion == metodoAplicacion);

      foreach (var retencion in retencionesTotales) {

        XmlElement cfdiRetencion = xmlDocument.CreateElement("cfdi", "Retencion", namespaceURI);
        cfdiRetencion.SetAttribute("Impuesto", retencion.Impuesto);
        cfdiRetencion.SetAttribute("Importe", retencion.Importe.ToString("N2").Replace(",", ""));
        cfdiRetenciones.AppendChild(cfdiRetencion);
      }
    }


    private void CreateImpuestoTrasladoNode(XmlDocument xmlDocument, XmlElement impuestos,
                                            FixedList<SATBillTaxDto> billConceptImpuestos) {

      XmlElement traslados = xmlDocument.CreateElement("cfdi", "Traslados", namespaceURI);
      impuestos.AppendChild(traslados);

      foreach (var billTraslado in billConceptImpuestos.Where(x => x.MetodoAplicacion == BillTaxMethod.Traslado)) {

        XmlElement traslado = xmlDocument.CreateElement("cfdi", "Traslado", namespaceURI);
        traslado.SetAttribute("Base", billTraslado.Base.ToString("N2").Replace(",", ""));
        traslado.SetAttribute("Impuesto", billTraslado.Impuesto);
        traslado.SetAttribute("TipoFactor", billTraslado.TipoFactor);
        traslado.SetAttribute("TasaOCuota", billTraslado.TasaOCuota.ToString().Replace(",", ""));
        traslado.SetAttribute("Importe", billTraslado.Importe.ToString().Replace(",", ""));
        traslados.AppendChild(traslado);
      }
    }


    private void CreateImpuestoTrasladoTotalNode(XmlDocument xmlDocument, XmlElement cfdiImpuestos,
                      SATBillGeneralTaxesDto billImpuestosGenerales, BillTaxMethod metodoAplicacion) {

      cfdiImpuestos.SetAttribute("TotalImpuestosTrasladados",
                                     billImpuestosGenerales.TotalImpuestosTrasladados.ToString("N2")
                                                                                     .Replace(",", ""));

      XmlElement cfdiTraslados = xmlDocument.CreateElement("cfdi", "Traslados", namespaceURI);
      cfdiImpuestos.AppendChild(cfdiTraslados);

      var trasladosTotales = billImpuestosGenerales.Impuestos
                                                     .FindAll(x => x.MetodoAplicacion == metodoAplicacion);

      foreach (var traslado in trasladosTotales) {

        XmlElement cfdiTraslado = xmlDocument.CreateElement("cfdi", "Traslado", namespaceURI);
        cfdiTraslado.SetAttribute("Base", traslado.Base.ToString().Replace(",", ""));
        cfdiTraslado.SetAttribute("Impuesto", traslado.Impuesto);
        cfdiTraslado.SetAttribute("TipoFactor", traslado.TipoFactor);
        cfdiTraslado.SetAttribute("TasaOCuota", traslado.TasaOCuota.ToString().Replace(",", ""));
        cfdiTraslado.SetAttribute("Importe", traslado.Importe.ToString("N2").Replace(",", ""));
        cfdiTraslados.AppendChild(cfdiTraslado);
      }
    }

    #endregion Private methods

  } // class SATBillGeneralDataXmlCreator

} // namespace Empiria.Billing.SATMexicoExporter
