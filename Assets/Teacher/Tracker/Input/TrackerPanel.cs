using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Paleontology.Tracker
{
    [RequireComponent(typeof(TrackerInput))]
    public sealed class TrackerPanel : MonoBehaviour
    {
        private TrackerInput input;
        private GameObject blocker;
        private TrackerSettings draft;
        private string port, timeout, message;
        private GUIStyle title, label, centered, field, small;
        private static readonly Color Ink = new Color32(21, 33, 42, 255);
        private static readonly Color Accent = new Color32(90, 225, 190, 255);
        private static readonly Color Slate = new Color32(46, 65, 78, 255);
        private static readonly Color Muted = new Color32(176, 199, 211, 255);

        private void Awake()
        {
            input = GetComponent<TrackerInput>();
            // A transparent canvas intercepts clicks that would otherwise reach the game.
            blocker = new GameObject("Settings input shield", typeof(Canvas), typeof(GraphicRaycaster), typeof(Image));
            blocker.transform.SetParent(transform, false);
            var canvas = blocker.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            blocker.GetComponent<Image>().color = Color.clear;
            blocker.SetActive(false);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.tabKey.wasPressedThisFrame)
                Show(!blocker.activeSelf);
            else if (blocker.activeSelf && keyboard.escapeKey.wasPressedThisFrame)
                Show(false);
        }

        public void Show(bool open)
        {
            blocker.SetActive(open);
            input.SetPreview(open);
            EventSystem.current?.SetSelectedGameObject(null);
            draft = input.Settings;
            port = draft.port.ToString();
            timeout = draft.timeoutMs.ToString();
            message = input.Error;
        }

        private void OnDisable()
        {
            if (blocker != null && blocker.activeSelf)
                Show(false);
        }

        private void Apply()
        {
            if (!int.TryParse(port, out draft.port) || !int.TryParse(timeout, out draft.timeoutMs) || !draft.IsValid)
            {
                message = "Порт от 1 до 65535, тайм-аут от 20 до 10000 мс";
                return;
            }
            if (input.Apply(draft))
                Show(false);
            else
                message = input.Error;
        }

        private string Status()
        {
            if (!input.Listening)
                return input.Error ?? "Приём выключен";
            string state = input.Silence < 1 ? "Есть сигнал" : "Ожидание";
            return $"UDP {input.Settings.port}    {state}    Касаний {input.Count}    Потерь {input.Timeouts}";
        }

        private void OnGUI()
        {
            bool open = blocker.activeSelf;
            if (!open && !input.Settings.debug && input.Error == null)
                return;
            if (title == null)
            {
                title = Style(25, TextAnchor.MiddleLeft);
                title.fontStyle = FontStyle.Bold;
                label = Style(18, TextAnchor.MiddleLeft);
                centered = Style(17, TextAnchor.MiddleCenter);
                small = Style(15, TextAnchor.MiddleLeft);
                field = new GUIStyle(GUI.skin.textField) { fontSize = 19, alignment = TextAnchor.MiddleCenter };
            }

            Matrix4x4 oldMatrix = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 620f, Screen.height / 590f, 1.4f);
            if (open)
            {
                Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.6f));
                GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width / 2f - 280 * scale,
                    Screen.height / 2f - 267 * scale), Quaternion.identity, Vector3.one * scale);
                DrawPanel();
            }
            else
            {
                GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
                Fill(new Rect(12, 12, 510, 38), Ink);
                Text(new Rect(24, 12, 490, 38), Status(), small, Accent);
            }
            GUI.matrix = oldMatrix;
            if (open ? draft.debug : input.Settings.debug)
                input.DrawContacts(DrawContact);
        }

        private void DrawPanel()
        {
            Fill(new Rect(0, 0, 560, 534), Ink);
            Fill(new Rect(0, 0, 560, 4), Accent);
            Text(new Rect(30, 18, 430, 42), "Настройки трекера", title, Color.white);
            Text(new Rect(465, 18, 70, 42), "TAB", centered, Muted);
            Text(new Rect(30, 62, 510, 28), Status(), small, Accent);
            Toggle("Принимать OSC", 108, ref draft.enabled);
            Text(new Rect(30, 160, 330, 40), "Входящий UDP-порт", label, Color.white);
            port = GUI.TextField(new Rect(382, 160, 148, 40), port, 5, field);
            Text(new Rect(30, 212, 330, 40), "Тайм-аут касания, мс", label, Color.white);
            timeout = GUI.TextField(new Rect(382, 212, 148, 40), timeout, 5, field);
            Toggle("Инвертировать X", 264, ref draft.invertX);
            Toggle("Инвертировать Y", 316, ref draft.invertY);
            Toggle("Показывать касания и ID", 368, ref draft.debug);
            Text(new Rect(30, 418, 510, 36), message ?? "Пока меню открыто, касания не управляют игрой.",
                small, message == null ? Muted : new Color(1, 0.65f, 0.42f));
            if (Button(new Rect(30, 462, 180, 46), "Отмена", false))
                Show(false);
            if (Button(new Rect(224, 462, 306, 46), "Применить и закрыть", true))
                Apply();
        }

        private void Toggle(string name, float y, ref bool value)
        {
            Text(new Rect(30, y, 335, 40), name, label, Color.white);
            if (Button(new Rect(382, y, 148, 40), value ? "Вкл" : "Выкл", value))
                value = !value;
        }

        private bool Button(Rect rect, string text, bool active)
        {
            Color color = active ? Accent : Slate;
            Fill(rect, rect.Contains(Event.current.mousePosition) ? Color.Lerp(color, Color.white, 0.15f) : color);
            Text(rect, text, centered, active ? Ink : Color.white);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private void DrawContact(int id, Vector2 position)
        {
            var rect = new Rect(position.x - 24, Screen.height - position.y - 20, 48, 40);
            Color color = Color.HSVToRGB(Mathf.Repeat(id * 0.618f, 1), 0.55f, 1);
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 20);
            Text(rect, id.ToString(), centered, Ink);
        }

        private static GUIStyle Style(int size, TextAnchor anchor) =>
            new GUIStyle(GUI.skin.label) { fontSize = size, alignment = anchor, wordWrap = false };

        private static void Text(Rect rect, string text, GUIStyle style, Color color)
        {
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }

        private static void Fill(Rect rect, Color color) =>
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 0);
    }
}
