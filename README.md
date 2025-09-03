# Life.to ETF Total Return Calculator

This C# console application calculates the total return for the Life.to ETF over the last 5 years, including both price appreciation and dividend income.

## Features

- **Price Return Calculation**: Shows the percentage and dollar change in ETF price
- **Dividend Analysis**: Calculates total dividends received and dividend yield
- **Total Return**: Combines price appreciation and dividend income
- **Annualized Returns**: Shows the compound annual growth rate
- **Monthly Breakdown**: Displays monthly performance data for the last 5 years

## Data Included

The application includes historical data from October 2020 to August 2025, including:
- Monthly OHLCV data (Open, High, Low, Close, Adjusted Close, Volume)
- Monthly dividend payments
- Price adjustments for splits and distributions

## How to Run

### Prerequisites
- .NET 8.0 SDK or later
- Windows, macOS, or Linux

### Build and Run
1. Open a terminal in the project directory
2. Build the project:
   ```bash
   dotnet build
   ```
3. Run the application:
   ```bash
   dotnet run
   ```

### Alternative: Run without building
```bash
dotnet run --no-build
```

## Output

The application will display:
- Analysis period and price range
- Price return percentage and dollar amount
- Total dividends received and dividend yield
- Total return (price + dividends)
- Annualized total return
- Monthly performance breakdown

## Sample Output

```
=== Life.to ETF Total Return Calculator ===

Analysis Period: Oct 2020 to Aug 2025
Starting Price (Adj Close): $12.48
Ending Price (Adj Close): $18.17

Price Return: 45.59%
Price Return: $5.69

Total Dividends Received: $8.125
Dividend Yield: 65.10%

Total Return: 110.69%
Total Return: $13.815

Time Period: 4.84 years
Annualized Total Return: 16.45%

=== Monthly Performance Breakdown (Last 5 Years) ===
Date            Adj Close        Dividend        Monthly Return
----------------------------------------------------------------------
Oct 2020        $12.48          $0.125          0.00%
Nov 2020        $13.51          $0.125          8.25%
...
```

## Data Structure

The `ETFDataPoint` class contains:
- **Date**: Trading date
- **Open/High/Low/Close**: Standard OHLC prices
- **AdjClose**: Adjusted close price (accounts for splits/dividends)
- **Volume**: Trading volume
- **Dividend**: Monthly dividend payment

## Notes

- Uses adjusted close prices for accurate return calculations
- Dividends are assumed to be paid monthly
- Annualized returns use compound annual growth rate (CAGR) formula
- The application handles the transition from $0.125 to $0.135 to $0.16 to $0.19 dividends over time
