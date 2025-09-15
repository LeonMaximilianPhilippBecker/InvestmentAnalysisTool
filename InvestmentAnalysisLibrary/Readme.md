# **Project Icarus: The Backtesting Framework - A Living Document**

**Version:** 1.0
**Status:** Foundation & Vision Established

---

## **Preamble: Forging the Engine of Insight**

This document serves as the single source of truth for Project Icarus, a quantitative backtesting framework designed to model complex investment strategies against a spectrum of possible futures. The project began as a powerful prototype and has proven its core concepts. Now, the time has come to evolve it from a promising tool into a robust, scalable, and extensible platform. This document will chart that course.

---

## **Part 1: The System As It Is (The Foundation)**

The current system is a functional, feature-rich prototype built as a Blazor Server application. It successfully demonstrates the core value proposition: running Monte Carlo simulations of investment strategies.

### **1.1. Current Architecture: 2-Tier Monolith**
*   **Tier 1: `InvestmentAnalysisLibrary` (The Engine):** A C# class library containing all business logic.
    *   **Models:** It uses a sophisticated **Heston Model** for stochastic volatility simulation (`OptionsUtil`) and the **Black-Scholes Model** for pricing options.
    *   **Strategies:** It employs the **Strategy Pattern** to represent different investment approaches (`LeveragedBuyAndHoldStrategy`, `PoorMansCoveredCallStrategy`, etc.) as interchangeable C# classes. This is a strong, clean design.
    *   **Orchestration:** A central `MonteCarloSimulator` class manages the simulation loops and aggregates results.
*   **Tier 2: `InvestmentAnalysisFrontEnd3` (The UI):** A Blazor Server application.
    *   **State Management:** It uses a **singleton** instance of `MonteCarloSimulator`, making the entire application stateful.
    *   **User Interface:** A single, massive component, `Simulation.razor`, serves as the main interface. It binds UI controls directly to the properties of the singleton simulator, creating extremely tight coupling.

### **1.2. Current Capabilities**
*   **Simulation:** Can run thousands of Monte Carlo iterations using the Heston model for a single asset or multiple correlated assets.
*   **Strategies:** Supports a suite of pre-defined, hard-coded strategies.
*   **Analysis:** Generates a strong set of statistical outputs, including median/mean results, risk of ruin, and probability of success.
*   **Testing:** A good test suite (`InvestmentAnalysisLibrary.Test`) exists, providing validation for core mathematical functions and some strategy behaviors.

---

## **Part 2: The System As It Will Be (The Vision)**

The vision is for a professional-grade, 3-tier backtesting framework that is flexible, extensible, and user-empowering.

### **2.1. Desired Architecture: 3-Tier Service-Oriented**
*   **Tier 1: `InvestmentAnalysisLibrary` (The Engine):** Remains the core, but becomes a pure, **stateless** functional engine. Its job is to accept a request and return a result, with no memory of the previous run.
*   **Tier 2: `Icarus.Api` (The Service Layer):** A new, stateless ASP.NET Core Web API. It will expose the library's functionality via a clean, versioned RESTful interface. It will handle requests, call the library, and return results as JSON.
*   **Tier 3: `Icarus.Web` (The Frontend):** A new, rich client-side application built in **Angular**. It will provide a highly interactive and dynamic user experience, communicating exclusively with the API.

### **2.2. Desired Capabilities**
*   **Multiple Simulation Models:** The user can select from:
    1.  **Heston Model:** (Already implemented).
    2.  **Markov Regime-Switching:** To model different market "weather" (bull, bear, volatile).
    3.  **Historical Block Bootstrapping:** To generate paths by resampling historical data.
*   **The Crown Jewel: A Visual Strategy Builder:**
    *   Users will no longer be limited to pre-defined strategies. They will build their own using a **"Scratch-like" visual, drag-and-drop interface.**
    *   This implies a full **rules engine** in the backend capable of executing these user-defined strategies.
*   **Advanced Options Modeling:**
    *   Users can configure **bid-ask spreads** to model transaction costs.
    *   Users can model the **volatility smile/skew** by specifying how an option's Implied Volatility (IV) deviates from the underlying's realized volatility.
*   **Enhanced UX:**
    *   **Smart forms** for option configuration where fields are interdependent (e.g., changing Delta auto-calculates the strike).
    *   A fully functional **results carousel** to visualize individual simulation runs.
*   **Richer Analytics:** The output will be expanded to include **CAGR**, **annual portfolio volatility**, and a wider range of drawdown metrics (e.g., 25% drops).

---

## **Part 3: Analysis of Current Flaws & The Gap**

The "off the rails" feeling stems from the gap between the current state and the grand vision. The prototype's architecture cannot support the vision's complexity.

### **3.1. Identified Flaws in the Current System**
1.  **Tight Coupling:** The UI (`Simulation.razor`) directly manipulates the state of the engine (`MonteCarloSimulator`), making the system brittle and hard to reason about. A change in the library can instantly break the UI.
2.  **Global State:** Using a singleton for the simulator creates a single, shared state for the entire application. This is not scalable and leads to unpredictable behavior.
3.  **Incorrect Portfolio Modeling:** The `CombinedStrategy` is conceptually flawed. It does not simulate a unified portfolio but rather adds the results of independent simulations, ignoring the crucial effect of inter-asset correlation at each time step.
4.  **Monolithic UI:** The `Simulation.razor` component is a "God Component" that tries to do everything. It is difficult to maintain, test, and extend.
5.  **Brittle Tests:** Many strategy tests are "characterization tests" that re-implement the logic, making them hard to maintain and less effective as a safety net.

