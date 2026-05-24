using HouseRental.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

// Alias iTextSharp types to avoid collision with System.Drawing
using iFont      = iTextSharp.text.Font;
using iRectangle = iTextSharp.text.Rectangle;
using iColor     = iTextSharp.text.BaseColor;

namespace HouseRental.Services;

public class PdfService
{
    private readonly iColor _primary   = new iColor(67, 97, 238);
    private readonly iColor _darkColor = new iColor(29, 43, 78);
    private readonly iColor _lightGray = new iColor(245, 247, 255);
    private readonly iColor _white     = iColor.WHITE;
    private readonly iColor _textDark  = new iColor(43, 45, 66);
    private readonly iColor _grayText  = new iColor(108, 117, 125);

    private iFont TitleFont    => FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 22, iColor.WHITE);
    private iFont SubFont      => FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new iColor(43, 45, 66));
    private iFont NormalFont   => FontFactory.GetFont(FontFactory.HELVETICA, 10,      new iColor(43, 45, 66));
    private iFont SmallGray    => FontFactory.GetFont(FontFactory.HELVETICA, 9,       new iColor(108, 117, 125));
    private iFont TableHeader  => FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, iColor.WHITE);
    private iFont TableCell    => FontFactory.GetFont(FontFactory.HELVETICA, 10,      new iColor(43, 45, 66));

    // ─── SHARED HELPERS ────────────────────────────────────────────────────────
    private void AddHeader(Document doc, string title, string subtitle = "")
    {
        var headerTable = new PdfPTable(1) { WidthPercentage = 100 };
        var cell = new PdfPCell
        {
            BackgroundColor = _darkColor,
            Border          = iRectangle.NO_BORDER,
            Padding         = 20
        };
        cell.AddElement(new Paragraph("House Rental Management System",
            FontFactory.GetFont(FontFactory.HELVETICA, 11, iColor.WHITE)));
        cell.AddElement(new Paragraph(title, TitleFont) { SpacingBefore = 4 });
        if (!string.IsNullOrEmpty(subtitle))
            cell.AddElement(new Paragraph(subtitle,
                FontFactory.GetFont(FontFactory.HELVETICA, 10, new iColor(180, 190, 220))));
        headerTable.AddCell(cell);
        doc.Add(headerTable);
        doc.Add(new Paragraph(" "));
    }

    private PdfPCell MakeHeaderCell(string text) => new PdfPCell(new Phrase(text, TableHeader))
    {
        BackgroundColor     = _primary,
        HorizontalAlignment = Element.ALIGN_CENTER,
        Padding             = 8,
        Border              = iRectangle.NO_BORDER
    };

    private PdfPCell MakeDataCell(string text, bool alt = false) => new PdfPCell(new Phrase(text, TableCell))
    {
        BackgroundColor  = alt ? _lightGray : _white,
        Padding          = 7,
        Border           = iRectangle.NO_BORDER,
        BorderWidthBottom= 0.5f,
        BorderColorBottom= new iColor(222, 226, 230)
    };

    // ─── RENT INVOICE ──────────────────────────────────────────────────────────
    public void GenerateRentInvoice(Rent rent, string filePath)
    {
        var doc = new Document(PageSize.A4, 50, 50, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();

        AddHeader(doc, "RENT INVOICE", $"Invoice #{rent.Id:D6}  •  {rent.Date:MMMM dd, yyyy}");

        var info = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 10 };
        info.SetWidths(new float[] { 1f, 2f });

        void AddRow(string label, string value, bool alt = false)
        {
            var borderColor = new iColor(222, 226, 230);
            var bg = alt ? _lightGray : _white;
            info.AddCell(new PdfPCell(new Phrase(label, SubFont))
                { BackgroundColor = bg, Padding = 8, Border = iRectangle.BOX, BorderColor = borderColor });
            info.AddCell(new PdfPCell(new Phrase(value, NormalFont))
                { BackgroundColor = bg, Padding = 8, Border = iRectangle.BOX, BorderColor = borderColor });
        }

        AddRow("Invoice ID",   $"#{rent.Id:D6}");
        AddRow("Tenant Name",  rent.TenantName,  true);
        AddRow("Apartment",    rent.ApartmentName);
        AddRow("Rent Date",    rent.Date.ToString("dd MMM yyyy"), true);
        AddRow("Amount Due",   $"PKR {rent.Amount:N2}");
        doc.Add(info);

        doc.Add(new Paragraph(" "));
        var amtTable = new PdfPTable(1) { WidthPercentage = 50, HorizontalAlignment = Element.ALIGN_RIGHT };
        amtTable.AddCell(new PdfPCell(
            new Phrase($"TOTAL:  PKR {rent.Amount:N2}",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, iColor.WHITE)))
        {
            BackgroundColor     = _primary,
            Padding             = 14,
            HorizontalAlignment = Element.ALIGN_CENTER,
            Border              = iRectangle.NO_BORDER
        });
        doc.Add(amtTable);

        doc.Add(new Paragraph(" "));
        doc.Add(new Paragraph($"Generated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }

    // ─── EXPORT LANDLORDS ──────────────────────────────────────────────────────
    public void ExportLandlords(List<Landlord> data, string filePath)
    {
        var doc = new Document(PageSize.A4, 40, 40, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();
        AddHeader(doc, "Landlords Report", $"Total Records: {data.Count}  •  {DateTime.Now:dd MMM yyyy}");

        var table = new PdfPTable(4) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 0.5f, 2.5f, 2f, 1.5f });
        foreach (var h in new[] { "ID", "Name", "Phone", "Gender" })
            table.AddCell(MakeHeaderCell(h));

        for (int i = 0; i < data.Count; i++)
        {
            bool alt = i % 2 == 1;
            table.AddCell(MakeDataCell(data[i].Id.ToString(), alt));
            table.AddCell(MakeDataCell(data[i].Name, alt));
            table.AddCell(MakeDataCell(data[i].Phone, alt));
            table.AddCell(MakeDataCell(data[i].Gender, alt));
        }
        doc.Add(table);
        doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }

    // ─── EXPORT TENANTS ────────────────────────────────────────────────────────
    public void ExportTenants(List<Tenant> data, string filePath)
    {
        var doc = new Document(PageSize.A4, 40, 40, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();
        AddHeader(doc, "Tenants Report", $"Total Records: {data.Count}  •  {DateTime.Now:dd MMM yyyy}");

        var table = new PdfPTable(4) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 0.5f, 2.5f, 2f, 1.5f });
        foreach (var h in new[] { "ID", "Name", "Phone", "Status" })
            table.AddCell(MakeHeaderCell(h));

        for (int i = 0; i < data.Count; i++)
        {
            bool alt = i % 2 == 1;
            table.AddCell(MakeDataCell(data[i].Id.ToString(), alt));
            table.AddCell(MakeDataCell(data[i].Name, alt));
            table.AddCell(MakeDataCell(data[i].Phone, alt));
            table.AddCell(MakeDataCell(data[i].Status, alt));
        }
        doc.Add(table);
        doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }

    // ─── EXPORT APARTMENTS ─────────────────────────────────────────────────────
    public void ExportApartments(List<Apartment> data, string filePath)
    {
        var doc = new Document(PageSize.A4.Rotate(), 40, 40, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();
        AddHeader(doc, "Apartments Report", $"Total Records: {data.Count}  •  {DateTime.Now:dd MMM yyyy}");

        var table = new PdfPTable(6) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 0.5f, 2f, 2.5f, 1.5f, 1.5f, 2f });
        foreach (var h in new[] { "ID", "Name", "Address", "Type", "Cost (PKR)", "Owner" })
            table.AddCell(MakeHeaderCell(h));

        for (int i = 0; i < data.Count; i++)
        {
            bool alt = i % 2 == 1;
            var a = data[i];
            table.AddCell(MakeDataCell(a.Id.ToString(), alt));
            table.AddCell(MakeDataCell(a.Name, alt));
            table.AddCell(MakeDataCell(a.Address, alt));
            table.AddCell(MakeDataCell(a.Type, alt));
            table.AddCell(MakeDataCell(a.Cost.ToString("N2"), alt));
            table.AddCell(MakeDataCell(a.OwnerName, alt));
        }
        doc.Add(table);
        doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }

    // ─── EXPORT RENTS ──────────────────────────────────────────────────────────
    public void ExportRents(List<Rent> data, string filePath)
    {
        var doc = new Document(PageSize.A4.Rotate(), 40, 40, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();
        AddHeader(doc, "Rents Report", $"Total Records: {data.Count}  •  {DateTime.Now:dd MMM yyyy}");

        var table = new PdfPTable(5) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 0.5f, 2.5f, 2.5f, 2f, 1.5f });
        foreach (var h in new[] { "ID", "Apartment", "Tenant", "Date", "Amount (PKR)" })
            table.AddCell(MakeHeaderCell(h));

        for (int i = 0; i < data.Count; i++)
        {
            bool alt = i % 2 == 1;
            var r = data[i];
            table.AddCell(MakeDataCell(r.Id.ToString(), alt));
            table.AddCell(MakeDataCell(r.ApartmentName, alt));
            table.AddCell(MakeDataCell(r.TenantName, alt));
            table.AddCell(MakeDataCell(r.Date.ToString("dd MMM yyyy"), alt));
            table.AddCell(MakeDataCell(r.Amount.ToString("N2"), alt));
        }
        doc.Add(table);

        // Totals row
        doc.Add(new Paragraph(" "));
        decimal total = data.Sum(r => r.Amount);
        var totTable = new PdfPTable(1) { WidthPercentage = 100 };
        totTable.AddCell(new PdfPCell(
            new Phrase($"TOTAL COLLECTED:  PKR {total:N2}",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, iColor.WHITE)))
        {
            BackgroundColor     = _primary,
            Padding             = 10,
            HorizontalAlignment = Element.ALIGN_RIGHT,
            Border              = iRectangle.NO_BORDER
        });
        doc.Add(totTable);

        doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }

    // ─── MONTHLY REPORT ────────────────────────────────────────────────────────
    public void GenerateMonthlyReport(List<Rent> data, int year, int month, string filePath)
    {
        var doc = new Document(PageSize.A4.Rotate(), 40, 40, 30, 30);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create, FileAccess.Write));
        doc.Open();

        string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");
        AddHeader(doc, "Monthly Rent Report", monthName);

        // Summary cards table
        decimal total = data.Sum(r => r.Amount);
        var sumTable = new PdfPTable(3) { WidthPercentage = 100, SpacingAfter = 15 };

        void SummaryCard(string label, string val)
        {
            var c = new PdfPCell
            {
                BackgroundColor = _lightGray,
                Border          = iRectangle.BOX,
                BorderColor     = new iColor(222, 226, 230),
                Padding         = 14
            };
            c.AddElement(new Paragraph(label, SmallGray));
            c.AddElement(new Paragraph(val,
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, _primary)));
            sumTable.AddCell(c);
        }

        SummaryCard("Total Collected", $"PKR {total:N2}");
        SummaryCard("Transactions",    data.Count.ToString());
        SummaryCard("Report Month",    monthName);
        doc.Add(sumTable);

        // Detail table
        var table = new PdfPTable(5) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 0.5f, 2.5f, 2.5f, 2f, 1.5f });
        foreach (var h in new[] { "ID", "Apartment", "Tenant", "Date", "Amount (PKR)" })
            table.AddCell(MakeHeaderCell(h));

        for (int i = 0; i < data.Count; i++)
        {
            bool alt = i % 2 == 1;
            var r = data[i];
            table.AddCell(MakeDataCell(r.Id.ToString(), alt));
            table.AddCell(MakeDataCell(r.ApartmentName, alt));
            table.AddCell(MakeDataCell(r.TenantName, alt));
            table.AddCell(MakeDataCell(r.Date.ToString("dd MMM yyyy"), alt));
            table.AddCell(MakeDataCell(r.Amount.ToString("N2"), alt));
        }
        doc.Add(table);
        doc.Add(new Paragraph($"\nGenerated on: {DateTime.Now:dd MMM yyyy, HH:mm}", SmallGray));
        doc.Close();
    }
}
