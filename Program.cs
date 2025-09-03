using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TotalReturnCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Life.to ETF Total Return Calculator ===\n");
            
            // Parse the ETF data
            var etfData = ParseETFData();
            
            // Calculate total return for the last 5 years
            CalculateTotalReturn(etfData);
            
            // Calculate returns from different starting years
            CalculateReturnsFromDifferentYears(etfData);
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        
        static List<ETFDataPoint> ParseETFData()
        {
            var data = new List<ETFDataPoint>();
            
            // Add all the data points from the provided information
            // Format: Date, Open, High, Low, Close, Adj Close, Volume, Dividend
            
            // 2025 data
            data.Add(new ETFDataPoint(new DateTime(2025, 8, 1), 18.00m, 18.86m, 17.60m, 18.36m, 18.17m, 375100, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 7, 1), 18.31m, 18.99m, 17.94m, 18.00m, 17.63m, 560000, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 6, 1), 18.32m, 18.90m, 18.18m, 18.25m, 17.69m, 439700, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 5, 1), 18.99m, 19.01m, 17.96m, 18.49m, 17.74m, 453800, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 4, 1), 20.02m, 20.06m, 17.24m, 19.01m, 18.06m, 478400, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 3, 1), 21.18m, 21.24m, 19.78m, 20.08m, 18.90m, 457200, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 2, 1), 20.32m, 21.25m, 20.32m, 21.08m, 19.66m, 243900, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2025, 1, 1), 19.44m, 20.79m, 19.30m, 20.60m, 19.04m, 320600, 0.19m));
            
            // 2024 data
            data.Add(new ETFDataPoint(new DateTime(2024, 12, 1), 20.32m, 20.36m, 19.20m, 19.26m, 17.62m, 395900, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 11, 1), 21.15m, 21.17m, 19.81m, 20.45m, 18.54m, 456000, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 10, 1), 21.87m, 22.23m, 20.96m, 20.97m, 18.84m, 226900, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 9, 1), 22.78m, 22.78m, 21.83m, 21.98m, 19.58m, 252800, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 8, 1), 22.19m, 22.88m, 21.27m, 22.74m, 20.09m, 194300, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 7, 1), 21.56m, 22.40m, 21.21m, 22.01m, 19.28m, 291600, 0.19m));
            data.Add(new ETFDataPoint(new DateTime(2024, 6, 1), 21.25m, 22.06m, 21.25m, 21.59m, 18.77m, 317700, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2024, 5, 1), 20.89m, 21.85m, 20.85m, 21.23m, 18.32m, 130900, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2024, 4, 1), 21.86m, 21.86m, 20.60m, 20.89m, 17.89m, 295400, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2024, 3, 1), 21.63m, 22.04m, 21.61m, 21.96m, 18.67m, 159400, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2024, 2, 1), 21.47m, 22.07m, 21.22m, 21.55m, 18.18m, 177900, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2024, 1, 1), 20.95m, 21.74m, 20.95m, 21.53m, 18.03m, 192700, 0.16m));
            
            // 2023 data
            data.Add(new ETFDataPoint(new DateTime(2023, 12, 1), 20.16m, 20.90m, 20.10m, 20.79m, 17.28m, 148700, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 11, 1), 19.56m, 20.40m, 19.46m, 20.19m, 16.65m, 164500, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 10, 1), 20.52m, 20.87m, 19.32m, 19.49m, 15.94m, 160000, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 9, 1), 21.26m, 21.36m, 20.50m, 20.52m, 16.65m, 151200, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 8, 1), 20.94m, 21.51m, 20.67m, 21.13m, 17.02m, 131800, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 7, 1), 21.22m, 21.61m, 20.57m, 21.02m, 16.80m, 173900, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 6, 1), 20.88m, 21.59m, 20.88m, 21.31m, 16.90m, 164200, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 5, 1), 21.84m, 21.97m, 20.77m, 21.00m, 16.53m, 245900, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 4, 1), 21.46m, 22.45m, 21.46m, 21.83m, 17.06m, 172000, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 3, 1), 20.93m, 21.45m, 20.48m, 21.45m, 16.64m, 135200, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 2, 1), 21.54m, 21.83m, 20.86m, 20.87m, 16.07m, 144600, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2023, 1, 1), 21.88m, 22.40m, 21.38m, 21.57m, 16.48m, 205400, 0.16m));
            
            // 2022 data
            data.Add(new ETFDataPoint(new DateTime(2022, 12, 1), 22.29m, 22.72m, 21.72m, 21.88m, 16.60m, 161300, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 11, 1), 21.38m, 22.27m, 20.88m, 22.25m, 16.76m, 166100, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 10, 1), 20.20m, 21.25m, 19.80m, 21.25m, 15.88m, 159800, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 9, 1), 20.38m, 21.29m, 19.79m, 19.79m, 14.67m, 213700, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 8, 1), 22.13m, 22.13m, 20.50m, 20.50m, 15.08m, 196400, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 7, 1), 22.04m, 22.49m, 21.59m, 22.13m, 16.16m, 127300, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 6, 1), 22.35m, 23.17m, 20.51m, 21.75m, 15.77m, 181800, 0.16m));
            data.Add(new ETFDataPoint(new DateTime(2022, 5, 1), 22.30m, 22.93m, 21.70m, 22.51m, 16.23m, 142600, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2022, 4, 1), 23.00m, 24.24m, 22.41m, 22.41m, 16.06m, 111500, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2022, 3, 1), 21.80m, 23.25m, 21.40m, 22.97m, 16.36m, 141200, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2022, 2, 1), 22.49m, 22.52m, 21.01m, 21.84m, 15.46m, 196000, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2022, 1, 1), 23.51m, 23.51m, 21.10m, 22.10m, 15.55m, 299700, 0.135m));
            
            // 2021 data
            data.Add(new ETFDataPoint(new DateTime(2021, 12, 1), 22.46m, 23.82m, 22.35m, 23.67m, 16.56m, 163900, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2021, 11, 1), 23.40m, 23.88m, 22.42m, 22.42m, 15.59m, 210900, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2021, 10, 1), 22.48m, 23.47m, 22.31m, 23.30m, 16.11m, 173500, 0.135m));
            data.Add(new ETFDataPoint(new DateTime(2021, 9, 1), 24.01m, 24.06m, 22.31m, 22.52m, 15.48m, 157100, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 8, 1), 23.39m, 24.85m, 23.35m, 23.89m, 16.34m, 148000, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 7, 1), 22.79m, 23.49m, 22.72m, 23.30m, 15.85m, 98100, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 6, 1), 21.84m, 22.80m, 21.41m, 22.61m, 15.30m, 151600, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 5, 1), 21.69m, 22.27m, 21.57m, 21.81m, 14.59m, 220300, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 4, 1), 21.06m, 22.14m, 20.90m, 21.55m, 14.33m, 227400, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 3, 1), 20.64m, 21.34m, 20.09m, 21.05m, 13.92m, 229400, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 2, 1), 21.46m, 21.67m, 20.50m, 20.61m, 13.55m, 190200, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2021, 1, 1), 21.19m, 22.13m, 20.87m, 21.21m, 13.86m, 255500, 0.125m));
            
            // 2020 data
            data.Add(new ETFDataPoint(new DateTime(2020, 12, 1), 21.12m, 21.51m, 20.73m, 21.16m, 13.74m, 268400, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2020, 11, 1), 19.82m, 21.99m, 19.82m, 20.92m, 13.51m, 357700, 0.125m));
            data.Add(new ETFDataPoint(new DateTime(2020, 10, 1), 21.08m, 21.37m, 19.45m, 19.45m, 12.48m, 241500, 0.125m));
            
            return data.OrderByDescending(x => x.Date).ToList();
        }
        
        static void CalculateTotalReturn(List<ETFDataPoint> data)
        {
            if (data.Count < 2)
            {
                Console.WriteLine("Insufficient data for calculation.");
                return;
            }
            
            var startDate = data.Last().Date;
            var endDate = data.First().Date;
            var startPrice = data.Last().AdjClose;
            var endPrice = data.First().AdjClose;
            
            Console.WriteLine($"Analysis Period: {startDate:MMM yyyy} to {endDate:MMM yyyy}");
            Console.WriteLine($"Starting Price (Adj Close): ${startPrice:F2}");
            Console.WriteLine($"Ending Price (Adj Close): ${endPrice:F2}");
            Console.WriteLine();
            
            // Calculate price return
            var priceReturn = (endPrice - startPrice) / startPrice;
            var priceReturnPercent = priceReturn * 100;
            
            Console.WriteLine($"Price Return: {priceReturnPercent:F2}%");
            Console.WriteLine($"Price Return: ${endPrice - startPrice:F2}");
            Console.WriteLine();
            
            // Calculate total dividends received (without reinvestment)
            var totalDividends = data.Sum(x => x.Dividend);
            Console.WriteLine($"Total Dividends Received (No Reinvestment): ${totalDividends:F3}");
            
            // Calculate dividend yield
            var dividendYield = totalDividends / startPrice * 100;
            Console.WriteLine($"Dividend Yield: {dividendYield:F2}%");
            Console.WriteLine();
            
            // Calculate total return without dividend reinvestment
            var totalReturnNoDRIP = priceReturn + (totalDividends / startPrice);
            var totalReturnNoDRIPPercent = totalReturnNoDRIP * 100;
            var totalReturnNoDRIPDollars = (endPrice - startPrice) + totalDividends;
            
            Console.WriteLine($"Total Return (No DRIP): {totalReturnNoDRIPPercent:F2}%");
            Console.WriteLine($"Total Return (No DRIP): ${totalReturnNoDRIPDollars:F3}");
            Console.WriteLine();
            
            // Calculate dividend reinvestment scenario
            var dripResults = CalculateDividendReinvestment(data);
            Console.WriteLine("=== Dividend Reinvestment Analysis ===");
            Console.WriteLine($"Final Shares with DRIP: {dripResults.FinalShares:F4}");
            Console.WriteLine($"Final Value with DRIP: ${dripResults.FinalValue:F2}");
            Console.WriteLine($"Total Return with DRIP: {dripResults.TotalReturnPercent:F2}%");
            Console.WriteLine($"Total Return with DRIP: ${dripResults.TotalReturnDollars:F3}");
            Console.WriteLine();
            
            // Calculate annualized returns
            var years = (endDate - startDate).TotalDays / 365.25;
            
            var annualizedReturnNoDRIP = Math.Pow((double)(1 + totalReturnNoDRIP), 1.0 / years) - 1;
            var annualizedReturnNoDRIPPercent = annualizedReturnNoDRIP * 100;
            
            var annualizedReturnDRIP = Math.Pow((double)(1 + dripResults.TotalReturn), 1.0 / years) - 1;
            var annualizedReturnDRIPPercent = annualizedReturnDRIP * 100;
            
            Console.WriteLine($"Time Period: {years:F2} years");
            Console.WriteLine($"Annualized Total Return (No DRIP): {annualizedReturnNoDRIPPercent:F2}%");
            Console.WriteLine($"Annualized Total Return (With DRIP): {annualizedReturnDRIPPercent:F2}%");
            Console.WriteLine($"DRIP Advantage: {annualizedReturnDRIPPercent - annualizedReturnNoDRIPPercent:F2} percentage points");
            Console.WriteLine();
            
            // Show monthly breakdown for the last 5 years
            Console.WriteLine("=== Monthly Performance Breakdown (Last 5 Years) ===");
            var fiveYearsAgo = DateTime.Now.AddYears(-5);
            var recentData = data.Where(x => x.Date >= fiveYearsAgo).OrderBy(x => x.Date).ToList();
            
            if (recentData.Count > 0)
            {
                Console.WriteLine($"Date\t\tAdj Close\tDividend\tMonthly Return");
                Console.WriteLine(new string('-', 70));
                
                for (int i = 0; i < recentData.Count; i++)
                {
                    var current = recentData[i];
                    var monthlyReturn = i > 0 ? (current.AdjClose - recentData[i-1].AdjClose) / recentData[i-1].AdjClose * 100 : 0;
                    
                    Console.WriteLine($"{current.Date:MMM yyyy}\t${current.AdjClose:F2}\t\t${current.Dividend:F3}\t\t{monthlyReturn:F2}%");
                }
                         }
         }
         
         static void CalculateReturnsFromDifferentYears(List<ETFDataPoint> data)
         {
             Console.WriteLine("=== Returns from Different Starting Years ===");
             Console.WriteLine("Starting Period\tYears\tPrice Return\tNo DRIP\tWith DRIP\tDRIP Advantage");
             Console.WriteLine(new string('-', 90));
             
             var endDate = data.First().Date;
             var endPrice = data.First().AdjClose;
             
             // Calculate returns from different starting years
             for (int year = 2020; year <= 2024; year++)
             {
                 var startData = data.Where(x => x.Date.Year == year).OrderBy(x => x.Date).FirstOrDefault();
                 if (startData != null)
                 {
                     var startPrice = startData.AdjClose;
                     var years = (endDate - startData.Date).TotalDays / 365.25;
                     
                     // Price return
                     var priceReturn = (endPrice - startPrice) / startPrice * 100;
                     
                     // Total return without DRIP
                     var periodData = data.Where(x => x.Date >= startData.Date).ToList();
                     var totalDividends = periodData.Sum(x => x.Dividend);
                     var totalReturnNoDRIP = priceReturn + (totalDividends / startPrice * 100);
                     
                     // Total return with DRIP
                     var dripResults = CalculateDividendReinvestment(periodData);
                     var totalReturnWithDRIP = dripResults.TotalReturnPercent;
                     
                     // DRIP advantage
                     var dripAdvantage = totalReturnWithDRIP - totalReturnNoDRIP;
                     
                     Console.WriteLine($"{startData.Date:MMM yyyy}\t\t{years:F1}\t{priceReturn:F2}%\t\t{totalReturnNoDRIP:F2}%\t{totalReturnWithDRIP:F2}%\t{dripAdvantage:F2}%");
                 }
             }
             Console.WriteLine();
         }
         
         static DRIPResult CalculateDividendReinvestment(List<ETFDataPoint> data)
        {
            // Start with 1 share
            var shares = 1.0m;
            var currentPrice = data.Last().AdjClose;
            var totalDividendAmount = 0.0m;
            
            // Sort data chronologically (oldest to newest)
            var chronologicalData = data.OrderBy(x => x.Date).ToList();
            
            foreach (var dataPoint in chronologicalData)
            {
                // Calculate dividend amount for current shares
                var dividendAmount = shares * dataPoint.Dividend;
                
                // Add to total dividends received
                totalDividendAmount += dividendAmount;
                
                // Calculate additional shares purchased with dividends
                var additionalShares = dividendAmount / dataPoint.AdjClose;
                
                // Add new shares to total
                shares += additionalShares;
            }
            
            // Calculate final value
            var finalPrice = chronologicalData.Last().AdjClose;
            var finalValue = shares * finalPrice;
            
            // Calculate total return (dividends already converted to shares)
            var initialValue = 1.0m * currentPrice;
            var totalReturn = (finalValue - initialValue) / initialValue;
            var totalReturnDollars = finalValue - initialValue;
            
            return new DRIPResult
            {
                FinalShares = shares,
                FinalValue = finalValue,
                TotalReturn = totalReturn,
                TotalReturnPercent = totalReturn * 100,
                TotalReturnDollars = totalReturnDollars
            };
        }
    }
    
              public class ETFDataPoint
     {
         public DateTime Date { get; set; }
         public decimal Open { get; set; }
         public decimal High { get; set; }
         public decimal Low { get; set; }
         public decimal Close { get; set; }
         public decimal AdjClose { get; set; }
         public int Volume { get; set; }
         public decimal Dividend { get; set; }
         
         public ETFDataPoint(DateTime date, decimal open, decimal high, decimal low, decimal close, decimal adjClose, int volume, decimal dividend)
         {
             Date = date;
             Open = open;
             High = high;
             Low = low;
             Close = close;
             AdjClose = adjClose;
             Volume = volume;
             Dividend = dividend;
         }
     }
     
     public class DRIPResult
     {
         public decimal FinalShares { get; set; }
         public decimal FinalValue { get; set; }
         public decimal TotalReturn { get; set; }
         public decimal TotalReturnPercent { get; set; }
         public decimal TotalReturnDollars { get; set; }
     }
 }
