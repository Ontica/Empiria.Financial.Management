/* Empiria Financial *****************************************************************************************
*                                                                                                            *
*  Module   : Contracts Management                       Component : Test cases                              *
*  Assembly : Empiria.Billing.Core.Tests.dll             Pattern   : Unit tests                              *
*  Type     : SATBillXmlCreatorTests                      License   : Please read LICENSE.txt file           *
*                                                                                                            *
*  Summary  : Unit tests for SATBillXmlCreatorTests service.                                                 *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Xml;
using System.Xml.Linq;
using Empiria.Billing.SATMexicoExporter;
using Empiria.Billing.SATMexicoImporter;
using Xunit;

namespace Empiria.Tests.Billing {

  /// <summary>Unit tests for SATBillXmlCreatorTests service.</summary>
  public class SATBillXmlCreatorTests {


    #region Fact

    [Fact]
    public void Create_Xml_Test() {

      var creator = new SATBillXmlCreator();

      SATBillDto bill = new SATBillDto();

      XmlDocument sut = creator.CreateXmlDocument(bill);

      sut.Save(@"E:\Xml_Test\cfdi_test.xml");

      Assert.True(true);
    }

    #endregion Fact


  }  // class SATBillXmlCreatorTests

}  // namespace Empiria.Tests.Billing



public class Program {

  static public void Main() {
    XmlDocument documento = GeneradorXml.CrearXml();

    documento.Save(@"E:\Xml_Test\cfdi_test.xml");

    Console.WriteLine(documento.OuterXml);
  }
}


public class GeneradorXml {

  public static XmlDocument CrearXml() {
    XmlDocument documento = new XmlDocument();

    // Declaración XML
    XmlDeclaration declaracion =
        documento.CreateXmlDeclaration("1.0", "UTF-8", null);

    documento.AppendChild(declaracion);

    // Nodo raíz con atributos
    XmlElement factura = documento.CreateElement("cfdi", "Comprobante", "http://www.sat.gob.mx/cfd/4");
    factura.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
    factura.SetAttribute("numero", "F-0001");
    factura.SetAttribute("fecha", "2026-12-10");
    factura.SetAttribute("moneda", "MXN");

    documento.AppendChild(factura);

    // Nodo cliente con atributos
    XmlElement cliente = documento.CreateElement("cliente");
    cliente.SetAttribute("id", "C001");
    cliente.SetAttribute("tipo", "persona");

    factura.AppendChild(cliente);

    // Nodo nombre
    XmlElement nombre = documento.CreateElement("nombre");
    nombre.InnerText = "Juan Pérez";
    cliente.AppendChild(nombre);

    // Nodo producto
    XmlElement producto = documento.CreateElement("producto");
    producto.SetAttribute("codigo", "P001");
    producto.SetAttribute("categoria", "electrónica");

    factura.AppendChild(producto);

    // Datos del producto
    XmlElement descripcion = documento.CreateElement("descripcion");
    descripcion.InnerText = "Teclado inalámbrico";
    producto.AppendChild(descripcion);

    XmlElement cantidad = documento.CreateElement("cantidad");
    cantidad.InnerText = "2";
    producto.AppendChild(cantidad);

    XmlElement precio = documento.CreateElement("precio");
    precio.SetAttribute("impuesto", "16");
    precio.InnerText = "450.00";
    producto.AppendChild(precio);

    return documento;
  }
}
