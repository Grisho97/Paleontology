using System;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Paleontology.Tracker
{
    [Serializable]
    public struct TrackerSettings
    {
        public bool enabled;
        public int port;
        public int timeoutMs;
        public bool invertX;
        public bool invertY;
        public bool debug;

        public static TrackerSettings Default => new TrackerSettings
        {
            enabled = true, port = 8001, timeoutMs = 100, invertY = true
        };

        public bool IsValid => port >= 1 && port <= 65535 && timeoutMs >= 20 && timeoutMs <= 10000;
    }

    public sealed class TrackerInput : MonoBehaviour
    {
        private const string SettingsKey = "Paleontology.Tracker.Settings.v1";
        private sealed class Contact
        {
            public int touchId;
            public Vector2 position;
            public double lastSeen;
        }

        private readonly Dictionary<int, Contact> contacts = new();
        private readonly List<int> expired = new();
        private OscTouchReceiver receiver;
        private Touchscreen screen;
        private int nextId;
        private double lastPacket = double.NegativeInfinity;
        private bool preview;
        public TrackerSettings Settings { get; private set; }
        public string Error { get; private set; }
        public int Count => contacts.Count;
        public int Timeouts { get; private set; }
        public bool Listening => receiver != null;
        public double Silence => Time.realtimeSinceStartupAsDouble - lastPacket;

        private void OnEnable()
        {
            Settings = TrackerSettings.Default;
            if (PlayerPrefs.HasKey(SettingsKey))
            {
                try
                {
                    var saved = JsonUtility.FromJson<TrackerSettings>(PlayerPrefs.GetString(SettingsKey));
                    if (saved.IsValid)
                        Settings = saved;
                }
                catch (ArgumentException) { Debug.LogWarning("Invalid tracker settings. Using defaults."); }
            }
            Apply(Settings, false);
            InputSystem.onBeforeUpdate += ReadInput;
        }

        public bool Apply(TrackerSettings options, bool save = true)
        {
            if (!options.IsValid)
                return false;

            // Open the new port first so a busy port cannot break a working setup.
            if (options.enabled && receiver?.Port != options.port)
            {
                var replacement = new OscTouchReceiver();
                try
                {
                    replacement.Open(options.port);
                }
                catch (SocketException e)
                {
                    replacement.Dispose();
                    Error = $"UDP {options.port} · не удалось открыть порт ({e.SocketErrorCode})";
                    return false;
                }
                receiver?.Dispose();
                receiver = replacement;
                receiver.Touch += Receive;
                lastPacket = double.NegativeInfinity;
                Timeouts = 0;
            }

            CancelAll();
            if (!options.enabled)
            {
                receiver?.Dispose();
                receiver = null;
            }
            else if (screen == null)
                screen = InputSystem.AddDevice<Touchscreen>("OSC Tracker");

            Error = null;
            Settings = options;
            if (save)
            {
                PlayerPrefs.SetString(SettingsKey, JsonUtility.ToJson(options));
                PlayerPrefs.Save();
            }
            return true;
        }

        private void ReadInput()
        {
            if (receiver == null || InputState.currentUpdateType != InputUpdateType.Dynamic)
                return;
            try
            {
                receiver.Poll();
            }
            catch (SocketException e)
            {
                Error = $"UDP {Settings.port} · ошибка приёма ({e.SocketErrorCode})";
                receiver.Dispose();
                receiver = null;
                CancelAll();
                return;
            }

            double now = Time.realtimeSinceStartupAsDouble;
            expired.Clear();
            foreach (var pair in contacts)
                if ((now - pair.Value.lastSeen) * 1000 > Settings.timeoutMs)
                    expired.Add(pair.Key);

            foreach (int id in expired)
            {
                Send(contacts[id], TouchPhase.Canceled);
                contacts.Remove(id);
                Timeouts++;
            }
        }

        private void Receive(int id, Vector2 point, bool deleted)
        {
            lastPacket = Time.realtimeSinceStartupAsDouble;
            bool known = contacts.TryGetValue(id, out Contact contact);
            if (deleted)
            {
                if (known)
                {
                    Send(contact, TouchPhase.Ended);
                    contacts.Remove(id);
                }
                return;
            }

            // The first update also starts a contact if UDP lost the create message.
            if (!known)
            {
                if (contacts.Count >= screen.touches.Count)
                    return;
                nextId = nextId % 65534 + 1;
                contact = new Contact { touchId = nextId };
                contacts.Add(id, contact);
            }

            float x = Settings.invertX ? 1 - point.x : point.x;
            float y = Settings.invertY ? 1 - point.y : point.y;
            contact.position = new Vector2(x * Screen.width, y * Screen.height);
            contact.lastSeen = lastPacket;
            Send(contact, known ? TouchPhase.Moved : TouchPhase.Began);
        }

        private void Send(Contact contact, TouchPhase phase)
        {
            if (preview || screen == null || !screen.added)
                return;

            // Cancel off the board so a lost packet cannot click a UI button on release.
            InputSystem.QueueStateEvent(screen, new TouchState
            {
                touchId = contact.touchId,
                position = phase == TouchPhase.Canceled ? new Vector2(-100, -100) : contact.position,
                phase = phase
            });
        }

        public void SetPreview(bool value)
        {
            CancelAll();
            preview = value;
        }

        private void CancelAll()
        {
            foreach (Contact contact in contacts.Values)
                Send(contact, TouchPhase.Canceled);
            contacts.Clear();
        }

        public void DrawContacts(Action<int, Vector2> draw)
        {
            foreach (var pair in contacts)
                draw(pair.Key, pair.Value.position);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                CancelAll();
        }

        private void OnDisable()
        {
            InputSystem.onBeforeUpdate -= ReadInput;
            CancelAll();
            receiver?.Dispose();
            receiver = null;
            if (screen != null && screen.added)
                InputSystem.RemoveDevice(screen);
            screen = null;
        }
    }
}
