using System;
using UnityEngine;

namespace TheParadise.Gameplay
{
    [Serializable]
    public struct MissionStep
    {
        public string objectiveHindi;
        public Vector3 checkpointPosition;
        public string speakerName;
        public string hindiDialogueOnReach;
        public int triggerWantedStars;
    }

    [Serializable]
    public class MissionDefinition
    {
        public string missionId;
        public string titleHindi;
        public bool isSideMission;
        public int rewardCash;
        public int rewardRespect;
        public MissionStep[] steps;
    }

    /// <summary>
    /// Complete Hindi story arc (Anurag vs Maya 'Phantom' Sen) plus replayable side missions.
    /// </summary>
    public static class AureliaMissionCatalog
    {
        public static MissionDefinition[] BuildStoryMissions(Vector3 centerAnchor)
        {
            return new[]
            {
                new MissionDefinition
                {
                    missionId = "story_01",
                    titleHindi = "Mission 1: Aurelia Ki Wapsi",
                    isSideMission = false,
                    rewardCash = 2500,
                    rewardRespect = 150,
                    steps = new[]
                    {
                        new MissionStep
                        {
                            objectiveHindi = "Neon Bay Lounge ke bahar contact se milo",
                            checkpointPosition = centerAnchor + new Vector3(22f, 0.4f, 18f),
                            speakerName = "Kabir (Informant)",
                            hindiDialogueOnReach = "Anurag bhai! Maya 'Phantom' Sen ne poora beachfront kabza kar liya hai. Jaldi Neon Beachfront chalo!",
                            triggerWantedStars = 0
                        },
                        new MissionStep
                        {
                            objectiveHindi = "Neon Beachfront par Phantom ke scouts ka signal intercept karo",
                            checkpointPosition = centerAnchor + new Vector3(0f, 0.4f, -110f),
                            speakerName = "Anurag",
                            hindiDialogueOnReach = "Signal mil gaya... Maya sochti hai main chup baithunga? Ab khel shuru hoga!",
                            triggerWantedStars = 0
                        }
                    }
                },
                new MissionDefinition
                {
                    missionId = "story_02",
                    titleHindi = "Mission 2: Harbor Ka Raaz",
                    isSideMission = false,
                    rewardCash = 4000,
                    rewardRespect = 250,
                    steps = new[]
                    {
                        new MissionStep
                        {
                            objectiveHindi = "Aurelia Harbor Docks se Phantom ki Intel Drive uthao",
                            checkpointPosition = centerAnchor + new Vector3(135f, 0.4f, -40f),
                            speakerName = "Maya 'Phantom' Sen (Radio)",
                            hindiDialogueOnReach = "Anurag... tum galat jagah haath daal rahe ho. Police aur mere log dono raaste mein hain!",
                            triggerWantedStars = 1
                        },
                        new MissionStep
                        {
                            objectiveHindi = "Intel Drive lekar Anurag Safehouse wapis pahuncho",
                            checkpointPosition = centerAnchor + new Vector3(-22f, 0.4f, -14f),
                            speakerName = "Anurag",
                            hindiDialogueOnReach = "Drive safe hai. Ab Maya ka poora network mere haath mein hai!",
                            triggerWantedStars = 0
                        }
                    }
                },
                new MissionDefinition
                {
                    missionId = "story_03",
                    titleHindi = "Mission 3: Phantom Ka Jaal",
                    isSideMission = false,
                    rewardCash = 7500,
                    rewardRespect = 500,
                    steps = new[]
                    {
                        new MissionStep
                        {
                            objectiveHindi = "Aurelia Downtown mein Maya ke trap se high-speed escape karo",
                            checkpointPosition = centerAnchor + new Vector3(55f, 0.4f, 85f),
                            speakerName = "Maya 'Phantom' Sen (Radio)",
                            hindiDialogueOnReach = "Impressive, Anurag... par Aurelia Bay par raaj karna itna aasaan nahi!",
                            triggerWantedStars = 2
                        },
                        new MissionStep
                        {
                            objectiveHindi = "Bayview Central Park fountain par pahuncho aur shehar jeeto",
                            checkpointPosition = centerAnchor + new Vector3(0f, 0.4f, 0f),
                            speakerName = "Anurag",
                            hindiDialogueOnReach = "Aaj se Aurelia Bay ka naya daur shuru hota hai. Yeh mera Paradise hai!",
                            triggerWantedStars = 0
                        }
                    }
                }
            };
        }

        public static MissionDefinition BuildCoastalDashSideMission(Vector3 centerAnchor)
        {
            return new MissionDefinition
            {
                missionId = "side_coastal_dash",
                titleHindi = "Side Mission: Coastal Speed Run",
                isSideMission = true,
                rewardCash = 1200,
                rewardRespect = 80,
                steps = new[]
                {
                    new MissionStep
                    {
                        objectiveHindi = "Koi bhi Car ya Bike lekar Coastal Pier checkpoint touch karo",
                        checkpointPosition = centerAnchor + new Vector3(0f, 0.8f, -165f),
                        speakerName = "Anurag",
                        hindiDialogueOnReach = "Zabardast speed! Ab wapis Aurelia Garage checkpoint par aao.",
                        triggerWantedStars = 0
                    },
                    new MissionStep
                    {
                        objectiveHindi = "Aurelia Garage ke bahar finish line cross karo",
                        checkpointPosition = centerAnchor + new Vector3(22f, 0.4f, -14f),
                        speakerName = "Anurag",
                        hindiDialogueOnReach = "Record time! Cash aur respect dono mil gaye.",
                        triggerWantedStars = 0
                    }
                }
            };
        }
    }
}
