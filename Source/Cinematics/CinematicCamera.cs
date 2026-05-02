// CinematicCamera.cs
// Copyright Karel Kroeze, -2019

using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace FollowMe {
    public class CinematicCamera: Def {
        private          Thing                  _currentSubject;
        private readonly Dictionary<Thing, int> _pastSubjects = new Dictionary<Thing, int>();
        private          int                    _ticksOfFame;
        private          InterestWorker         _worker;


        public int      fameCooldown = 300;
        public Type     interestWorkerType;
        public IntRange secondsOfFame = new IntRange( 5, 15 );

        public InterestWorker Worker {
            get {
                if (_worker == null) {
                    _worker = (InterestWorker) Activator.CreateInstance(interestWorkerType);
                }

                return _worker;
            }
        }

        /// <summary>
        /// Returns the effective secondsOfFame range, using settings overrides if set ( > 0 ),
        /// otherwise falling back to the Def's default value.
        /// </summary>
        public IntRange EffectiveSecondsOfFame {
            get {
                int min = Settings.secondsOfFameMin > 0 ? Settings.secondsOfFameMin : secondsOfFame.min;
                int max = Settings.secondsOfFameMax > 0 ? Settings.secondsOfFameMax : secondsOfFame.max;
                // ensure min <= max
                if (min > max) max = min;
                return new IntRange(min, max);
            }
        }

        public virtual Thing Subject {
            get => _currentSubject;
            protected set {
                _currentSubject = value;
                _pastSubjects[value] = Find.TickManager.TicksAbs;
                FollowMe.TryStartFollow(value);
            }
        }

        public virtual void Start() {
            Messages.Message("Fluffy.FollowMe.CameraStart".Translate(LabelCap), MessageTypeDefOf.PositiveEvent,
                              false);
            FollowNewSubject();
        }

        public virtual void Stop(bool notify = true) {
            Messages.Message("Fluffy.FollowMe.CameraStop".Translate(LabelCap), MessageTypeDefOf.NeutralEvent,
                              false);
            _currentSubject = null;
            _ticksOfFame = -1;
            _pastSubjects.Clear();
        }

        public virtual void Tick() {
            if (_ticksOfFame-- <= 0) {
                FollowNewSubject();
            }
        }

        public virtual void FollowNewSubject() {
            IEnumerable<Thing> targets = Find.CurrentMap.listerThings
                              .ThingsInGroup( Worker.PotentiallyInteresting )
                              .Where( t => t != Subject && Worker.Interesting( t ) );
            if (!targets.Any()) {
                CinematicCameraManager.Stop("Fluffy.FollowMe.Cinematics.NoValidTargets".Translate());
            }

            Thing target = targets.MaxBy( t => Worker.InterestFor( t ) * CooldownFactor( t ) );

            Subject = target;
            IntRange effectiveRange = EffectiveSecondsOfFame;
            _ticksOfFame = Rand.Range(GenTicks.TicksPerRealSecond * effectiveRange.min,
                                       GenTicks.TicksPerRealSecond * effectiveRange.max);
        }

        public virtual float CooldownFactor(Thing thing) {
            int lastSpotlight = 0;
            if (_pastSubjects.ContainsKey(thing)) {
                lastSpotlight = _pastSubjects[thing];
            }

            return Mathf.Min(Find.TickManager.TicksAbs - lastSpotlight, fameCooldown * GenTicks.TicksPerRealSecond) /
                   fameCooldown * GenTicks.TicksPerRealSecond;
        }
    }
}
