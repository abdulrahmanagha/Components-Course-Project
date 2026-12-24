using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CampusCafeOrderingSystem
{
    public interface IPricingPolicy
    {
        string Name { get; }
        decimal Apply(decimal subtotal);
    }

    public class NoDiscount : IPricingPolicy
    {
        public string Name
        {
            get { return "No Discount"; }
        }

        public decimal Apply(decimal subtotal)
        {
            if (subtotal < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(subtotal),
                    "Subtotal cannot be negative.");
            }

            return subtotal;
        }
    }

    public class StudentDiscount : IPricingPolicy
    {
        public string Name
        {
            get { return "Student Discount"; }
        }

        public decimal Apply(decimal subtotal)
        {
            if (subtotal < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(subtotal),
                    "Subtotal cannot be negative.");
            }

            return subtotal * 0.90m;
        }
    }

    public static class OmarPricingTests
    {
        public static void Run(ref int passed, ref int failed)
        {
            if (RunT02_ValidOrderStudentDiscount()) passed++; else failed++;

            if (RunT03_StudentDiscountHalfUpRounding()) passed++; else failed++;

            if (RunT12a_NoDiscountNegative_ThrowsArgumentException()) passed++; else failed++;
            if (RunT12b_NoDiscountZero_ReturnsZero()) passed++; else failed++;
            if (RunT12c_StudentDiscountNegative_ThrowsArgumentException()) passed++; else failed++;
            if (RunT12d_StudentDiscountZero_ReturnsZero()) passed++; else failed++;

            if (RunExtra_DirectPositiveSubtotalPolicyCheck()) passed++; else failed++;
        }

        private static bool RunT02_ValidOrderStudentDiscount()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new StudentDiscount());
                var lines = new List<OrderLine>
                {
                    new OrderLine("P02", 2),
                    new OrderLine("P01", 1)
                };

                OrderSummary summary = service.ProcessOrder(lines);

                bool ok = summary.Lines.Count == 2 &&
                          summary.Subtotal == 12.50m &&
                          summary.DiscountAmount == 1.25m &&
                          summary.FinalTotal == 11.25m &&
                          summary.PolicyName == "Student Discount";

                Console.WriteLine($"T02 (ValidOrderStudentDiscount): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T02 (ValidOrderStudentDiscount): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT03_StudentDiscountHalfUpRounding()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new StudentDiscount());
                var lines = new List<OrderLine>
                {
                    new OrderLine("P04", 1)
                };

                OrderSummary summary = service.ProcessOrder(lines);

                bool ok = summary.Subtotal == 1.25m &&
                          summary.DiscountAmount == 0.12m &&
                          summary.FinalTotal == 1.13m &&
                          summary.PolicyName == "Student Discount";

                Console.WriteLine($"T03 (StudentDiscountRounding_P04): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T03 (StudentDiscountRounding_P04): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT12a_NoDiscountNegative_ThrowsArgumentException()
        {
            try
            {
                IPricingPolicy policy = new NoDiscount();
                policy.Apply(-1m);
                Console.WriteLine("T12-a (NoDiscount_NegativeSubtotal): FAIL - Expected ArgumentException.");
                return false;
            }
            catch (ArgumentException)
            {
                Console.WriteLine("T12-a (NoDiscount_NegativeSubtotal): PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T12-a (NoDiscount_NegativeSubtotal): FAIL - Threw {ex.GetType().Name}.");
                return false;
            }
        }

        private static bool RunT12b_NoDiscountZero_ReturnsZero()
        {
            try
            {
                IPricingPolicy policy = new NoDiscount();
                decimal result = policy.Apply(0m);
                bool ok = result == 0m;
                Console.WriteLine($"T12-b (NoDiscount_ZeroSubtotal): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T12-b (NoDiscount_ZeroSubtotal): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT12c_StudentDiscountNegative_ThrowsArgumentException()
        {
            try
            {
                IPricingPolicy policy = new StudentDiscount();
                policy.Apply(-1m);
                Console.WriteLine("T12-c (StudentDiscount_NegativeSubtotal): FAIL - Expected ArgumentException.");
                return false;
            }
            catch (ArgumentException)
            {
                Console.WriteLine("T12-c (StudentDiscount_NegativeSubtotal): PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T12-c (StudentDiscount_NegativeSubtotal): FAIL - Threw {ex.GetType().Name}.");
                return false;
            }
        }

        private static bool RunT12d_StudentDiscountZero_ReturnsZero()
        {
            try
            {
                IPricingPolicy policy = new StudentDiscount();
                decimal result = policy.Apply(0m);
                bool ok = result == 0m;
                Console.WriteLine($"T12-d (StudentDiscount_ZeroSubtotal): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T12-d (StudentDiscount_ZeroSubtotal): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunExtra_DirectPositiveSubtotalPolicyCheck()
        {
            try
            {
                IPricingPolicy student = new StudentDiscount();
                decimal direct100 = student.Apply(100.00m);
                decimal unrounded = student.Apply(1.25m);

                bool ok = direct100 == 90.00m &&
                          unrounded == 1.125m &&
                          student.Name == "Student Discount";

                Console.WriteLine($"EXTRA-1 (DirectPositiveSubtotal_StudentDiscount): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXTRA-1 (DirectPositiveSubtotal_StudentDiscount): FAIL - {ex.Message}");
                return false;
            }
        }
    }

    // =========================================================================
    // PART 2: ABDULRAHMAN NAJM GUDRON-AGHA (32301002541) — UNCHANGED FROM CHECKPOINT 2
    // - Product Catalogue Contract, InMemoryCatalogue & Immutable Data Models
    // - Receipt Formatter Contract & DetailedReceiptFormatter
    // - Core OrderService (Validation, Calculation, Policy Guards, Rounding)
    // =========================================================================

    public interface IProductCatalogue
    {
        Product GetById(string productId);
    }

    public class Product
    {
        public string Id { get; }
        public string Name { get; }
        public decimal UnitPrice { get; }

        public Product(string id, string name, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product ID cannot be null or whitespace.", nameof(id));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be null or whitespace.", nameof(name));

            if (unitPrice < 0m)
                throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));

            Id = id;
            Name = name;
            UnitPrice = unitPrice;
        }
    }

    public class OrderLine
    {
        public string ProductId { get; }
        public int Quantity { get; }

        public OrderLine(string productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }

    public class CalculatedLine
    {
        public string ProductId { get; }
        public string ProductName { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public decimal LineTotal { get; }

        public CalculatedLine(string productId, string productName, int quantity, decimal unitPrice, decimal lineTotal)
        {
            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            LineTotal = lineTotal;
        }
    }

    public class OrderSummary
    {
        public IReadOnlyList<CalculatedLine> Lines { get; }
        public string PolicyName { get; }
        public decimal Subtotal { get; }
        public decimal DiscountAmount { get; }
        public decimal FinalTotal { get; }

        public OrderSummary(
            IReadOnlyList<CalculatedLine> lines,
            string policyName,
            decimal subtotal,
            decimal discountAmount,
            decimal finalTotal)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines), "Calculated lines cannot be null.");

            Lines = new List<CalculatedLine>(lines).AsReadOnly();
            PolicyName = policyName;
            Subtotal = subtotal;
            DiscountAmount = discountAmount;
            FinalTotal = finalTotal;
        }
    }

    public class InMemoryCatalogue : IProductCatalogue
    {
        private readonly Dictionary<string, Product> _products;

        public InMemoryCatalogue()
        {
            _products = new Dictionary<string, Product>(StringComparer.Ordinal)
            {
                { "P01", new Product("P01", "Coffee", 2.50m) },
                { "P02", new Product("P02", "Sandwich", 5.00m) },
                { "P03", new Product("P03", "Juice", 3.00m) },
                { "P04", new Product("P04", "Cookie", 1.25m) }
            };
        }

        public Product GetById(string productId)
        {
            if (productId == null)
                throw new ArgumentNullException(nameof(productId), "Product ID cannot be null.");

            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be blank or whitespace.", nameof(productId));

            if (!_products.TryGetValue(productId, out Product product))
                throw new ArgumentException($"Unknown product ID '{productId}'.", nameof(productId));

            return product;
        }
    }

    public interface IReceiptFormatter
    {
        string Format(OrderSummary summary);
    }

    public class DetailedReceiptFormatter : IReceiptFormatter
    {
        public string Format(OrderSummary summary)
        {
            if (summary == null)
                throw new ArgumentNullException(nameof(summary), "OrderSummary cannot be null.");

            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("           CAMPUS CAFE RECEIPT");
            sb.AppendLine("==========================================");

            foreach (var line in summary.Lines)
            {
                string unitPrice = line.UnitPrice.ToString("F2", CultureInfo.InvariantCulture);
                string lineTotal = line.LineTotal.ToString("F2", CultureInfo.InvariantCulture);
                sb.AppendLine($"{line.ProductName} ({line.ProductId}) x{line.Quantity} @ {unitPrice} = {lineTotal}");
            }

            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Subtotal:       {summary.Subtotal.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Pricing Policy: {summary.PolicyName}");
            sb.AppendLine($"Discount:       {summary.DiscountAmount.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Final Total:    {summary.FinalTotal.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine("==========================================");

            return sb.ToString();
        }
    }

    public class OrderService
    {
        private const int MinLinesPerOrder = 1;
        private const int MaxLinesPerOrder = 4;
        private const int MinQuantityPerLine = 1;
        private const int MaxQuantityPerLine = 10;

        private readonly IProductCatalogue _catalogue;
        private readonly IPricingPolicy _pricingPolicy;

        public OrderService(IProductCatalogue catalogue, IPricingPolicy pricingPolicy)
        {
            _catalogue = catalogue ?? throw new ArgumentNullException(nameof(catalogue), "Product catalogue cannot be null.");
            _pricingPolicy = pricingPolicy ?? throw new ArgumentNullException(nameof(pricingPolicy), "Pricing policy cannot be null.");
        }

        public OrderSummary ProcessOrder(IReadOnlyList<OrderLine> lines)
        {
            ValidateOrderLines(lines);

            var calculatedLines = new List<CalculatedLine>(lines.Count);
            decimal subtotal = 0m;

            foreach (OrderLine line in lines)
            {
                Product product = _catalogue.GetById(line.ProductId);
                if (product == null)
                {
                    throw new ArgumentException(
                        $"Product with ID '{line.ProductId}' was not found in the catalogue.",
                        nameof(lines));
                }

                decimal lineTotal = product.UnitPrice * line.Quantity;
                subtotal += lineTotal;

                calculatedLines.Add(new CalculatedLine(
                    product.Id,
                    product.Name,
                    line.Quantity,
                    product.UnitPrice,
                    lineTotal));
            }

            decimal rawPayable = _pricingPolicy.Apply(subtotal);

            if (rawPayable < 0m || rawPayable > subtotal)
            {
                throw new InvalidOperationException(
                    $"Pricing policy '{_pricingPolicy.Name}' returned an invalid payable amount ({rawPayable}). " +
                    $"Expected a value between 0 and {subtotal}.");
            }

            decimal finalTotal = Math.Round(rawPayable, 2, MidpointRounding.AwayFromZero);
            decimal discountAmount = subtotal - finalTotal;

            return new OrderSummary(
                calculatedLines.AsReadOnly(),
                _pricingPolicy.Name,
                subtotal,
                discountAmount,
                finalTotal);
        }

        private static void ValidateOrderLines(IReadOnlyList<OrderLine> lines)
        {
            if (lines == null)
                throw new ArgumentNullException(nameof(lines), "Order lines collection cannot be null.");

            if (lines.Count < MinLinesPerOrder)
                throw new ArgumentException("Order must contain at least one product line.", nameof(lines));

            if (lines.Count > MaxLinesPerOrder)
                throw new ArgumentException($"Order cannot exceed {MaxLinesPerOrder} product lines.", nameof(lines));

            var seenProductIds = new HashSet<string>(StringComparer.Ordinal);

            foreach (OrderLine line in lines)
            {
                if (line == null)
                    throw new ArgumentException("Order cannot contain a null order line.", nameof(lines));

                if (string.IsNullOrWhiteSpace(line.ProductId))
                    throw new ArgumentException("Product ID cannot be null, empty, or whitespace.", nameof(lines));

                if (line.Quantity < MinQuantityPerLine || line.Quantity > MaxQuantityPerLine)
                {
                    throw new ArgumentException(
                        $"Quantity for product '{line.ProductId}' must be between {MinQuantityPerLine} and {MaxQuantityPerLine}.",
                        nameof(lines));
                }

                if (!seenProductIds.Add(line.ProductId))
                {
                    throw new ArgumentException(
                        $"Duplicate product ID '{line.ProductId}' is not permitted within the same order.",
                        nameof(lines));
                }
            }
        }
    }

    // =========================================================================
    // PART 3: CHECKPOINT 3 CONTROLLED EXTENSIONS (NEW CLASSES ONLY)
    // - Zero edits to OrderService, existing policies, catalogue, or interfaces
    // =========================================================================

    public class EmployeeDiscount : IPricingPolicy
    {
        public string Name
        {
            get { return "Employee Discount"; }
        }

        public decimal Apply(decimal subtotal)
        {
            if (subtotal < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(subtotal),
                    "Subtotal cannot be negative.");
            }

            return subtotal * 0.80m;
        }
    }

    public class CompactReceiptFormatter : IReceiptFormatter
    {
        public string Format(OrderSummary summary)
        {
            if (summary == null)
                throw new ArgumentNullException(nameof(summary), "OrderSummary cannot be null.");

            int totalQuantity = 0;
            foreach (var line in summary.Lines)
            {
                totalQuantity += line.Quantity;
            }

            var sb = new StringBuilder();
            sb.AppendLine("------------------------------------------");
            sb.AppendLine("      CAMPUS CAFE - COMPACT RECEIPT");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Pricing Policy: {summary.PolicyName}");
            sb.AppendLine($"Total Items:    {totalQuantity}");
            sb.AppendLine($"Subtotal:       {summary.Subtotal.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Discount:       {summary.DiscountAmount.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine($"Final Total:    {summary.FinalTotal.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.AppendLine("------------------------------------------");

            return sb.ToString();
        }
    }

    // Controlled fault-injection stubs used exclusively by T13 and T14
    internal class NegativePayableStubPolicy : IPricingPolicy
    {
        public string Name => "Faulty Negative Stub";
        public decimal Apply(decimal subtotal) => -0.01m;
    }

    internal class OverSubtotalStubPolicy : IPricingPolicy
    {
        public string Name => "Faulty Over-Subtotal Stub";
        public decimal Apply(decimal subtotal) => subtotal + 0.01m;
    }

    public static class TestRunner
    {
        public static void RunAllTests()
        {
            int passed = 0;
            int failed = 0;

            Console.WriteLine("--- Automated Verification Tests (Checkpoint 3) ---");

            // Baseline & Calculation Tests (T01, T17)
            if (RunT01_ValidOrderNoDiscount()) passed++; else failed++;

            // Omar's Pricing & Rounding Tests (T02, T03, T12-a..d, EXTRA-1)
            OmarPricingTests.Run(ref passed, ref failed);

            // Checkpoint 3 EmployeeDiscount Subcases (T12-e, T12-f, EXTRA-3)
            if (RunT12e_EmployeeDiscountNegative_ThrowsArgumentException()) passed++; else failed++;
            if (RunT12f_EmployeeDiscountZero_ReturnsZero()) passed++; else failed++;
            if (RunExtra3_DirectPositiveSubtotalEmployeeDiscountCheck()) passed++; else failed++;

            // Validation & Robustness Tests (T04-T11, T13-T16)
            if (RunT04_EmptyOrder_ThrowsArgumentException()) passed++; else failed++;
            if (RunT05_UnknownProductId_ThrowsArgumentException()) passed++; else failed++;
            if (RunT06_ZeroQuantity_ThrowsArgumentException()) passed++; else failed++;
            if (RunT07_NegativeQuantity_ThrowsArgumentException()) passed++; else failed++;
            if (RunT08_QuantityAboveTen_ThrowsArgumentException()) passed++; else failed++;
            if (RunT09_DuplicateProductId_ThrowsArgumentException()) passed++; else failed++;
            if (RunT10_BlankProductId_ThrowsArgumentException()) passed++; else failed++;
            if (RunT11_NullOrderList_ThrowsArgumentException()) passed++; else failed++;
            if (RunT13_StubNegativePayable_ThrowsInvalidOperationException()) passed++; else failed++;
            if (RunT14_StubOverSubtotal_ThrowsInvalidOperationException()) passed++; else failed++;

            // T15 Subcases (all implementations present at Checkpoint 3)
            if (RunT15a_NullCatalogue_ThrowsArgumentNullException()) passed++; else failed++;
            if (RunT15b_NullPolicy_ThrowsArgumentNullException()) passed++; else failed++;
            if (RunT15c_NullSummaryInDetailedFormatter_ThrowsArgumentNullException()) passed++; else failed++;
            if (RunT15d_NullSummaryInCompactFormatter_ThrowsArgumentNullException()) passed++; else failed++;

            // T16 Subcases (reported separately)
            if (RunT16a_FiveLinesOrder_ThrowsArgumentException()) passed++; else failed++;
            if (RunT16b_OrderWithNullLine_ThrowsArgumentException()) passed++; else failed++;

            // Boundary Quantity, Extension & Receipt Assertion Tests (T17, T18, T19, T20)
            if (RunT17_MaxQuantityTen_Accepted()) passed++; else failed++;
            if (RunT18_ValidOrderEmployeeDiscount()) passed++; else failed++;
            if (RunT19_DetailedReceiptForT02_ContainsAllRequiredFields()) passed++; else failed++;
            if (RunT20_CompactReceiptForT18_ContainsAllRequiredFieldsAndPreservesSummary()) passed++; else failed++;

            // Additional Risk Test (EXTRA-2: Case-sensitive product ID enforcement)
            if (RunExtra2_CaseSensitiveProductId_ThrowsArgumentException()) passed++; else failed++;

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine($"Test Summary: {passed} Passed, {failed} Failed (Total: {passed + failed})");
        }

        private static bool RunT01_ValidOrderNoDiscount()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                var lines = new List<OrderLine>
                {
                    new OrderLine("P02", 2),
                    new OrderLine("P01", 1)
                };

                OrderSummary summary = service.ProcessOrder(lines);

                bool ok = summary.Lines.Count == 2 &&
                          summary.Subtotal == 12.50m &&
                          summary.DiscountAmount == 0.00m &&
                          summary.FinalTotal == 12.50m &&
                          summary.PolicyName == "No Discount";

                Console.WriteLine($"T01 (ValidOrderNoDiscount): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T01 (ValidOrderNoDiscount): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT12e_EmployeeDiscountNegative_ThrowsArgumentException()
        {
            return ExpectArgumentException("T12-e (EmployeeDiscount_NegativeSubtotal)", () =>
            {
                IPricingPolicy policy = new EmployeeDiscount();
                policy.Apply(-1m);
            });
        }

        private static bool RunT12f_EmployeeDiscountZero_ReturnsZero()
        {
            try
            {
                IPricingPolicy policy = new EmployeeDiscount();
                decimal result = policy.Apply(0m);
                bool ok = result == 0m;
                Console.WriteLine($"T12-f (EmployeeDiscount_ZeroSubtotal): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T12-f (EmployeeDiscount_ZeroSubtotal): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunExtra3_DirectPositiveSubtotalEmployeeDiscountCheck()
        {
            try
            {
                IPricingPolicy employee = new EmployeeDiscount();
                decimal direct100 = employee.Apply(100.00m);
                decimal direct1250 = employee.Apply(12.50m);

                bool ok = direct100 == 80.00m &&
                          direct1250 == 10.000m &&
                          employee.Name == "Employee Discount";

                Console.WriteLine($"EXTRA-3 (DirectPositiveSubtotal_EmployeeDiscount): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXTRA-3 (DirectPositiveSubtotal_EmployeeDiscount): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT04_EmptyOrder_ThrowsArgumentException()
        {
            return ExpectArgumentException("T04 (EmptyOrder)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine>());
            });
        }

        private static bool RunT05_UnknownProductId_ThrowsArgumentException()
        {
            return ExpectArgumentException("T05 (UnknownProductId_P99)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P99", 1) });
            });
        }

        private static bool RunT06_ZeroQuantity_ThrowsArgumentException()
        {
            return ExpectArgumentException("T06 (ZeroQuantity)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P01", 0) });
            });
        }

        private static bool RunT07_NegativeQuantity_ThrowsArgumentException()
        {
            return ExpectArgumentException("T07 (NegativeQuantity)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P01", -1) });
            });
        }

        private static bool RunT08_QuantityAboveTen_ThrowsArgumentException()
        {
            return ExpectArgumentException("T08 (QuantityAboveTen_11)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P01", 11) });
            });
        }

        private static bool RunT09_DuplicateProductId_ThrowsArgumentException()
        {
            return ExpectArgumentException("T09 (DuplicateProductId_P01)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P01", 1),
                    new OrderLine("P01", 2)
                });
            });
        }

        private static bool RunT10_BlankProductId_ThrowsArgumentException()
        {
            return ExpectArgumentException("T10 (BlankOrWhitespaceProductId)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("   ", 1) });
            });
        }

        private static bool RunT11_NullOrderList_ThrowsArgumentException()
        {
            return ExpectArgumentException("T11 (NullOrderList)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(null);
            });
        }

        private static bool RunT13_StubNegativePayable_ThrowsInvalidOperationException()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new NegativePayableStubPolicy());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P01", 1) });
                Console.WriteLine("T13 (StubNegativePayable): FAIL - Expected InvalidOperationException.");
                return false;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("T13 (StubNegativePayable): PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T13 (StubNegativePayable): FAIL - Threw {ex.GetType().Name}.");
                return false;
            }
        }

        private static bool RunT14_StubOverSubtotal_ThrowsInvalidOperationException()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new OverSubtotalStubPolicy());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("P01", 1) });
                Console.WriteLine("T14 (StubOverSubtotal): FAIL - Expected InvalidOperationException.");
                return false;
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("T14 (StubOverSubtotal): PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T14 (StubOverSubtotal): FAIL - Threw {ex.GetType().Name}.");
                return false;
            }
        }

        private static bool RunT15a_NullCatalogue_ThrowsArgumentNullException()
        {
            return ExpectArgumentNullException("T15-a (NullCatalogueInOrderService)", () =>
            {
                var _ = new OrderService(null, new NoDiscount());
            });
        }

        private static bool RunT15b_NullPolicy_ThrowsArgumentNullException()
        {
            return ExpectArgumentNullException("T15-b (NullPolicyInOrderService)", () =>
            {
                var _ = new OrderService(new InMemoryCatalogue(), null);
            });
        }

        private static bool RunT15c_NullSummaryInDetailedFormatter_ThrowsArgumentNullException()
        {
            return ExpectArgumentNullException("T15-c (NullSummaryInDetailedFormatter)", () =>
            {
                IReceiptFormatter formatter = new DetailedReceiptFormatter();
                formatter.Format(null);
            });
        }

        private static bool RunT15d_NullSummaryInCompactFormatter_ThrowsArgumentNullException()
        {
            return ExpectArgumentNullException("T15-d (NullSummaryInCompactFormatter)", () =>
            {
                IReceiptFormatter formatter = new CompactReceiptFormatter();
                formatter.Format(null);
            });
        }

        private static bool RunT16a_FiveLinesOrder_ThrowsArgumentException()
        {
            return ExpectArgumentException("T16-a (FiveLinesExceedsMax)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P01", 1),
                    new OrderLine("P02", 1),
                    new OrderLine("P03", 1),
                    new OrderLine("P04", 1),
                    new OrderLine("P01", 1)
                });
            });
        }

        private static bool RunT16b_OrderWithNullLine_ThrowsArgumentException()
        {
            return ExpectArgumentException("T16-b (OrderContainingNullLine)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P01", 1),
                    null
                });
            });
        }

        private static bool RunT17_MaxQuantityTen_Accepted()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                OrderSummary summary = service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P01", 10)
                });

                bool ok = summary.Lines.Count == 1 &&
                          summary.Lines[0].Quantity == 10 &&
                          summary.Subtotal == 25.00m &&
                          summary.DiscountAmount == 0.00m &&
                          summary.FinalTotal == 25.00m;

                Console.WriteLine($"T17 (MaxQuantityTen_P01): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T17 (MaxQuantityTen_P01): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT18_ValidOrderEmployeeDiscount()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new EmployeeDiscount());
                var lines = new List<OrderLine>
                {
                    new OrderLine("P02", 2),
                    new OrderLine("P01", 1)
                };

                OrderSummary summary = service.ProcessOrder(lines);

                bool ok = summary.Lines.Count == 2 &&
                          summary.Subtotal == 12.50m &&
                          summary.DiscountAmount == 2.50m &&
                          summary.FinalTotal == 10.00m &&
                          summary.PolicyName == "Employee Discount";

                Console.WriteLine($"T18 (ValidOrderEmployeeDiscount): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T18 (ValidOrderEmployeeDiscount): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT19_DetailedReceiptForT02_ContainsAllRequiredFields()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new StudentDiscount());
                IReceiptFormatter formatter = new DetailedReceiptFormatter();

                OrderSummary summary = service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P02", 2),
                    new OrderLine("P01", 1)
                });

                string receipt = formatter.Format(summary);

                bool ok = receipt.Contains("Sandwich") &&
                          receipt.Contains("P02") &&
                          receipt.Contains("x2") &&
                          receipt.Contains("5.00") &&
                          receipt.Contains("10.00") &&
                          receipt.Contains("Coffee") &&
                          receipt.Contains("P01") &&
                          receipt.Contains("x1") &&
                          receipt.Contains("2.50") &&
                          receipt.Contains("Student Discount") &&
                          receipt.Contains("12.50") &&
                          receipt.Contains("1.25") &&
                          receipt.Contains("11.25") &&
                          summary.FinalTotal == 11.25m;

                Console.WriteLine($"T19 (DetailedReceipt_T02): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T19 (DetailedReceipt_T02): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunT20_CompactReceiptForT18_ContainsAllRequiredFieldsAndPreservesSummary()
        {
            try
            {
                var service = new OrderService(new InMemoryCatalogue(), new EmployeeDiscount());
                IReceiptFormatter formatter = new CompactReceiptFormatter();

                OrderSummary summary = service.ProcessOrder(new List<OrderLine>
                {
                    new OrderLine("P02", 2),
                    new OrderLine("P01", 1)
                });

                string receipt = formatter.Format(summary);

                bool ok = receipt.Contains("Employee Discount") &&
                          receipt.Contains("3") &&
                          receipt.Contains("12.50") &&
                          receipt.Contains("2.50") &&
                          receipt.Contains("10.00") &&
                          summary.PolicyName == "Employee Discount" &&
                          summary.Lines.Count == 2 &&
                          summary.Subtotal == 12.50m &&
                          summary.DiscountAmount == 2.50m &&
                          summary.FinalTotal == 10.00m;

                Console.WriteLine($"T20 (CompactReceipt_T18): {(ok ? "PASS" : "FAIL")}");
                return ok;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"T20 (CompactReceipt_T18): FAIL - {ex.Message}");
                return false;
            }
        }

        private static bool RunExtra2_CaseSensitiveProductId_ThrowsArgumentException()
        {
            return ExpectArgumentException("EXTRA-2 (CaseSensitiveProductId_p01)", () =>
            {
                var service = new OrderService(new InMemoryCatalogue(), new NoDiscount());
                service.ProcessOrder(new List<OrderLine> { new OrderLine("p01", 1) });
            });
        }

        private static bool ExpectArgumentException(string label, Action action)
        {
            try
            {
                action();
                Console.WriteLine($"{label}: FAIL - Expected ArgumentException was not thrown.");
                return false;
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"{label}: PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{label}: FAIL - Threw {ex.GetType().Name} instead of ArgumentException.");
                return false;
            }
        }

        private static bool ExpectArgumentNullException(string label, Action action)
        {
            try
            {
                action();
                Console.WriteLine($"{label}: FAIL - Expected ArgumentNullException was not thrown.");
                return false;
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine($"{label}: PASS");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{label}: FAIL - Threw {ex.GetType().Name} instead of ArgumentNullException.");
                return false;
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("______________________________________________________________________\n");
            Console.WriteLine("\t  Campus Cafe Ordering System (Checkpoint 3 Final) ");
            Console.WriteLine("______________________________________________________________________\n");

            IProductCatalogue catalogue = new InMemoryCatalogue();
            IReceiptFormatter detailedFormatter = new DetailedReceiptFormatter();
            IReceiptFormatter compactFormatter = new CompactReceiptFormatter();

            var sampleOrder = new List<OrderLine>
            {
                new OrderLine("P02", 2),
                new OrderLine("P01", 1)
            };

            Console.WriteLine("--- Demonstration 1: Regular Order (No Discount, Detailed) ---");
            try
            {
                var regularService = new OrderService(catalogue, new NoDiscount());
                OrderSummary regularSummary = regularService.ProcessOrder(sampleOrder);
                Console.WriteLine(detailedFormatter.Format(regularSummary));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Regular order failed: {ex.Message}");
            }

            Console.WriteLine("--- Demonstration 2: Student Order (Student Discount, Detailed) ---");
            try
            {
                var studentService = new OrderService(catalogue, new StudentDiscount());
                OrderSummary studentSummary = studentService.ProcessOrder(sampleOrder);
                Console.WriteLine(detailedFormatter.Format(studentSummary));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Student order failed: {ex.Message}");
            }

            Console.WriteLine("--- Demonstration 3: Employee Order (Employee Discount, Compact) ---");
            try
            {
                var employeeService = new OrderService(catalogue, new EmployeeDiscount());
                OrderSummary employeeSummary = employeeService.ProcessOrder(sampleOrder);
                Console.WriteLine(compactFormatter.Format(employeeSummary));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Employee order failed: {ex.Message}");
            }

            Console.WriteLine();

            TestRunner.RunAllTests();
        }
    }
}