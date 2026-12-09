================================================================================
CAMPUS CAFE ORDERING SYSTEM - CHECKPOINT 2 (COMPLETE BASELINE SYSTEM)
================================================================================

1. GROUP & MEMBER DETAILS
-------------------------
Group ID:          G## (Replace ## with your assigned group number before submission)
Representative ID: 32301002541 (Abdulrahman Najm Gudron-Agha)

Team Members:
- Abdulrahman Najm Gudron-Agha (32301002541) - Representative
- Omar Ahmad Alahmer           (32501002007)
- Ehab Ayman Alzaatreh         (32301002083)
- Saud Gheith Awamleh          (32401002006)

2. ENVIRONMENT & COMPILER SETTINGS
----------------------------------
Platform:              https://dotnetfiddle.net/
Language:              C#
Project Type:          Console
Compiler Option:       .NET 8 (Update this line if another .NET version is selected)
External NuGet Packages: None (Standard .NET libraries only)

3. HOW TO RUN
-------------
1. Open https://dotnetfiddle.net/ in a web browser.
2. Select Language: "C#", Project Type: "Console", and Compiler: ".NET 8".
3. Replace the entire default editor code with the contents of Program.cs.
4. Click the "Run" button at the top of the screen.
5. Observe the deterministic console output (no keyboard input required):
   - Demonstration 1 prints the Detailed Receipt for a Regular Order (No Discount:
     Subtotal 12.50, Discount 0.00, Final Total 12.50).
   - Demonstration 2 prints the Detailed Receipt for a Student Order (Student Discount:
     Subtotal 12.50, Discount 1.25, Final Total 11.25).
   - The automated test suite runs all 25 Checkpoint 2 checks (T01-T17, T19, and
     EXTRA-1 direct policy verification) and prints PASS/FAIL results with a final
     summary count: "Test Summary: 25 Passed, 0 Failed (Total: 25)".

4. COMPLETED REQUIREMENTS (CHECKPOINT 2)
----------------------------------------
- Logical Component Separation & Constructor Injection:
  * Maintained strict component boundaries via IProductCatalogue, IPricingPolicy,
    and IReceiptFormatter, with concrete instances assembled exclusively in
    Program.Main (Composition Root) and injected into OrderService.
- In-Memory Catalogue & Immutable Data Models:
  * InMemoryCatalogue provides case-sensitive lookup for P01 (Coffee, 2.50),
    P02 (Sandwich, 5.00), P03 (Juice, 3.00), and P04 (Cookie, 1.25).
  * Immutable data transfer and summary classes (Product, OrderLine, CalculatedLine,
    OrderSummary) prevent receipt formatters from mutating totals.
- Baseline Pricing Policies & Rounding Rules:
  * Implemented NoDiscount (0% off) and StudentDiscount (10% off unrounded), both
    rejecting negative subtotals with ArgumentOutOfRangeException and returning 0m
    for zero subtotals.
  * OrderService validates policy postconditions (0 <= rawPayable <= subtotal) and
    applies single-step rounding via Math.Round(value, 2, MidpointRounding.AwayFromZero).
- Comprehensive Boundary Validation & Fault Guards:
  * Enforced rejection of null order lists, empty orders, >4 lines, null lines,
    null/blank/unknown/wrong-case product IDs, duplicate product IDs, quantities
    outside 1-10, null constructor dependencies, and out-of-range policy outputs.
- Detailed Receipt Formatting:
  * DetailedReceiptFormatter outputs all line items, unit prices, line totals,
    policy name, subtotal, discount amount, and final total formatted to two
    decimal places using CultureInfo.InvariantCulture.
- Automated Verification Suite (25 Checks):
  * Implemented headless automated tests covering T01-T17 (including separate subcases
    T12-a..d, T15-a..c, and T16-a..b), T19 (detailed receipt assertions), and
    EXTRA-1 (direct positive-subtotal policy verification independent of OrderService).
- Progress Report (Progress.pdf):
  * Documented updated dependency diagram, interface contracts, requirement-to-test
    mapping, four-row quality evidence matrix, seeded defect before/after evidence,
    checkpoint 1 review actions, and peer-review contribution table.

5. KNOWN LIMITATIONS & ITEMS DEFERRED TO CHECKPOINT 3
-----------------------------------------------------
- EmployeeDiscount (20% off): Intentionally deferred to Checkpoint 3 to verify
  modifiability with zero extension-driven edits to OrderService.
- CompactReceiptFormatter: Intentionally deferred to Checkpoint 3 to demonstrate
  extensible receipt formatting via IReceiptFormatter.
- Automated Tests T18 & T20: Deferred to Checkpoint 3 as they test EmployeeDiscount
  and CompactReceiptFormatter respectively, alongside a second custom risk test.
- Scope Boundaries: In-memory data and deterministic scenarios are used per
  specification; interactive input, file/database persistence, and concurrency are
  outside project scope.
================================================================================