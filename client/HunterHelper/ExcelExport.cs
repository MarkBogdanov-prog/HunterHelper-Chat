using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace HunterHelper
{
    internal static class ExcelExport
    {
        private const string SheetNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string OfficeRelationships = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string PackageRelationships = "http://schemas.openxmlformats.org/package/2006/relationships";

        internal static void Save(string path, IList<DataRowView> rows, string totals)
        {
            string temp = Path.Combine(Path.GetDirectoryName(path), Guid.NewGuid().ToString("N") + ".xlsx");
            try
            {
                using (var file = File.Create(temp))
                using (var book = new ZipArchive(file, ZipArchiveMode.Create))
                {
                    Part(book, "[Content_Types].xml",
                        "<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'>" +
                        "<Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/>" +
                        "<Default Extension='xml' ContentType='application/xml'/>" +
                        "<Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/>" +
                        "<Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
                    Relationship(book, "_rels/.rels", "officeDocument", "xl/workbook.xml");
                    Relationship(book, "xl/_rels/workbook.xml.rels", "worksheet", "worksheets/sheet1.xml");
                    Part(book, "xl/workbook.xml", "<workbook xmlns='" + SheetNamespace + "' xmlns:r='" +
                        OfficeRelationships + "'><sheets><sheet name='Журнал трофеев' sheetId='1' r:id='rId1'/></sheets></workbook>");

                    using (var stream = book.CreateEntry("xl/worksheets/sheet1.xml").Open())
                    using (var xml = XmlWriter.Create(stream))
                    {
                        string[] columns = { "Дата", "Животное", "Вес, кг", "Место", "Заметки", "Фото" };
                        xml.WriteStartElement("worksheet", SheetNamespace);
                        xml.WriteStartElement("cols", SheetNamespace);
                        xml.WriteStartElement("col", SheetNamespace);
                        xml.WriteAttributeString("min", "1");
                        xml.WriteAttributeString("max", columns.Length.ToString(CultureInfo.InvariantCulture));
                        xml.WriteAttributeString("width", "23");
                        xml.WriteAttributeString("customWidth", "1");
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                        xml.WriteStartElement("sheetData", SheetNamespace);
                        xml.WriteStartElement("row", SheetNamespace);
                        foreach (var column in columns) Cell(xml, column, false);
                        xml.WriteEndElement();
                        foreach (DataRowView row in rows)
                        {
                            xml.WriteStartElement("row", SheetNamespace);
                            foreach (var column in columns)
                            {
                                object value = row[column];
                                Cell(xml, Convert.ToString(value, CultureInfo.InvariantCulture),
                                    column == "Вес, кг" && value != DBNull.Value);
                            }
                            xml.WriteEndElement();
                        }
                        xml.WriteStartElement("row", SheetNamespace);
                        Cell(xml, totals, false);
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                    }
                }
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        private static void Cell(XmlWriter xml, string value, bool numeric)
        {
            xml.WriteStartElement("c", SheetNamespace);
            if (numeric) xml.WriteElementString("v", SheetNamespace, value);
            else
            {
                xml.WriteAttributeString("t", "inlineStr");
                xml.WriteStartElement("is", SheetNamespace);
                xml.WriteStartElement("t", SheetNamespace);
                xml.WriteAttributeString("xml", "space", null, "preserve");
                xml.WriteString(value);
                xml.WriteEndElement();
                xml.WriteEndElement();
            }
            xml.WriteEndElement();
        }

        private static void Relationship(ZipArchive book, string path, string type, string target)
        {
            Part(book, path, "<Relationships xmlns='" + PackageRelationships +
                "'><Relationship Id='rId1' Type='" + OfficeRelationships + "/" + type +
                "' Target='" + target + "'/></Relationships>");
        }

        private static void Part(ZipArchive book, string path, string markup)
        {
            using (var writer = new StreamWriter(book.CreateEntry(path).Open(), new UTF8Encoding(false)))
                writer.Write(markup);
        }
    }
}