### **3.2. The Gap at a Glance**

| Category | Current State | Desired State | Gap Size |
| :--- | :--- | :--- | :--- |
| **Architecture** | 2-Tier Blazor Server | 3-Tier API + Angular | **Massive** |
| **Simulation Models**| Heston Only | Heston, Markov, Bootstrap | **Major** |
| **Strategy Builder**| Hard-coded C# | Visual Drag-and-Drop | **Massive** |
| **Options Model** | Simple (IV = RV) | Volatility Smile, Spreads| **Significant** |
| **Portfolio Model**| Flawed `CombinedStrategy`| Unified, Correlated | **Major (Conceptual)** |
| **Analytics** | Strong Base | +CAGR, Annual Vol | **Minor** |

---

## **Part 4: The Grand Plan - A Step-by-Step Roadmap**

This plan is broken into sequential phases. Each phase builds upon the last, transforming the prototype into the final vision.

### **Phase 1: Reforge the Core Library (The Engine)**
*Objective: Create a pure, stateless, and correct simulation engine with a clean public contract.*

*   **Step 1.1: Formalize the Input Contract.**
    *   **Action:** Create a `SimulationRequest` record. This will serve as a comprehensive, immutable DTO (Data Transfer Object) that contains all parameters needed for a single simulation run.
*   **Step 1.2: Make the Engine Stateless.**
    *   **Action:** Refactor `MonteCarloSimulator` to remove all public state properties (`NumeberOfIterations`, `LonTermGoal`, etc.). Modify its `RunSimulation` method to accept the `SimulationRequest` object as its sole parameter.
*   **Step 1.3: Correct the Portfolio Simulation Logic.**
    *   **Action:** Delete `CombinedStrategy.cs`. Modify the main loop inside `MonteCarloSimulator.RunSimulation` to correctly simulate a single, unified portfolio over time. For each iteration, the loop will manage the portfolio's total value, allocate new savings according to weights, and apply the *same strategy* to the different, correlated asset paths.
*   **Step 1.4: Strengthen the Tests.**
    *   **Action:** Refactor brittle "characterization" tests into focused unit tests that use mocking (`Moq`) to test specific behaviors in isolation.

### **Phase 2: Build the Service Layer (The API)**
*Objective: Expose the stateless engine via a clean, modern Web API.*

*   **Step 2.1: Create the API Project.**
    *   **Action:** Add a new ASP.NET Core Web API project named `Icarus.Api` to the solution.
*   **Step 2.2: Create the Simulation Endpoint.**
    *   **Action:** Create a `SimulationController` with a single `POST /api/simulation` endpoint. This endpoint will accept the `SimulationRequest` object in its request body.
*   **Step 2.3: Wire up the Dependencies.**
    *   **Action:** Configure the API's dependency injection to provide a **transient** or **scoped** instance of the (now stateless) `MonteCarloSimulator` to the controller.

### **Phase 3: Design the Future (Architecture & Modeling)**
*Objective: Architect the data models and interfaces for the grand vision features before implementation.*

*   **Step 3.1: Design the Custom Strategy Model.**
    *   **Action:** Design the JSON structure that will represent a user's custom strategy. This will define the "blocks" for the drag-and-drop UI (e.g., `condition`, `action`, `operand`).
*   **Step 3.2: Design the Simulation Model Interface.**
    *   **Action:** Create an `ISimulationGenerator` interface that abstracts the process of generating price paths. Create concrete implementations: `HestonGenerator`, `MarkovGenerator`, `BootstrapGenerator`. Refactor `MonteCarloSimulator` to use this interface.

### **Phase 4: Implement the Vision (The Frontend & New Features)**
*Objective: Build the Angular frontend and implement the advanced features designed in Phase 3.*

*   **Step 4.1: Build the Angular Frontend.**
    *   **Action:** Begin development of the `Icarus.Web` Angular application. Implement services to communicate with the `Icarus.Api`.
*   **Step 4.2: Implement the Rules Engine.**
    *   **Action:** Build the C# service that can parse the custom strategy JSON and execute it during a simulation.
*   **Step 4.3: Build the Visual Strategy Builder UI.**
    *   **Action:** Implement the "crown jewel" drag-and-drop interface in Angular.

---

## **Part 5: The LLM Prompt Arsenal**

Here are the precise prompts to execute the critical first steps of **Phase 1**.

### **Prompt 1: Create the SimulationRequest DTO**

```text
As an expert C# architect, I need to create a Data Transfer Object (DTO) to formalize the input for my financial simulation engine. This DTO will act as the public contract for my library.

Create a new C# record named `SimulationRequest` inside the `InvestmentAnalysisLibrary` project, in a new folder called `DTOs`. This record should be immutable and contain all the necessary parameters for a complete simulation run, logically grouped.

Here is the required structure:
- **Portfolio Composition:** A dictionary for selected financial indices and their parameters. Use the existing `HestonParametersWithRelativeWeight` class for the dictionary value.
- **Core Simulation Parameters:** Number of iterations.
- **Strategy Selection:** A set of strings for active strategy names.
- **Financial Goals & Scenarios:** Booleans and values for testing long-term growth, time to reach goals, and market dips.
- **Savings Parameters:** A `SavingsStruct` object.
- **Retirement Simulation:** A boolean to activate it and a `RetirementParameters` object.
- **Advanced Simulation Constraints:** Booleans and values for min/max return and volatility.

The final file should be located at `InvestmentAnalysisLibrary/DTOs/SimulationRequest.cs`. The record should be in the `InvestmentAnalysisLibrary.DTOs` namespace. Please provide the complete, well-documented C# code for this file.