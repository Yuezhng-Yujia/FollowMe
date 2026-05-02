// Settings.cs
// Copyright Karel Kroeze, -2020

using BetterKeybinding;
using UnityEngine;
using Verse;

namespace FollowMe {
    public class Settings: ModSettings {
        public static  bool    showNotifications = true;
        public static  bool    playSounds        = true;
        public static  bool    edgeDetection     = true;
        public static  bool    smoothCamera      = true;
        public static  float   smoothSpeed       = 15f;

        // cinematic camera timing overrides (0 means use the Def default)
        public static  int     secondsOfFameMin  = 0;
        public static  int     secondsOfFameMax  = 0;

        private static KeyBind _followMeKey;

        public static KeyBind FollowMeKey {
            get {
                _followMeKey ??= new KeyBind("Fluffy.FollowMe.KeyBinds.FollowMe".Translate(), KeyCode.Home);
                return _followMeKey;
            }
        }

        private static KeyBind _cinematicCameraKey;

        public static KeyBind CinematicCameraKey {
            get {
                _cinematicCameraKey ??= new KeyBind("Fluffy.FollowMe.KeyBinds.CinematicCamera".Translate(), KeyCode.End);
                return _cinematicCameraKey;
            }
        }

        public override void ExposeData() {
            base.ExposeData();
            Scribe_Values.Look(ref showNotifications, "showNotifications", true);
            Scribe_Values.Look(ref playSounds, "playSounds", true);
            Scribe_Values.Look(ref edgeDetection, "edgeDetection", true);
            Scribe_Values.Look(ref smoothCamera, "smoothCamera", true);
            Scribe_Values.Look(ref smoothSpeed, "smoothSpeed", 15f);
            Scribe_Values.Look(ref secondsOfFameMin, "secondsOfFameMin", 0);
            Scribe_Values.Look(ref secondsOfFameMax, "secondsOfFameMax", 0);
            Scribe_Deep.Look(ref _followMeKey, "followMeKey");
            Scribe_Deep.Look(ref _cinematicCameraKey, "cinematicCameraKey");
        }

        public static void DoWindowContents(Rect rect) {
            Listing_Standard list = new Listing_Standard();
            list.Begin(rect);
            list.CheckboxLabeled("FollowMe.Notifications".Translate(), ref showNotifications,
                                  "FollowMe.Notifications.Tooltip".Translate());
            list.CheckboxLabeled("FollowMe.Sounds".Translate(), ref playSounds,
                                  "FollowMe.Sounds.Tooltip".Translate());
            list.CheckboxLabeled("FollowMe.EdgeDetection".Translate(), ref edgeDetection,
                                  "FollowMe.EdgeDetection.Tooltip".Translate());
            list.CheckboxLabeled("FollowMe.SmoothCamera".Translate(), ref smoothCamera,
                                  "FollowMe.SmoothCamera.Tooltip".Translate());

            if (smoothCamera) {
                float speed = smoothSpeed;
                list.Label("FollowMe.SmoothSpeed".Translate() + ": " + smoothSpeed.ToString("F0"),
                           tooltip: "FollowMe.SmoothSpeed.Tooltip".Translate());
                smoothSpeed = list.Slider(speed, 3f, 50f);
            }

            list.Gap();
            list.Label("Fluffy.FollowMe.KeyBinds".Translate());
            FollowMeKey.Draw(list.GetRect(30));
            CinematicCameraKey.Draw(list.GetRect(30));

            list.Gap();
            list.Label("Fluffy.FollowMe.Cinematics.Settings".Translate());
            int minVal = secondsOfFameMin;
            int maxVal = secondsOfFameMax;
            list.Label("Fluffy.FollowMe.Cinematics.SecondsOfFameMin".Translate() + ": " +
                       (minVal > 0 ? minVal.ToString() : "Default"),
                       tooltip: "Fluffy.FollowMe.Cinematics.SecondsOfFameMin.Tooltip".Translate());
            secondsOfFameMin = (int)list.Slider(minVal, 0, 120);
            list.Label("Fluffy.FollowMe.Cinematics.SecondsOfFameMax".Translate() + ": " +
                       (maxVal > 0 ? maxVal.ToString() : "Default"),
                       tooltip: "Fluffy.FollowMe.Cinematics.SecondsOfFameMax.Tooltip".Translate());
            secondsOfFameMax = (int)list.Slider(maxVal, 0, 120);

            // ensure min <= max
            if (secondsOfFameMin > 0 && secondsOfFameMax > 0 && secondsOfFameMin > secondsOfFameMax) {
                secondsOfFameMax = secondsOfFameMin;
            }

            list.End();
        }
    }
}
