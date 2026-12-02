using CuChiTunnelsMod.Config;
using CuChiTunnelsMod.Endings;
using CuChiTunnelsMod.Patches;
using Xunit;

namespace CuChiTunnelsMod.Tests
{
    public class SurvivalTests
    {
        [Fact]
        public void CalculateDigTime_PositiveValue_AppliesDigSpeedMultiplier()
        {
            float baseTime = 12.0f;
            float result = CuChiSurvivalPatch.CalculateDigTime(baseTime);

            Assert.Equal(baseTime / CuChiConfig.DigSpeedMultiplier, result, precision: 4);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-5f)]
        public void CalculateDigTime_NonPositiveValue_ReturnsUnchanged(float baseTime)
        {
            float result = CuChiSurvivalPatch.CalculateDigTime(baseTime);

            Assert.Equal(baseTime, result);
        }

        [Fact]
        public void CalculateOxygenRate_PositiveValue_AppliesOxygenMultiplier()
        {
            float baseRate = 0.1f;
            float result = CuChiSurvivalPatch.CalculateOxygenRate(baseRate);

            Assert.Equal(baseRate * CuChiConfig.OxygenConsumptionMultiplier, result, precision: 4);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void CalculateOxygenRate_NonPositiveValue_ReturnsUnchanged(float baseRate)
        {
            float result = CuChiSurvivalPatch.CalculateOxygenRate(baseRate);

            Assert.Equal(baseRate, result);
        }

        [Fact]
        public void CheckVictoryCondition_DefaultStub_ReturnsFalse()
        {
            Assert.False(CuChiEndingPatch.CheckVictoryCondition());
        }
    }
}
