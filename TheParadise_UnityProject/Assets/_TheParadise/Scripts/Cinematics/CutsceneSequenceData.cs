using System;
using UnityEngine;

namespace TheParadise.Cinematics
{
    [Serializable]
    public struct CutsceneShot
    {
        public Vector3 cameraStartOffset;
        public Vector3 cameraEndOffset;
        public Vector3 lookOffset;
        public float durationSeconds;
        public string speakerName;
        public string hindiDialogue;
        public string voiceoverResourceKey;
    }

    /// <summary>
    /// Built-in Hindi story cutscene sequences for THE PARADISE (Aurelia Bay).
    /// </summary>
    public static class AureliaCutsceneLibrary
    {
        public static CutsceneShot[] GetOpeningIntroShots()
        {
            return new[]
            {
                new CutsceneShot
                {
                    cameraStartOffset = new Vector3(0f, 38f, -55f),
                    cameraEndOffset = new Vector3(14f, 18f, -26f),
                    lookOffset = new Vector3(0f, 4f, 0f),
                    durationSeconds = 4.8f,
                    speakerName = "NARRATOR (HINDI)",
                    hindiDialogue = "Aurelia Bay... chamak, taqat aur saazishon ka shehar. Jahan har raat ek nayi jung likhi jaati hai.",
                    voiceoverResourceKey = "Intro_01_Narrator"
                },
                new CutsceneShot
                {
                    cameraStartOffset = new Vector3(-4.5f, 2.2f, 4.8f),
                    cameraEndOffset = new Vector3(3.5f, 1.9f, 4.2f),
                    lookOffset = new Vector3(0f, 1.55f, 0f),
                    durationSeconds = 4.6f,
                    speakerName = "ANURAG",
                    hindiDialogue = "Maya 'Phantom' Sen ko lagta hai usne mera khel khatam kar diya... par main wapis aa gaya hoon. Is baar rules mere honge!",
                    voiceoverResourceKey = "Intro_02_Anurag"
                },
                new CutsceneShot
                {
                    cameraStartOffset = new Vector3(0f, 3.2f, -8.5f),
                    cameraEndOffset = new Vector3(0f, 2.5f, -5.2f),
                    lookOffset = new Vector3(0f, 1.6f, 0f),
                    durationSeconds = 4.2f,
                    speakerName = "MAYA 'PHANTOM' SEN (RADIO)",
                    hindiDialogue = "Welcome back, Anurag. Dekhte hain tum is shehar mein kitni der tik paate ho.",
                    voiceoverResourceKey = "Intro_03_Maya"
                }
            };
        }
    }
}
