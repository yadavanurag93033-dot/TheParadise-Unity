using System;
using UnityEngine;

namespace TheParadise.Vehicles
{
    public enum VehicleArchetype
    {
        MuscleCar,
        SportsCoupe,
        OffRoadSUV,
        CitySedan,
        StreetSuperbike,
        HeavyCruiserBike,
        StuntDirtBike
    }

    [Serializable]
    public struct VehicleSpec
    {
        public VehicleArchetype archetype;
        public string displayName;
        public bool isMotorcycle;
        public float mass;
        public float maxSpeedKmh;
        public float accelerationForce;
        public float brakeForce;
        public float reverseMaxSpeedKmh;
        public float steerSpeedDeg;
        public float maxLeanAngle;
        public float suspensionRestLength;
        public float suspensionStiffness;
        public float suspensionDamping;
        public Vector3 bodySize;
        public Color primaryColor;
        public Color accentColor;
    }

    /// <summary>
    /// Presets for all car and motorcycle classes available in Aurelia Bay.
    /// </summary>
    public static class VehicleCatalog
    {
        public static VehicleSpec GetSpec(VehicleArchetype archetype)
        {
            switch (archetype)
            {
                case VehicleArchetype.MuscleCar:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Aurelia V8 Muscle",
                        isMotorcycle = false,
                        mass = 1550f,
                        maxSpeedKmh = 165f,
                        accelerationForce = 26f,
                        brakeForce = 34f,
                        reverseMaxSpeedKmh = 40f,
                        steerSpeedDeg = 92f,
                        maxLeanAngle = 0f,
                        suspensionRestLength = 0.65f,
                        suspensionStiffness = 28f,
                        suspensionDamping = 5.5f,
                        bodySize = new Vector3(2.05f, 0.78f, 4.65f),
                        primaryColor = new Color(0.08f, 0.09f, 0.12f),
                        accentColor = new Color(1.0f, 0.22f, 0.58f)
                    };

                case VehicleArchetype.SportsCoupe:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Neon GT Coupe",
                        isMotorcycle = false,
                        mass = 1320f,
                        maxSpeedKmh = 210f,
                        accelerationForce = 32f,
                        brakeForce = 40f,
                        reverseMaxSpeedKmh = 45f,
                        steerSpeedDeg = 105f,
                        maxLeanAngle = 0f,
                        suspensionRestLength = 0.52f,
                        suspensionStiffness = 34f,
                        suspensionDamping = 6.2f,
                        bodySize = new Vector3(2.0f, 0.66f, 4.45f),
                        primaryColor = new Color(0.06f, 0.72f, 0.92f),
                        accentColor = new Color(0.95f, 0.95f, 1.0f)
                    };

                case VehicleArchetype.OffRoadSUV:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Bay Ridge 4x4 SUV",
                        isMotorcycle = false,
                        mass = 2150f,
                        maxSpeedKmh = 138f,
                        accelerationForce = 22f,
                        brakeForce = 30f,
                        reverseMaxSpeedKmh = 35f,
                        steerSpeedDeg = 82f,
                        maxLeanAngle = 0f,
                        suspensionRestLength = 0.85f,
                        suspensionStiffness = 24f,
                        suspensionDamping = 5.0f,
                        bodySize = new Vector3(2.2f, 1.08f, 4.85f),
                        primaryColor = new Color(0.20f, 0.28f, 0.22f),
                        accentColor = new Color(0.95f, 0.68f, 0.16f)
                    };

                case VehicleArchetype.CitySedan:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Aurelia Executive Sedan",
                        isMotorcycle = false,
                        mass = 1480f,
                        maxSpeedKmh = 145f,
                        accelerationForce = 21f,
                        brakeForce = 32f,
                        reverseMaxSpeedKmh = 38f,
                        steerSpeedDeg = 94f,
                        maxLeanAngle = 0f,
                        suspensionRestLength = 0.60f,
                        suspensionStiffness = 26f,
                        suspensionDamping = 5.4f,
                        bodySize = new Vector3(1.92f, 0.78f, 4.55f),
                        primaryColor = new Color(0.78f, 0.80f, 0.84f),
                        accentColor = new Color(0.18f, 0.22f, 0.28f)
                    };

                case VehicleArchetype.StreetSuperbike:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Shadow 1000 Superbike",
                        isMotorcycle = true,
                        mass = 220f,
                        maxSpeedKmh = 225f,
                        accelerationForce = 36f,
                        brakeForce = 44f,
                        reverseMaxSpeedKmh = 14f,
                        steerSpeedDeg = 120f,
                        maxLeanAngle = 32f,
                        suspensionRestLength = 0.55f,
                        suspensionStiffness = 30f,
                        suspensionDamping = 6.0f,
                        bodySize = new Vector3(0.72f, 0.72f, 2.18f),
                        primaryColor = new Color(0.88f, 0.12f, 0.18f),
                        accentColor = new Color(0.10f, 0.10f, 0.12f)
                    };

                case VehicleArchetype.HeavyCruiserBike:
                    return new VehicleSpec
                    {
                        archetype = archetype,
                        displayName = "Iron King Cruiser",
                        isMotorcycle = true,
                        mass = 310f,
                        maxSpeedKmh = 158f,
                        accelerationForce = 25f,
                        brakeForce = 34f,
                        reverseMaxSpeedKmh = 12f,
                        steerSpeedDeg = 98f,
                        maxLeanAngle = 22f,
                        suspensionRestLength = 0.58f,
                        suspensionStiffness = 26f,
                        suspensionDamping = 5.5f,
                        bodySize = new Vector3(0.82f, 0.68f, 2.38f),
                        primaryColor = new Color(0.12f, 0.12f, 0.15f),
                        accentColor = new Color(0.95f, 0.72f, 0.22f)
                    };

                default: // StuntDirtBike
                    return new VehicleSpec
                    {
                        archetype = VehicleArchetype.StuntDirtBike,
                        displayName = "Palm Trail Dirt Bike",
                        isMotorcycle = true,
                        mass = 145f,
                        maxSpeedKmh = 135f,
                        accelerationForce = 30f,
                        brakeForce = 38f,
                        reverseMaxSpeedKmh = 14f,
                        steerSpeedDeg = 130f,
                        maxLeanAngle = 36f,
                        suspensionRestLength = 0.76f,
                        suspensionStiffness = 22f,
                        suspensionDamping = 4.8f,
                        bodySize = new Vector3(0.68f, 0.78f, 2.12f),
                        primaryColor = new Color(0.96f, 0.48f, 0.08f),
                        accentColor = new Color(0.15f, 0.16f, 0.18f)
                    };
            }
        }
    }
}
