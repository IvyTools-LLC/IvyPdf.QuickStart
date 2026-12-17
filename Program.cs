using IvyPdf;
using IvyPdf.Layout;

// dotnet run -- <report.pdf> [table title, default "balance sheet"] [row label, default "Total assets"]
if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: QuickStart <report.pdf> [table title] [row label]");
    return;
}
IvyPdf.License.SetStatus(IvyPdf.LicenseStatus.Community);    // declare the applicable category

string pdf = args[0], title = args.Length > 1 ? args[1] : "balance sheet", label = args.Length > 2 ? args[2] : "Total assets";

var read = PdfLayout.ReadOptions();
read.RenderPdf = true;                                      // original page pixels for evidence.png
var p = PdfLayout.Open(pdf, read);                           // the layout is built on first use
Console.WriteLine(p.Overview());                              // the outline and every table, in a page of text

var table = p.Reset().FindTableTitled(title).CurrentTable();  // throws, saying what it looked for, when there is none
Console.WriteLine(table.ToMarkdown());

var dt = table.ToDataTable(new TableReadOptions { SectionColumn = true });
var found = dt.Lookup(label);                                 // the first figure column; pass column: "..." to choose one
Console.WriteLine(found.Ok ? $"{found.Source}   page {found.Page}, {found.Location}" : "not found: " + found.Why);
if (found.Ok) p.SaveLocationPng("evidence.png", found);       // the page cut to the cell, marked

p.SaveIpb("report.ipb");                                      // tokens + layout; PdfLayout.OpenIpb opens it in milliseconds
