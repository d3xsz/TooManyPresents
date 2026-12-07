using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace Noel.Editor
{
    /// <summary>
    /// Creates the audio mixer. Unity has no public API for that, so this calls the editor's own
    /// classes by name; they are only needed while the mixer does not exist yet.
    /// </summary>
    internal static class MixerSetup
    {
        public const string MixerPath = "Assets/_Project/Audio/GameMixer.mixer";

        // Quiet enough to be gone, but close enough that a layer is heard early in a transition.
        private const float SilentDecibels = -45f;
        private const float MusicDecibels = -9f;

        private const BindingFlags Members = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;

        public static AudioMixer GetOrCreate()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (existing != null)
                return existing;

            Type type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.Audio.AudioMixerController", true);
            var mixer = (AudioMixer)type.GetMethod("CreateMixerControllerAtPath", Members).Invoke(null, new object[] { MixerPath });
            object master = Get(mixer, "masterGroup");

            AddGroup(mixer, master, "Sfx");
            object music = AddGroup(mixer, master, "Music");
            AddGroup(mixer, music, "Calm");
            AddGroup(mixer, music, "Beat");
            AddGroup(mixer, music, "Storm");

            var calmMood = (AudioMixerSnapshot)Get(mixer, "TargetSnapshot");
            calmMood.name = "Calm";
            AddSnapshot(mixer, "Combo");
            AddSnapshot(mixer, "Storm");

            SetMoods(mixer);

            ShowAllGroups(mixer);
            type.GetProperty("TargetSnapshot", Members).SetValue(mixer, calmMood);
            type.GetProperty("startSnapshot", Members).SetValue(mixer, calmMood);
            EditorUtility.SetDirty(mixer);
            AssetDatabase.SaveAssets();
            return mixer;
        }

        /// <summary>Every mood has a piece of music of its own; the others are silent.</summary>
        public static void SetMoods(AudioMixer mixer)
        {
            // The first match is the group itself, the others are below it.
            AudioMixerGroup music = mixer.FindMatchingGroups("Music")[0];
            (string Snapshot, string Group)[] moods = { ("Calm", "Calm"), ("Combo", "Beat"), ("Storm", "Storm") };
            foreach ((string snapshotName, string heard) in moods)
            {
                AudioMixerSnapshot snapshot = mixer.FindSnapshot(snapshotName);
                SetVolume(mixer, music, snapshot, MusicDecibels);
                foreach ((_, string group) in moods)
                    SetVolume(mixer, FindGroup(mixer, "Music/" + group), snapshot, group == heard ? 0f : SilentDecibels);
            }

            EditorUtility.SetDirty(mixer);
        }

        /// <summary>The path must be unique, for example "Music/Storm".</summary>
        /// <summary>Lets the settings set the loudness of everything, the music and the effects.</summary>
        public static void ExposeVolumes(AudioMixer mixer)
        {
            Type pathType = mixer.GetType().Assembly.GetType("UnityEditor.Audio.AudioGroupParameterPath", true);
            PropertyInfo exposedProperty = mixer.GetType().GetProperty("exposedParameters", Members);
            (object Group, string Name)[] volumes =
            {
                (Get(mixer, "masterGroup"), "MasterVolume"),
                (mixer.FindMatchingGroups("Music")[0], "MusicVolume"),
                (FindGroup(mixer, "Sfx"), "SfxVolume")
            };
            foreach ((object group, string name) in volumes)
            {
                var guid = (GUID)Call(group, "GetGUIDForVolume");
                if (IndexOf((Array)exposedProperty.GetValue(mixer), guid) < 0)
                    Call(mixer, "AddExposedParameter", Activator.CreateInstance(pathType, group, guid));

                var exposed = (Array)exposedProperty.GetValue(mixer);
                int index = IndexOf(exposed, guid);
                object parameter = exposed.GetValue(index);
                parameter.GetType().GetField("name").SetValue(parameter, name);
                exposed.SetValue(parameter, index);
                exposedProperty.SetValue(mixer, exposed);
            }

            EditorUtility.SetDirty(mixer);
            AssetDatabase.SaveAssets();
        }

        private static int IndexOf(Array exposed, GUID guid)
        {
            for (int i = 0; i < exposed.Length; i++)
            {
                object parameter = exposed.GetValue(i);
                if ((GUID)parameter.GetType().GetField("guid").GetValue(parameter) == guid)
                    return i;
            }

            return -1;
        }

        public static AudioMixerGroup FindGroup(AudioMixer mixer, string path)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(path);
            if (groups.Length != 1)
                throw new InvalidOperationException($"{MixerPath} has {groups.Length} groups at {path}, not one.");
            return groups[0];
        }

        private static object AddGroup(AudioMixer mixer, object parent, string name)
        {
            object group = Call(mixer, "CreateNewGroup", name, false);
            Call(mixer, "AddChildToParent", group, parent);
            return group;
        }

        /// <summary>A new mixer has no view, so its window would be empty.</summary>
        private static void ShowAllGroups(AudioMixer mixer)
        {
            var groups = (IList)Call(mixer, "GetAllAudioGroupsSlow");
            var ids = new GUID[groups.Count];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = (GUID)Get(groups[i], "groupID");

            PropertyInfo views = mixer.GetType().GetProperty("views", Members);
            Type viewType = views.PropertyType.GetElementType();
            object view = Activator.CreateInstance(viewType);
            viewType.GetField("name", Members).SetValue(view, "View");
            viewType.GetField("guids", Members).SetValue(view, ids);
            Array list = Array.CreateInstance(viewType, 1);
            list.SetValue(view, 0);
            views.SetValue(mixer, list);
        }

        private static AudioMixerSnapshot AddSnapshot(AudioMixer mixer, string name)
        {
            // The clone becomes the last entry of the list.
            Call(mixer, "CloneNewSnapshotFromTarget", false);
            var snapshots = (IList)Get(mixer, "snapshots");
            var snapshot = (AudioMixerSnapshot)snapshots[snapshots.Count - 1];
            snapshot.name = name;
            return snapshot;
        }

        private static void SetVolume(AudioMixer mixer, object group, AudioMixerSnapshot snapshot, float decibels) =>
            Call(group, "SetValueForVolume", mixer, snapshot, decibels);

        private static object Get(object target, string property) =>
            target.GetType().GetProperty(property, Members).GetValue(target);

        private static object Call(object target, string method, params object[] arguments) =>
            target.GetType().GetMethod(method, Members).Invoke(target, arguments);
    }
}
