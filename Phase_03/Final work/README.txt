================================================================================
CAMPUS CAFE ORDERING SYSTEM - CHECKPOINT 3 (EXTENSION, EVALUATION & PRESENTATION)
================================================================================

1. GROUP & MEMBER DETAILS
-------------------------
Representative ID: 32301002541 (Abdulrahman Najm Gudron-Agha)

Team Members:
- Abdulrahman Najm Gudron-Agha (32301002541) - Representative
- Ehab Ayman Alzaatreh         (32301002083)
- Omar Ahmad Alahmer           (32501002007)
- Saud Gheith Awamleh          (32401002006)

2. ENVIRONMENT & COMPILER SETTINGS
----------------------------------
Platform:              https://dotnetfiddle.net/
Language:              C#
Project Type:          Console
Compiler Option:       .NET 8 (Update this line if a different .NET version is selected)
External NuGet Packages: None (Standard .NET libraries only)

3. HOW TO RUN
-------------
1. Open https://dotnetfiddle.net/ in a web browser.
2. Ensure Language is set to "C#", Project Type to "Console", and Compiler to ".NET 8".
3. Replace the entire default editor code with the contents of Program.cs.
4. Click the "Run" button at the top of the page.
5. Observe the non-interactive console output:
   - Demonstration 1: Regular order (No Discount, Detailed receipt).
   - Demonstration 2: Student order (Student Discount, Detailed receipt).
   - Demonstration 3: Employee order (Employee Discount, Compact receipt).
   - Automated verification suite: 32 tests (T01-T20 with subcases + EXTRA-1, EXTRA-2, EXTRA-3),
     reporting PASS/FAIL per test and the final summary (32 Passed, 0 Failed).

4. COMPLETED REQUIREMENTS (CHECKPOINT 3)
----------------------------------------
- Controlled Extensions (Zero Extension-Driven Edits):
  * Added EmployeeDiscount (IPricingPolicy, 20% off, unrounded decimal return, rejects negative subtotals).
  * Added CompactReceiptFormatter (IReceiptFormatter, displays policy name, total item quantity,
    subtotal, discount, and final total without mutating OrderSummary).
  * No edits were made to OrderService, existing policies (NoDiscount, StudentDiscount),
    InMemoryCatalogue, DetailedReceiptFormatter, or any interface contracts.
- Full Verification & Regression Testing:
  * Retained and re-executed all Checkpoint 2 baseline tests and demonstrations (zero regressions).
  * Executed T01-T20 including all subcases (T12-a..f, T15-a..d, T16-a..b).
  * Added and ran extra tests:
    - EXTRA-1: Direct positive-subtotal percentage check for StudentDiscount (independent of OrderService).
    - EXTRA-2: Case-sensitive product ID rejection ("p01" throws ArgumentException).
    - EXTRA-3: Direct positive-subtotal percentage check for EmployeeDiscount (independent of OrderService).

5. IN-CLASS PRESENTATION SPEAKER PLAN (MAX 6 MINUTES TOTAL)
-----------------------------------------------------------
Speaking Order:
1. Abdulrahman Najm Gudron-Agha (32301002541)
   - Contribution: OrderService, Program.Main (Composition Root), dependency injection, single-step rounding.
   - Quality Attribute: Correctness

2. Ehab Ayman Alzaatreh (32301002083)
   - Contribution: IProductCatalogue, InMemoryCatalogue, immutable data models, case-sensitive lookup.
   - Quality Attribute: Robustness

3. Omar Ahmad Alahmer (32501002007)
   - Contribution: IPricingPolicy, NoDiscount, StudentDiscount, EmployeeDiscount extension.
   - Quality Attribute: Modifiability

4. Saud Gheith Awamleh (32401002006)
   - Contribution: IReceiptFormatter, DetailedReceiptFormatter, CompactReceiptFormatter, TestRunner suite.
   - Quality Attribute: Testability

6. KNOWN LIMITATIONS
--------------------
- In-memory catalogue and deterministic console scenarios only; no keyboard input, database,
  network calls, authentication, or persistent order history are implemented by design.
- Automated checks verify contract rules, calculations, and required text presence, not visual
  layout/alignment aesthetics across different terminal fonts or screen widths.
- Extreme decimal overflow and concurrent multi-threaded order processing are outside project scope.
================================================================================