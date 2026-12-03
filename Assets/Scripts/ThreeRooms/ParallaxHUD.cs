using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ParallaxGame
{
    // ParallaxHUD
    // -------------------------------------------------------------------------
    // Draws all the on-screen text for the three-room game:
    //   * Objective and hint (top-left)
    //   * Time-reversal meter and status (top-right)
    //   * Interaction prompt (bottom-centre)
    //   * Dialogue box with typewriter text (bottom-centre)
    //   * Controls reminder (bottom-left)
    //   * Room banner, toast messages, fades, violet rewind tint, ending screen
    //
    // The whole interface is built from code when the game starts, so the scene
    // only needs one object with this script on it.
    public class ParallaxHUD : MonoBehaviour
    {
        public static ParallaxHUD Instance { get; private set; }

        // True while a dialogue box is on screen.
        public bool DialogueOpen { get; private set; }

        // The frame a dialogue last closed (stops one key press doing two things).
        public int LastDialogueCloseFrame { get; private set; } = -10;

        // True once the ending screen is showing.
        public bool EndingShown { get; private set; }

        private Text objectiveText, hintText, promptText;
        private GameObject promptPanel;
        private Text rewindTitle, rewindStatus;
        private RectTransform meterFill;
        private Image tint, fade;
        private Text toastTitle, toastBody;
        private GameObject toastPanel;
        private Text bannerTitle, bannerSub;
        private CanvasGroup bannerGroup;
        private GameObject dialoguePanel;
        private Text dialogueSpeaker, dialogueBody, dialogueHint;
        private GameObject endingPanel;
        private GameObject controlsPanel, objectivePanel;
        private Text endingTitle, endingBody, endingStats;

        private float toastTimer, bannerTimer;
        private float fadeTarget, fadeSpeed = 1.5f;

        // Dialogue state.
        private string[] lines;
        private int lineIndex;
        private string fullLine = "";
        private float revealed;
        private Action onDialogueDone;
        private float pauseTimer;
        private float charBudget;
        private AudioSource blipSource;
        private AudioClip blipClip;
        private int blipCount;
        private string currentSpeaker = "";
        private Image whiteFlash;
        private float whiteTarget;
        private float whiteSpeed = 1f;

        private void Awake()
        {
            Instance = this;
            DialogueOpen = false;
            EndingShown = false;
            Time.timeScale = 1f;   // never start a scene frozen
            BuildUI();
            BuildBlip();
            fade.color = new Color(0f, 0f, 0f, 1f);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            // Toast and banner timers.
            if (toastTimer > 0f)
            {
                toastTimer -= Time.unscaledDeltaTime;
                if (toastTimer <= 0f) toastPanel.SetActive(false);
            }

            if (bannerTimer > 0f)
            {
                bannerTimer -= Time.unscaledDeltaTime;
                float a = Mathf.Clamp01(Mathf.Min(bannerTimer, 4f - bannerTimer) * 1.5f);
                bannerGroup.alpha = a;
                if (bannerTimer <= 0f) bannerGroup.alpha = 0f;
            }

            // Screen fade.
            float alpha = Mathf.MoveTowards(fade.color.a, fadeTarget, fadeSpeed * Time.unscaledDeltaTime);
            fade.color = new Color(0f, 0f, 0f, alpha);

            float whiteAlpha = Mathf.MoveTowards(whiteFlash.color.a, whiteTarget, whiteSpeed * Time.unscaledDeltaTime);
            whiteFlash.color = new Color(1f, 1f, 1f, whiteAlpha);

            // Dialogue typewriter + advancing.
            if (DialogueOpen)
            {
                if (revealed < fullLine.Length)
                {
                    if (pauseTimer > 0f)
                    {
                        pauseTimer -= Time.unscaledDeltaTime;
                    }
                    else
                    {
                        charBudget += 55f * Time.unscaledDeltaTime;

                        while (charBudget >= 1f && revealed < fullLine.Length)
                        {
                            charBudget -= 1f;
                            int index = Mathf.FloorToInt(revealed);
                            revealed += 1f;

                            PlayBlip(fullLine[index]);
                            pauseTimer = PauseAfter(index);

                            if (pauseTimer > 0f)
                            {
                                charBudget = 0f;
                                break;
                            }
                        }

                        dialogueBody.text = fullLine.Substring(0, Mathf.Min(fullLine.Length, Mathf.FloorToInt(revealed)));
                    }
                }

                if (AdvancePressed())
                {
                    if (revealed < fullLine.Length)
                    {
                        revealed = fullLine.Length;
                        dialogueBody.text = fullLine;
                    }
                    else
                    {
                        NextLine();
                    }
                }
            }
        }

        // Pause lengths at punctuation, so lines are read with a natural rhythm.
        private float PauseAfter(int index)
        {
            char c = fullLine[index];
            char next = index + 1 < fullLine.Length ? fullLine[index + 1] : ' ';

            if (c == '.' && next == '.') return 0.17f;                  // inside an ellipsis
            if (c == '.' || c == '!' || c == '?') return 0.32f;         // end of a sentence
            if (c == ',' || c == ';' || c == ':') return 0.17f;         // a breath
            return 0f;
        }

        // A soft typing tick on every other letter.
        private void PlayBlip(char c)
        {
            if (blipSource == null || blipClip == null || char.IsWhiteSpace(c)) return;

            blipCount++;
            if (blipCount % 2 != 0) return;

            blipSource.pitch = UnityEngine.Random.Range(0.92f, 1.12f);
            blipSource.PlayOneShot(blipClip, 0.16f);
        }

        // The tick sound is made from maths, so no audio file is needed.
        private void BuildBlip()
        {
            blipSource = gameObject.AddComponent<AudioSource>();
            blipSource.playOnAwake = false;
            blipSource.spatialBlend = 0f;

            int rate = 44100;
            int length = Mathf.RoundToInt(rate * 0.05f);
            float[] data = new float[length];
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float envelope = Mathf.Exp(-t * 70f);
                data[i] = (Mathf.Sin(2f * Mathf.PI * 520f * t) * 0.7f + Mathf.Sin(2f * Mathf.PI * 1040f * t) * 0.2f) * envelope;
            }

            blipClip = AudioClip.Create("DialogueBlip", length, 1, rate, false);
            blipClip.SetData(data, 0);
        }

        private bool AdvancePressed()
        {
            bool key = Keyboard.current != null &&
                       (Keyboard.current.spaceKey.wasPressedThisFrame ||
                        Keyboard.current.enterKey.wasPressedThisFrame ||
                        Keyboard.current.eKey.wasPressedThisFrame);

            bool pad = Gamepad.current != null &&
                       (Gamepad.current.buttonWest.wasPressedThisFrame ||
                        Gamepad.current.startButton.wasPressedThisFrame);

            return key || pad;
        }

        // ---------------------------------------------------------------------
        // Public API
        // ---------------------------------------------------------------------

        public void SetObjective(string text)
        {
            objectiveText.text = string.IsNullOrEmpty(text) ? "" : "Objective: " + text;
            RefreshObjectivePanel();
        }

        public void SetHint(string text)
        {
            hintText.text = text ?? "";
            RefreshObjectivePanel();
        }

        // Shows the objective panel only when it has text (no empty black bar).
        private void RefreshObjectivePanel()
        {
            bool any = !string.IsNullOrEmpty(objectiveText.text) || !string.IsNullOrEmpty(hintText.text);
            objectivePanel.SetActive(any);
        }

        public void ShowPrompt(string text)
        {
            if (DialogueOpen || EndingShown)
            {
                promptPanel.SetActive(false);
                return;
            }

            promptText.text = "[E / X]  " + text;
            promptPanel.SetActive(true);
        }

        public void HidePrompt()
        {
            promptPanel.SetActive(false);
        }

        public void Toast(string title, string body, float seconds)
        {
            toastTitle.text = title;
            toastBody.text = body;
            toastPanel.SetActive(true);
            toastTimer = seconds;
        }

        // Big room name that fades in and out.
        public void Banner(string title, string subtitle)
        {
            bannerTitle.text = title;
            bannerSub.text = subtitle;
            bannerTimer = 4f;
        }

        // Fades the white overlay toward an opacity (0 = clear, 1 = blinding white).
        public void SetWhite(float targetAlpha, float speed)
        {
            whiteTarget = targetAlpha;
            whiteSpeed = speed;
        }

        // A rising, swelling tone for the blinding light (made from maths; no audio file).
        public void PlaySwell()
        {
            if (blipSource == null) return;

            int rate = 44100;
            int length = rate * 4;
            float[] data = new float[length];
            float phase = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float k = t / 4f;
                float freq = Mathf.Lerp(140f, 1100f, k * k);
                phase += 2f * Mathf.PI * freq / rate;
                float envelope = Mathf.Pow(k, 1.6f) * (1f - Mathf.Clamp01((t - 3.4f) / 0.6f));
                data[i] = (Mathf.Sin(phase) * 0.5f + Mathf.Sin(phase * 1.5f) * 0.25f + Mathf.Sin(phase * 2.01f) * 0.15f) * envelope;
            }

            AudioClip swell = AudioClip.Create("LightSwell", length, 1, rate, false);
            swell.SetData(data, 0);
            blipSource.pitch = 1f;
            blipSource.PlayOneShot(swell, 0.7f);
        }

        public void Fade(float targetAlpha, float speed)
        {
            fadeTarget = targetAlpha;
            fadeSpeed = speed;
        }

        // Shows a dialogue. The player cannot move until it is finished.
        public void ShowDialogue(string speaker, string[] dialogueLines, Action done)
        {
            if (dialogueLines == null || dialogueLines.Length == 0)
            {
                if (done != null) done();
                return;
            }

            lines = dialogueLines;
            lineIndex = -1;
            onDialogueDone = done;
            dialogueSpeaker.text = speaker ?? "";
            currentSpeaker = speaker ?? "";
            dialogueSpeaker.gameObject.SetActive(!string.IsNullOrEmpty(speaker));

            DialogueOpen = true;
            Time.timeScale = 0f;   // the world holds still while he thinks (rewind history does not run out)
            PlayerMovement.InputLocked = true;
            dialoguePanel.SetActive(true);
            controlsPanel.SetActive(false);   // the dialogue box takes this space
            promptPanel.SetActive(false);
            NextLine();
        }

        private void NextLine()
        {
            lineIndex++;

            if (lineIndex >= lines.Length)
            {
                dialoguePanel.SetActive(false);
                if (!EndingShown) controlsPanel.SetActive(true);
                DialogueOpen = false;
                Time.timeScale = 1f;   // time resumes
                LastDialogueCloseFrame = Time.frameCount;
                if (!EndingShown) PlayerMovement.InputLocked = false;

                Action done = onDialogueDone;
                onDialogueDone = null;
                if (done != null) done();
                return;
            }

            string raw = lines[lineIndex];
            int bar = raw.IndexOf('|');
            if (bar > 0 && bar < 24)
            {
                // "Name|text": this line is spoken aloud by that person.
                dialogueSpeaker.text = raw.Substring(0, bar);
                dialogueSpeaker.gameObject.SetActive(true);
                fullLine = raw.Substring(bar + 1);
                dialogueBody.fontStyle = FontStyle.Normal;
            }
            else
            {
                dialogueSpeaker.text = currentSpeaker;
                dialogueSpeaker.gameObject.SetActive(!string.IsNullOrEmpty(currentSpeaker));
                fullLine = raw;
                dialogueBody.fontStyle = string.IsNullOrEmpty(currentSpeaker) ? FontStyle.Italic : FontStyle.Normal;
            }
            revealed = 0f;
            pauseTimer = 0f;
            charBudget = 0f;
            dialogueBody.text = "";
            dialogueHint.text = lineIndex == lines.Length - 1 ? "[E / X / Space]  Close" : "[E / X / Space]  Continue";
        }

        // Rewind meter. Called every frame by RewindController.
        public void SetRewind(bool active, bool heldButNothing, float storedSeconds, float intensity)
        {
            tint.color = new Color(0.5f, 0.35f, 1f, 0.16f * intensity);

            float fill = Mathf.Clamp01(storedSeconds / 8f);
            meterFill.anchorMax = new Vector2(fill, 1f);

            if (active)
            {
                rewindStatus.text = "REWINDING...  " + storedSeconds.ToString("0.0") + "s stored";
                rewindStatus.color = new Color(0.85f, 0.78f, 1f);
            }
            else if (heldButNothing)
            {
                rewindStatus.text = "Nothing to rewind";
                rewindStatus.color = new Color(1f, 0.8f, 0.5f);
            }
            else
            {
                rewindStatus.text = "READY   [Hold R / A]";
                rewindStatus.color = Color.white;
            }
        }

        public void ShowEnding(string title, string body, string stats)
        {
            EndingShown = true;
            PlayerMovement.InputLocked = true;
            endingTitle.text = title;
            endingBody.text = body;
            endingStats.text = stats;
            endingPanel.SetActive(true);
            controlsPanel.SetActive(false);
            promptPanel.SetActive(false);
        }

        // ---------------------------------------------------------------------
        // Building the interface from code
        // ---------------------------------------------------------------------
        private void BuildUI()
        {
            GameObject canvasObject = new GameObject("Parallax HUD Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Transform root = canvasObject.transform;

            // Violet rewind tint (full screen).
            tint = Panel("Rewind Tint", root, new Vector2(0, 0), new Vector2(1, 1), new Color(0.5f, 0.35f, 1f, 0f));
            Stretch(tint.rectTransform);

            // Objective (top-left).
            Image objPanel = Panel("Objective Panel", root, new Vector2(0, 1), new Vector2(0, 1), new Color(0f, 0f, 0f, 0.78f));
            Place(objPanel.rectTransform, new Vector2(0, 1), new Vector2(24, -24), new Vector2(860, 150));
            objectivePanel = objPanel.gameObject;
            objectiveText = Label("Objective", objPanel.transform, 36, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            objectiveText.rectTransform.anchorMin = new Vector2(0f, 0.42f);
            objectiveText.rectTransform.anchorMax = new Vector2(1f, 1f);
            objectiveText.rectTransform.offsetMin = new Vector2(22, 0);
            objectiveText.rectTransform.offsetMax = new Vector2(-22, -8);
            hintText = Label("Hint", objPanel.transform, 26, TextAnchor.MiddleLeft, new Color(1f, 0.92f, 0.5f), FontStyle.Normal);
            hintText.rectTransform.anchorMin = new Vector2(0f, 0f);
            hintText.rectTransform.anchorMax = new Vector2(1f, 0.42f);
            hintText.rectTransform.offsetMin = new Vector2(22, 6);
            hintText.rectTransform.offsetMax = new Vector2(-22, 0);

            // Rewind panel (top-right).
            Image timePanel = Panel("Rewind Panel", root, new Vector2(1, 1), new Vector2(1, 1), new Color(0f, 0f, 0f, 0.78f));
            Place(timePanel.rectTransform, new Vector2(1, 1), new Vector2(-24, -24), new Vector2(520, 150));
            rewindTitle = Label("Rewind Title", timePanel.transform, 26, TextAnchor.UpperLeft, new Color(0.75f, 0.65f, 1f), FontStyle.Bold);
            rewindTitle.text = "TIME REVERSAL";
            Fill(rewindTitle.rectTransform, new Vector2(20, 0), new Vector2(-20, -12));
            rewindStatus = Label("Rewind Status", timePanel.transform, 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            Fill(rewindStatus.rectTransform, new Vector2(20, 40), new Vector2(-20, -44));

            Image meterBack = Panel("Meter Back", timePanel.transform, new Vector2(0, 0), new Vector2(1, 0), new Color(0.15f, 0.12f, 0.25f, 1f));
            meterBack.rectTransform.pivot = new Vector2(0.5f, 0f);
            meterBack.rectTransform.anchoredPosition = new Vector2(0, 14);
            meterBack.rectTransform.sizeDelta = new Vector2(-40, 20);
            Image meterImage = Panel("Meter Fill", meterBack.transform, new Vector2(0, 0), new Vector2(1, 1), new Color(0.65f, 0.5f, 1f, 1f));
            meterFill = meterImage.rectTransform;
            meterFill.offsetMin = Vector2.zero;
            meterFill.offsetMax = Vector2.zero;

            // Controls (bottom-left).
            Image ctrlPanel = Panel("Controls Panel", root, new Vector2(0, 0), new Vector2(0, 0), new Color(0f, 0f, 0f, 0.72f));
            Place(ctrlPanel.rectTransform, new Vector2(0, 0), new Vector2(24, 24), new Vector2(640, 200));
            controlsPanel = ctrlPanel.gameObject;
            Text controls = Label("Controls", ctrlPanel.transform, 26, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            controls.text =
                "WASD / Left Stick:  Move\n" +
                "E / X (Square):  Interact\n" +
                "Hold R / A (Cross):  Reverse Time\n" +
                "Backspace / Select:  Restart Room";
            Fill(controls.rectTransform, new Vector2(20, 10), new Vector2(-20, -10));

            // Prompt (bottom-centre).
            Image prompt = Panel("Prompt Panel", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0f, 0f, 0f, 0.82f));
            Place(prompt.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 250), new Vector2(760, 80));
            promptText = Label("Prompt", prompt.transform, 36, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            Fill(promptText.rectTransform, new Vector2(10, 5), new Vector2(-10, -5));
            promptPanel = prompt.gameObject;
            promptPanel.SetActive(false);

            // Toast (top-centre).
            Image toast = Panel("Toast Panel", root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Color(0.06f, 0.04f, 0.16f, 0.92f));
            Place(toast.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -200), new Vector2(980, 140));
            toastTitle = Label("Toast Title", toast.transform, 46, TextAnchor.UpperCenter, new Color(0.85f, 0.78f, 1f), FontStyle.Bold);
            Fill(toastTitle.rectTransform, new Vector2(10, 40), new Vector2(-10, -8));
            toastBody = Label("Toast Body", toast.transform, 28, TextAnchor.LowerCenter, Color.white, FontStyle.Normal);
            Fill(toastBody.rectTransform, new Vector2(10, 10), new Vector2(-10, -70));
            toastPanel = toast.gameObject;
            toastPanel.SetActive(false);

            // Banner (centre).
            GameObject bannerObject = new GameObject("Banner", typeof(RectTransform), typeof(CanvasGroup));
            bannerObject.transform.SetParent(root, false);
            RectTransform bannerRect = bannerObject.GetComponent<RectTransform>();
            Place(bannerRect, new Vector2(0.5f, 0.5f), new Vector2(0, 120), new Vector2(1500, 220));
            bannerGroup = bannerObject.GetComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerTitle = Label("Banner Title", bannerObject.transform, 84, TextAnchor.UpperCenter, Color.white, FontStyle.Bold);
            Fill(bannerTitle.rectTransform, new Vector2(0, 70), new Vector2(0, 0));
            bannerSub = Label("Banner Sub", bannerObject.transform, 36, TextAnchor.LowerCenter, new Color(0.85f, 0.8f, 1f), FontStyle.Italic);
            Fill(bannerSub.rectTransform, new Vector2(0, 0), new Vector2(0, -150));

            // Dialogue (bottom-centre).
            Image dialogueBorder = Panel("Dialogue Panel", root, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.55f, 0.42f, 1f, 0.9f));
            Place(dialogueBorder.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(1320, 250));
            Image dialogueInner = Panel("Dialogue Inner", dialogueBorder.transform, new Vector2(0, 0), new Vector2(1, 1), new Color(0.03f, 0.03f, 0.08f, 0.96f));
            dialogueInner.rectTransform.offsetMin = new Vector2(4, 4);
            dialogueInner.rectTransform.offsetMax = new Vector2(-4, -4);
            dialogueSpeaker = Label("Speaker", dialogueInner.transform, 30, TextAnchor.UpperLeft, new Color(1f, 0.85f, 0.45f), FontStyle.Bold);
            Fill(dialogueSpeaker.rectTransform, new Vector2(34, 0), new Vector2(-34, -16));
            dialogueBody = Label("Dialogue Body", dialogueInner.transform, 40, TextAnchor.MiddleLeft, Color.white, FontStyle.Italic);
            Fill(dialogueBody.rectTransform, new Vector2(34, 50), new Vector2(-34, -52));
            dialogueHint = Label("Dialogue Hint", dialogueInner.transform, 24, TextAnchor.LowerRight, new Color(0.8f, 0.8f, 0.9f), FontStyle.Normal);
            Fill(dialogueHint.rectTransform, new Vector2(34, 12), new Vector2(-34, -200));
            dialoguePanel = dialogueBorder.gameObject;
            dialoguePanel.SetActive(false);

            // Ending screen.
            Image end = Panel("Ending Panel", root, new Vector2(0, 0), new Vector2(1, 1), new Color(0.02f, 0.02f, 0.07f, 0.94f));
            Stretch(end.rectTransform);
            endingTitle = Label("Ending Title", end.transform, 110, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            Place(endingTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 190), new Vector2(1700, 160));
            endingBody = Label("Ending Body", end.transform, 44, TextAnchor.MiddleCenter, new Color(0.85f, 0.8f, 1f), FontStyle.Italic);
            Place(endingBody.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(1500, 200));
            endingStats = Label("Ending Stats", end.transform, 36, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            Place(endingStats.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(1500, 120));
            Text again = Label("Ending Again", end.transform, 30, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.5f), FontStyle.Normal);
            again.text = "Press F5 to play again";
            Place(again.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -300), new Vector2(1200, 60));
            endingPanel = end.gameObject;
            endingPanel.SetActive(false);

            // Fade (on top of everything).
            fade = Panel("Fade", root, new Vector2(0, 0), new Vector2(1, 1), new Color(0f, 0f, 0f, 0f));
            Stretch(fade.rectTransform);

            // A white overlay for the blinding light at the end of the game.
            whiteFlash = Panel("White Flash", root, new Vector2(0, 0), new Vector2(1, 1), new Color(1f, 1f, 1f, 0f));
            Stretch(whiteFlash.rectTransform);

            // The objective panel stays hidden until there is something to show.
            objectivePanel.SetActive(false);
        }

        // --- small UI helpers ------------------------------------------------
        private Image Panel(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            image.rectTransform.anchorMin = anchorMin;
            image.rectTransform.anchorMax = anchorMax;
            return image;
        }

        private Text Label(string objectName, Transform parent, int size, TextAnchor alignment, Color color, FontStyle style)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(parent, false);

            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            Outline outline = go.GetComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            outline.effectDistance = new Vector2(2f, -2f);
            return text;
        }

        private void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void Fill(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
