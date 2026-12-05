using System;
using UnityEngine;

namespace TheParadise.World
{
    public enum DistrictType
    {
        NeonBeachfront,
        DowntownCommercial,
        PalmHillsResidential,
        HarborDocks,
        EmeraldPark,
        CoastalHighway
    }

    [Serializable]
    public struct DistrictDefinition
    {
        public DistrictType type;
        public string displayName;
        public Color primaryBuildingColor;
        public Color accentColor;
        public float minBuildingHeight;
        public float maxBuildingHeight;
        public int buildingsPerBlock;
    }

    /// <summary>
    /// Provides default architectural palettes and density profiles for Aurelia Bay's districts.
    /// </summary>
    public static class AureliaBayDistricts
    {
        public static DistrictDefinition GetDefinition(DistrictType type)
        {
            switch (type)
            {
                case DistrictType.NeonBeachfront:
                    return new DistrictDefinition
                    {
                        type = type,
                        displayName = "Neon Beachfront",
                        primaryBuildingColor = new Color(0.95f, 0.88f, 0.80f),
                        accentColor = new Color(1.0f, 0.25f, 0.65f),
                        minBuildingHeight = 10f,
                        maxBuildingHeight = 24f,
                        buildingsPerBlock = 3
                    };

                case DistrictType.DowntownCommercial:
                    return new DistrictDefinition
                    {
                        type = type,
                        displayName = "Aurelia Downtown",
                        primaryBuildingColor = new Color(0.45f, 0.56f, 0.68f),
                        accentColor = new Color(0.15f, 0.85f, 0.95f),
                        minBuildingHeight = 26f,
                        maxBuildingHeight = 64f,
                        buildingsPerBlock = 4
                    };

                case DistrictType.PalmHillsResidential:
                    return new DistrictDefinition
                    {
                        type = type,
                        displayName = "Palm Hills",
                        primaryBuildingColor = new Color(0.92f, 0.84f, 0.72f),
                        accentColor = new Color(0.85f, 0.42f, 0.25f),
                        minBuildingHeight = 5f,
                        maxBuildingHeight = 12f,
                        buildingsPerBlock = 4
                    };

                case DistrictType.HarborDocks:
                    return new DistrictDefinition
                    {
                        type = type,
                        displayName = "Aurelia Harbor & Docks",
                        primaryBuildingColor = new Color(0.42f, 0.44f, 0.47f),
                        accentColor = new Color(0.95f, 0.62f, 0.12f),
                        minBuildingHeight = 7f,
                        maxBuildingHeight = 15f,
                        buildingsPerBlock = 2
                    };

                case DistrictType.EmeraldPark:
                    return new DistrictDefinition
                    {
                        type = type,
                        displayName = "Bayview Central Park",
                        primaryBuildingColor = new Color(0.24f, 0.56f, 0.28f),
                        accentColor = new Color(0.18f, 0.72f, 0.45f),
                        minBuildingHeight = 2f,
                        maxBuildingHeight = 4f,
                        buildingsPerBlock = 0
                    };

                default:
                    return new DistrictDefinition
                    {
                        type = DistrictType.CoastalHighway,
                        displayName = "Coastal Highway",
                        primaryBuildingColor = new Color(0.35f, 0.36f, 0.38f),
                        accentColor = new Color(1.0f, 0.82f, 0.20f),
                        minBuildingHeight = 4f,
                        maxBuildingHeight = 8f,
                        buildingsPerBlock = 1
                    };
            }
        }
    }
}
