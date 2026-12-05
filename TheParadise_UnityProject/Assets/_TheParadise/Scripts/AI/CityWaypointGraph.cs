using System.Collections.Generic;
using UnityEngine;
using TheParadise.Core;

namespace TheParadise.AI
{
    /// <summary>
    /// Procedurally computes sidewalk pedestrian routes and road traffic lanes
    /// aligned to Aurelia Bay's grid layout from GameConfig.
    /// </summary>
    public class CityWaypointGraph : MonoBehaviour
    {
        public List<Vector3[]> PedestrianLoops { get; private set; } = new List<Vector3[]>();
        public List<Vector3[]> TrafficLanes { get; private set; } = new List<Vector3[]>();

        public void BuildFromConfig(GameConfig config)
        {
            PedestrianLoops.Clear();
            TrafficLanes.Clear();

            int cols = config != null ? config.gridColumns : 6;
            int rows = config != null ? config.gridRows : 6;
            float blockSize = config != null ? config.blockSize : 48f;
            float roadWidth = config != null ? config.roadWidth : 14f;
            float cellStep = blockSize + roadWidth;
            float totalW = cols * cellStep + roadWidth;
            float totalD = rows * cellStep + roadWidth;
            Vector3 origin = new Vector3(-totalW * 0.5f, 0f, -totalD * 0.5f);

            // Sidewalk loops around each city block
            float halfWalk = blockSize * 0.5f - 1.2f;
            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    float cx = origin.x + roadWidth + c * cellStep + blockSize * 0.5f;
                    float cz = origin.z + roadWidth + r * cellStep + blockSize * 0.5f;
                    PedestrianLoops.Add(new[]
                    {
                        new Vector3(cx - halfWalk, 0.25f, cz - halfWalk),
                        new Vector3(cx + halfWalk, 0.25f, cz - halfWalk),
                        new Vector3(cx + halfWalk, 0.25f, cz + halfWalk),
                        new Vector3(cx - halfWalk, 0.25f, cz + halfWalk)
                    });
                }
            }

            // Two-way traffic lanes along major North-South and East-West roads
            float laneOffset = roadWidth * 0.24f;
            for (int c = 1; c < cols; c++)
            {
                float roadX = origin.x + c * cellStep + roadWidth * 0.5f;
                TrafficLanes.Add(new[]
                {
                    new Vector3(roadX + laneOffset, 0.5f, origin.z + 10f),
                    new Vector3(roadX + laneOffset, 0.5f, origin.z + totalD - 10f),
                    new Vector3(roadX - laneOffset, 0.5f, origin.z + totalD - 10f),
                    new Vector3(roadX - laneOffset, 0.5f, origin.z + 10f)
                });
            }

            for (int r = 1; r < rows; r++)
            {
                float roadZ = origin.z + r * cellStep + roadWidth * 0.5f;
                TrafficLanes.Add(new[]
                {
                    new Vector3(origin.x + 10f, 0.5f, roadZ - laneOffset),
                    new Vector3(origin.x + totalW - 10f, 0.5f, roadZ - laneOffset),
                    new Vector3(origin.x + totalW - 10f, 0.5f, roadZ + laneOffset),
                    new Vector3(origin.x + 10f, 0.5f, roadZ + laneOffset)
                });
            }
        }
    }
}
