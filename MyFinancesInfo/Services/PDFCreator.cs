
using MyFinancesInfo.Models.Wrappers;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;

namespace MyFinancesInfo.Services
{
    public class PDFCreator
    {
        public void GenerateGrid(List<TransactionWrapper> transactions, string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Nazwa").Bold();
                            header.Cell().Element(CellStyle).Text("Data").Bold();
                            header.Cell().Element(CellStyle).Text("Opis").Bold();
                            header.Cell().Element(CellStyle).Text("Kwota").Bold();
                            header.Cell().Element(CellStyle).Text("Kategoria").Bold();
                            header.Cell().Element(CellStyle).Text("Typ Transakcji").Bold();
                        });

                        foreach (var transaction in transactions)
                        {
                            table.Cell().Element(CellStyle)
                                .Text(transaction.Name ?? "");

                            table.Cell().Element(CellStyle)
                                .Text(transaction.Date.ToString("dd.MM.yyyy"));

                            table.Cell().Element(CellStyle)
                                .Text(transaction.Description ?? "");

                            table.Cell().Element(CellStyle)
                                .AlignRight()
                                .Text(transaction.Cost.ToString("N2") + " zł");

                            table.Cell().Element(CellStyle)
                                .Text(transaction.Category?.Name ?? "");

                            table.Cell().Element(CellStyle)
                                .Text(transaction.TransactionTypeName);
                        }
                    });
                });
            })
            .GeneratePdf(filePath);
        }

        private static IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Black)
                .AlignCenter()
                .Padding(5);
            
        }
    }
}
