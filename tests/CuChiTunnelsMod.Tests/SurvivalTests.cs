using CuChiTunnelsMod.Config;
using CuChiTunnelsMod.Endings;
using CuChiTunnelsMod.LocalizationPatches;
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
        public void CalculateHoangCamHeat_PositiveValue_AppliesHeatMultiplier()
        {
            float baseHeat = 4.0f;
            float result = CuChiSurvivalPatch.CalculateHoangCamHeat(baseHeat);

            Assert.Equal(baseHeat * CuChiConfig.HoangCamHeatMultiplier, result, precision: 4);
        }

        [Theory]
        [InlineData(29, 6, 150, false)]
        [InlineData(30, 5, 150, false)]
        [InlineData(30, 6, 149, false)]
        [InlineData(30, 6, 150, true)]
        [InlineData(45, 8, 300, true)]
        public void EvaluateVictoryProgress_ChecksAllCampaignThresholds(int cycles, int colonists, int dugTiles, bool expected)
        {
            Assert.Equal(expected, CuChiEndingPatch.EvaluateVictoryProgress(cycles, colonists, dugTiles));
        }

        [Fact]
        public void GetNextSoldierName_CyclesThroughDistinctVietnameseNames()
        {
            CuChiDuplicantsPatch.ResetNameRotation();

            string first = CuChiDuplicantsPatch.GetNextSoldierName();
            string second = CuChiDuplicantsPatch.GetNextSoldierName();
            string third = CuChiDuplicantsPatch.GetNextSoldierName();

            Assert.False(string.IsNullOrWhiteSpace(first));
            Assert.NotEqual(first, second);
            Assert.NotEqual(second, third);
        }
    }
}
