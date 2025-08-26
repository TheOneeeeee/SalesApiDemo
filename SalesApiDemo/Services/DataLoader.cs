using ClosedXML.Excel;
using SalesApiDemo.Data;
using SalesApiDemo.Models;

namespace SalesApiDemo.Services
{
    public interface IDataLoader
    {
        void LoadSalesFromExcel(string filePath);
    }

    public class DataLoader : IDataLoader
    {
        private readonly SalesDbContext _db;

        public DataLoader(SalesDbContext db)
        {
            _db = db;
        }

        public void LoadSalesFromExcel(string filePath)
        {
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);
            var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                var sale = new Sale
                {

                    Product = row.Cell(1).GetValue<String>(),
                    Region = row.Cell(2).GetValue<String>(),
                    Amount = row.Cell(3).GetValue<Decimal>()

                };
                _db.Sales.Add(sale);
            }

            _db.SaveChanges();
        }
    }
}
