using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    public enum Posture
    {
        Counter,
        Seated,
        Standing
    }

    public enum BlockShape
    {
        Box,
        Cylinder,
        Sphere
    }

    /// <summary>A character in a chapter: where they are, and what they can be asked.</summary>
    public sealed class Performer
    {
        public string Key;
        public string[] Speakers;
        public Vector3 Feet;
        public Vector3 LooksAt;
        public Posture Posture;
        public string[] Places;
        public string TalkFrom;
        public string[] Greeting;
        public string ReturnLine;
        public string[] Goodbye;
        public Question[] Questions;
    }

    /// <summary>Painted scenery that must hide a character standing behind it.</summary>
    public sealed class Occluder
    {
        public Bounds Area;
        public BlockShape Shape;
        public string Set;
    }

    /// <summary>The lamps that light real-time characters, matched to the painted room.</summary>
    public sealed class RoomLight
    {
        public Vector4[] Positions;
        public Vector4[] Colours;
        public Vector4 AmbientTop;
        public Vector4 AmbientBottom;
        public Vector3 Fire;
        public float Flicker;
    }

    /// <summary>One stop on the tour. Content lives in the *Content classes; a chapter adds its story beats.</summary>
    public abstract class Chapter
    {
        protected ExplorationRoot Root { get; private set; }

        public abstract string Key { get; }
        public abstract string Title { get; }
        public abstract string Subtitle { get; }
        public abstract string StartPlace { get; }
        public abstract Dictionary<string, Vector3> Viewpoints { get; }
        public abstract Hotspot[] Hotspots { get; }
        public abstract Occluder[] Occluders { get; }
        public abstract Performer[] Cast { get; }
        public abstract Dictionary<string, string> Notes { get; }
        public abstract string Objective { get; }

        public void Attach(ExplorationRoot root)
        {
            Root = root;
        }

        /// <summary>The step the player is on, matching the hannah_ and carson_ lines in tools/voice/hints.json. Null when nobody can be called.</summary>
        public virtual string HintKey { get { return null; } }

        /// <summary>A written hint for moments when there is no telephone.</summary>
        public virtual string QuietHint { get { return "This isn't the moment for a telephone call."; } }

        /// <summary>Whether the telephone here is ringing, so the Phone button answers it instead of calling home.</summary>
        public virtual bool PhoneRinging { get { return false; } }

        /// <summary>Which painted view to show for a place, for scenes that change it.</summary>
        public virtual string View(string place)
        {
            return place;
        }

        /// <summary>Which way Nancy faces after walking into a different set.</summary>
        public virtual float Facing(string from, string to)
        {
            return 0f;
        }

        public virtual Vector3 Feet(Performer performer)
        {
            return performer.Feet;
        }

        public virtual float StartYaw { get { return 0f; } }

        public virtual string Set(string place)
        {
            return "inside";
        }

        public virtual string Music(string place)
        {
            return "music_pinegrove";
        }

        public virtual string Ambience(string place)
        {
            return "amb_office";
        }

        public virtual string Steps(string from, string to)
        {
            return "sfx_steps";
        }

        public abstract RoomLight Light(string place);

        /// <summary>Whether a performer is in the scene right now.</summary>
        public virtual bool Present(Performer performer)
        {
            return true;
        }

        public virtual bool Available(Hotspot hotspot)
        {
            return true;
        }

        /// <summary>Story beats on entering a place. Runs after the view has faded in.</summary>
        public virtual IEnumerator Arrived(string place)
        {
            yield break;
        }

        /// <summary>Handles a hotspot that does something special. Returns null for an ordinary look.</summary>
        public virtual IEnumerator Use(Hotspot hotspot)
        {
            return null;
        }

        /// <summary>Runs after any look, for deductions that need several clues.</summary>
        public virtual IEnumerator Looked(string id)
        {
            yield break;
        }

        /// <summary>Runs after a question's lines. Set Root.LeaveTalk to end the conversation.</summary>
        public virtual IEnumerator Answered(string question)
        {
            yield break;
        }

        /// <summary>Runs when a conversation closes, in place of the usual goodbye when it returns true.</summary>
        public virtual bool SkipsGoodbye()
        {
            return false;
        }

        public virtual IEnumerator TalkEnded()
        {
            yield break;
        }

        public abstract IEnumerator Tour(string folder);

        protected bool Knows(string id)
        {
            return Root.Known.Contains(id);
        }

        protected bool KnowsAll(params string[] ids)
        {
            return Array.TrueForAll(ids, Root.Known.Contains);
        }
    }
}
