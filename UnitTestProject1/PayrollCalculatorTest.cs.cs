using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollSystemTests
{
    [TestClass]
    public class PayrollCalculatorTest
    {
        public TestContext TestContext { get; set; }

        private PayrollCalculator calculator;

        [TestInitialize]
        public void Setup()
        {
            calculator = new PayrollCalculator();
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void GrossPay_ShouldReturnR55100_WhenHoursWorkedIs58()
        {
            double hours = 58;
            double expected = 55100.00;

            double actual = calculator.CalculateGrossPay(hours);

            TestContext.WriteLine($"Input Hours: {hours}");
            TestContext.WriteLine($"Expected Gross Pay: R{expected}");
            TestContext.WriteLine($"Actual Gross Pay: R{actual}");

            Assert.AreEqual(expected, actual, 0.01, "Gross Pay calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void UIF_ShouldReturn551_WhenGrossPayIs55100()
        {
            double grossPay = 55100.00;
            double expected = 551.00;

            double actual = calculator.CalculateUIF(grossPay);

            TestContext.WriteLine($"Gross Pay: R{grossPay}");
            TestContext.WriteLine($"Expected UIF: R{expected}");
            TestContext.WriteLine($"Actual UIF: R{actual}");

            Assert.AreEqual(expected, actual, 0.01, "UIF calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void MembershipFee_ShouldReturn7163_WhenGrossPayIs55100()
        {
            double grossPay = 55100.00;
            double expected = 7163.00;

            double actual = calculator.CalculateMembershipFee(grossPay);

            TestContext.WriteLine($"Gross Pay: R{grossPay}");
            TestContext.WriteLine($"Expected Membership Fee: R{expected}");
            TestContext.WriteLine($"Actual Membership Fee: R{actual}");

            Assert.AreEqual(expected, actual, 0.01, "Membership Fee calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void PAYE_ShouldReturn12190_88_WhenGrossIs55100AndDependentsIs2()
        {
            double grossPay = 55100.00;
            int dependents = 2;
            double expected = (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;

            double actual = calculator.CalculatePAYE(grossPay, dependents);

            TestContext.WriteLine($"Gross Pay: R{grossPay}");
            TestContext.WriteLine($"Dependents: {dependents}");
            TestContext.WriteLine($"Expected PAYE: R{expected:F2}");
            TestContext.WriteLine($"Actual PAYE: R{actual:F2}");

            Assert.AreEqual(expected, actual, 0.01, "PAYE calculation is incorrect.");
        }

        [TestMethod]
        [TestCategory("Integration Test")]
        public void NetPay_ShouldReturn35195_13_WhenAllDeductionsAreApplied()
        {
            double hours = 58;
            int dependents = 2;

            double grossPay = calculator.CalculateGrossPay(hours);
            double uif = calculator.CalculateUIF(grossPay);
            double membershipFee = calculator.CalculateMembershipFee(grossPay);
            double paye = calculator.CalculatePAYE(grossPay, dependents);

            double expected = grossPay - uif - membershipFee - paye;
            double actual = calculator.CalculateNetPay(grossPay, uif, paye, membershipFee);

            TestContext.WriteLine("Testing Net Pay with all deductions.");
            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"UIF: R{uif:F2}");
            TestContext.WriteLine($"PAYE: R{paye:F2}");
            TestContext.WriteLine($"Membership Fee: R{membershipFee:F2}");
            TestContext.WriteLine($"Expected Net Pay: R{expected:F2}");
            TestContext.WriteLine($"Actual Net Pay: R{actual:F2}");

            Assert.AreEqual(expected, actual, 0.01, "Net Pay calculation is incorrect.");
        }
    }
}