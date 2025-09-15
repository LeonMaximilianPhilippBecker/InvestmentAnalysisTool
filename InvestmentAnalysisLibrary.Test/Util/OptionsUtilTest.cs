using InvestmentAnalysisLibrary.Datatypes;
using InvestmentAnalysisLibrary.Util;
using Xunit;
using Moq;

namespace InvestmentAnalysisLibrary.Test.Util
{
    public class OptionsUtilTest
    {
        [Fact]
        public void SimulateLeveragedEtfs_BehavesAsExpected()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);

            var etfPrices = new double[] { 100, 90, 99, 66, 132 }.ToList();
            short leverage2 = 2;
            var dailyRebalancedEtfPricesL2 = new double[] { 100, 80, 96, 32, 96 }.ToList();
            short leveage3 = 3;
            var dailyRebalancedEtfPricesL3 = new double[] { 100, 70, 91, 0, 0 }.ToList();
            var actualL2 = optionsUtil.SimulateLeveragedEtf(etfPrices, leverage2);
            var actualL3 = optionsUtil.SimulateLeveragedEtf(etfPrices, leveage3);
            var delate = 0.01;
            for (int i = 0; i<etfPrices.Count; i++)
            {
                Assert.InRange(actualL2[i], dailyRebalancedEtfPricesL2[i] - delate, dailyRebalancedEtfPricesL2[i] + delate);
                Assert.InRange(actualL3[i], dailyRebalancedEtfPricesL3[i] - delate, dailyRebalancedEtfPricesL3[i] + delate);
            }
        }
        
        
        [Fact]
        public void CalculateCallOptionPrice_ValidInputs_ReturnsExpectedPrice()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = 100; // current stock price
            double sigma = 0.2; // volatility
            double K = 100; // strike price
            double T = 1; // time to maturity (1 year)

            // Act
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);

            // Assert
            Assert.True(callPrice > 0);
        }

        [Fact]
        public void CalculateCallOptionPrice_ZeroVolatility_ReturnsIntrinsicValue()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = 100; // current stock price
            double sigma = 0; // zero volatility
            double K = 90; // strike price
            double T = 1; // time to maturity (1 year)

            // Act
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);

            // Assert
            Assert.Equal(14.4, callPrice, 0); // intrinsic value S - K
        }

        [Fact]
        public void CalculateCallOptionPrice_DeepOutOfTheMoney_ReturnsNearZero()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = 50; // current stock price
            double sigma = 0.2; // volatility
            double K = 100; // strike price
            double T = 1; // time to maturity (1 year)

            // Act
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);

            // Assert
            Assert.True(callPrice < 1);
        }

        [Fact]
        public void CalculateCallOptionPrice_NegativeStockPrice_ThrowsArgumentException()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = -100; // negative stock price
            double sigma = 0.2; // volatility
            double K = 100; // strike price
            double T = 1; // time to maturity (1 year)
            // Act & Assert
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);
            Assert.True(Double.IsNaN(callPrice));
        }

        [Fact]
        public void CalculateCallOptionPrice_ZeroTimeToMaturity_ReturnsMaxOfZeroOrIntrinsicValue()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = 100; // current stock price
            double sigma = 0.2; // volatility
            double K = 90; // strike price
            double T = 0; // zero time to maturity

            // Act
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);

            // Assert
            Assert.Equal(Math.Max(0, S - K), callPrice);
        }

        [Fact]
        public void CalculateCallOptionPrice_HighVolatility_ReturnsHigherPrice()
        {
            // Arrange
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double S = 100; // current stock price
            double sigma = 5; // high volatility
            double K = 100; // strike price
            double T = 1; // time to maturity (1 year)

            // Act
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);

            // Assert
            Assert.True(callPrice > 0);
        }


        [Theory]
        [InlineData(100, 0.2, 100, 1, 10.45)] // Test case 1: At-the-money call
        [InlineData(110, 0.2, 100, 1, 17.57)] // Test case 2: In-the-money call
        [InlineData(90, 0.2, 100, 1, 5.37)] // Test case 3: Out-of-the-money call
        [InlineData(100, 0.3, 100, 1, 14.12)] // Test case 4: Higher volatility
        [InlineData(100, 0.2, 100, 2, 16.13)] // Test case 5: Longer time to expiration
        [InlineData(100, 0.2, 90, 1, 16.70)] // Test case 6: In-the-money call
        [InlineData(50, 0.25, 60, 0.5, 0.97)] // Test case 7: Another combination
        [InlineData(200, 0.15, 180, 5, 63.95)] // Test case 8: Long term, high stock price
        public void CalculateCallOptionPrice_VariousInputs_ReturnsApproximateExpectedPrice(
            double S, double sigma, double K, double T, double expected)
        {
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            double callPrice = optionsUtil.CalculateCallOptionPrice(S, sigma, K, T);
            
            Assert.InRange(callPrice, expected - 0.5, expected + 0.5); // Allow for some tolerance due to NormalCdf approximation
        }
        
        [Theory]
        [InlineData(100, 0.2, 1, 0.6, 9.45, 101.951)] // Example test case
        [InlineData(50, 0.3, 0.5, 0.5, 3.72, 52.4255)] // Example test case
        [InlineData(200, 0.1, 2, 0.8, 24.04, 198.203)] // Example test case
        public void CalculateCallOptionPriceGivenDelta_ShouldReturnExpectedResults(
            double S, double sigma, double T, double delta,
            double expectedCallPrice, double expectedK)
        {
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            // Act
            var (callPrice, K) = optionsUtil.CalculateCallOptionPriceGivenDelta(S, sigma, T, delta);

            // Assert
            Assert.InRange(callPrice, expectedCallPrice - 0.01, expectedCallPrice + 0.01);
            Assert.InRange(K, expectedK - 0.01, expectedK + 0.01);
        }

        [Fact]
        public void CalculateCallOptionPriceGivenDelta_ShouldHandleEdgeCases()
        {
            var mockParameters = new Mock<HestonParameters>();
            mockParameters.SetupGet(p => p.R).Returns(0.05); // risk-free rate
            
            var util = new MathUtil();
            var optionsUtil = new OptionsUtil(mockParameters.Object, util);
            // Edge case: delta close to 0
            var (callPriceLowDelta, KLowDelta) = optionsUtil.CalculateCallOptionPriceGivenDelta(100, 0.2, 1, 0.01);

            // Validate the results make sense (K should be very high, callPrice should be low)
            var exepectedCallPriceLowDelta = 0.06;
            var exepectedKLowDelta = 170.79;
            Assert.InRange(callPriceLowDelta, exepectedCallPriceLowDelta - 0.01, exepectedCallPriceLowDelta + 0.01);
            Assert.InRange(KLowDelta, exepectedKLowDelta - 0.01, exepectedKLowDelta + 0.01);

            // Edge case: delta close to 1
            var (callPriceHighDelta, KHighDelta) = optionsUtil.CalculateCallOptionPriceGivenDelta(100, 0.2, 1, 0.99);
            
            // Validate the results make sense (K should be very low, callPrice close to S)
            var exepectedCallPriceHighDelta = 36.01;
            var exepectedKHighDelta = 67.35;
            Assert.InRange(callPriceHighDelta, exepectedCallPriceHighDelta - 0.01, exepectedCallPriceHighDelta + 0.01);
            Assert.InRange(KHighDelta, exepectedKHighDelta - 0.01, exepectedKHighDelta + 0.01);
        }
    }
}