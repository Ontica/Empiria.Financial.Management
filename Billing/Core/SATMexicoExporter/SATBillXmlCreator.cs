/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Billing SATMexico Importer                 Component : Domain Layer                            *
*  Assembly : Empiria.Billing.Core.dll                   Pattern   : Service provider                        *
*  Type     : SATBillXmlCreator                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Service used to create a bill as xml string and return a SATBillDto object.                    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using DocumentFormat.OpenXml.Drawing;
using Empiria.Billing.SATMexicoExporter;
using Empiria.Financial;

namespace Empiria.Billing.SATMexicoImporter {

  /// <summary>Service used to create a bill as xml string and return a SATBillDto object.</summary>
  public class SATBillXmlCreator {

    private readonly string namespaceURI = "http://www.sat.gob.mx/cfd/4";

    private readonly XmlDocument xmlDocument;

    private XmlElement factura;

    private readonly SATBillGeneralDataXmlCreator generalDataCreator;

    public SATBillXmlCreator() {

      xmlDocument = new XmlDocument();
      
      generalDataCreator = new SATBillGeneralDataXmlCreator();
    }

    #region Services

    static public string ConvertXmlDocumentToBase64(XmlDocument xmlDocument) {

      return Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.OuterXml));
    }


    public XmlDocument CreateXmlDocument(SATBillDto bill) {
      
      XmlDeclaration declaracion = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
      xmlDocument.AppendChild(declaracion);

      factura = xmlDocument.CreateElement("cfdi", "Comprobante", namespaceURI);
      generalDataCreator.CreateGeneralDataNode(xmlDocument, factura, bill.DatosGenerales);
      
      generalDataCreator.CreateEmisorNode(xmlDocument, factura, bill.Emisor);

      generalDataCreator.CreateReceptorNode(xmlDocument, factura, bill.Receptor);

      generalDataCreator.CreateConceptosNode(xmlDocument, factura, bill.Conceptos);

      generalDataCreator.CreateImpuestosTotalesNode(xmlDocument, factura, bill.GeneralTaxes);
      
      //XmlElement cfdiComplemento = xmlDocument.CreateElement("cfdi", "Complemento", namespaceURI);
      //factura.AppendChild(cfdiComplemento);

      return xmlDocument;
    }

    
    static public XmlDocument GetXmlDocumentFromBase64(string xmlBase64) {

      byte[] bytes = Convert.FromBase64String(xmlBase64);

      string xml = Encoding.UTF8.GetString(bytes);

      XmlDocument xmlDocument = new XmlDocument();
      xmlDocument.LoadXml(xml);
      //xmlDocument.Save($@"E:\Xml_Test\cfdi_decoded_test.xml");
      return xmlDocument;
    }

    #endregion Services

    #region Helpers

    #endregion Helpers

  } // class SATBillXmlCreator

} // namespace Empiria.Billing.SATMexicoImporter
