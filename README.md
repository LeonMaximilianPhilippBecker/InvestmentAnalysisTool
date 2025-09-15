# Investment Analysis & Monte Carlo Simulation Tool

A financial simulation tool using .NET 8 and Blazor. It analyzes and compares investment strategies via Monte Carlo simulations. The backend uses the Heston model to simulate asset prices and volatility. The Blazor UI allows users to configure parameters, run simulations, and view results.

## 🚩 Current Status & Red Flags 🚩

This project is a functional proof-of-concept and a work in progress.

**What's Done:**
* C# Monte Carlo engine using the Heston model.
* Hard-coded C# investment strategies (Buy and Hold, Covered Calls, etc.).
* Blazor Server UI for configuring and running simulations.
* Statistical analysis of results with Excel export.

**What's NOT Done & The Future Roadmap:**
* **Hard-Coded Strategies:** Strategies are hard-coded in C#. Adding or changing them requires recompiling the code.
* **The Future is a DSL:** The plan is to replace hard-coded strategies with a custom F# DSL. This will allow defining strategies without changing the C# code.
* **No Backtesting Engine:** The system is a simulator, not a true backtesting engine. The next step is building an engine to run the DSL against historical data.
* **Monolithic Structure:** The UI is tightly coupled to the engine. The plan is to separate them into a standalone backend and front-end.

## Core Features (Current Implementation)

* **Heston Model:** Generates stochastic simulations of asset prices and volatility.
* **Multi-Asset Simulation:** Simulates portfolios with multiple correlated assets.
* **Hard-coded Strategies:** Implements and compares strategies like Leveraged Buy and Hold, Covered Calls, and LEAPS Roll-Over.
* **Customizable Simulations:** Configure initial investment, savings, goals, and retirement scenarios.
* **Statistical Analysis:** Evaluates results for mean/median returns, standard deviation, and goal probability.
* **Web UI:** Built with Blazor Server and MudBlazor for configuration and viewing results.
* **Excel Export:** Download simulation statistics as an .xlsx file.

## Project Structure

* **InvestmentAnalysisLibrary:** The core C# class library with the simulator, Heston model, and strategies.
* **InvestmentAnalysisFrontEnd3:** The Blazor Server web application UI.
* **InvestmentAnalysisLibrary.Test:** xUnit test project for the core library.

## Key Technologies

* **Backend:** .NET 8, C#
* **Frontend:** Blazor Server
* **UI Components:** MudBlazor, Blazorise.Charts
* **Excel Generation:** EPPlus
* **Testing:** xUnit, Moq

## How to Run the Project

1. Install the .NET 8 SDK.
2. Open the solution and restore NuGet packages.
3. Set `InvestmentAnalysisFrontEnd3` as the startup project.
4. Build and run.
