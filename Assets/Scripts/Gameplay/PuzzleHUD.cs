using UnityEngine;
using UnityEngine.UI;

// PuzzleHUD
// -----------------------------------------------------------------------------
// Draws all the on-screen text for the puzzle:
//   * The four instruction lines (top-left)
//   * Hints like "The door closed! Hold R to reverse time." (top-centre)
//   * The rewind status (bottom-centre)
//   * A soft purple tint while time is rewinding
//
// The "Prototype Complete!" message is drawn by ExitZone.
//
// To keep the scene simple, this script builds its own Canvas and Text objects
// when the game starts. Just add this script to one empty object.
public class PuzzleHUD : MonoBehaviour
{
    // Lets other scripts find the HUD. It is null if the scene has none.
    public static PuzzleHUD Instance { get; private set; }

    // True once the Player has reached the exit.
    public bool IsComplete { get; private set; }

    private Text messageText;
    private Text statusText;
    private Image tintImage;
    private float messageTimer;

    private void Awake()
    {
        Instance = this;
        BuildUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        // Hide the hint message after its time runs out.
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f)
            {
                messageText.text = "";
            }
        }
    }

    // Shows a hint message for a few seconds.
    public void ShowMessage(string text, float seconds)
    {
        if (IsComplete)
        {
            return;
        }

        messageText.text = text;
        messageTimer = seconds;
    }

    // Called by ExitZone when the puzzle is finished.
    public void MarkComplete()
    {
        IsComplete = true;
        messageText.text = "";
        statusText.text = "";
        tintImage.color = new Color(0.5f, 0.4f, 1f, 0f);
    }

    // Updates the rewind display. Called every frame by TimeRewindController.
    public void SetRewindState(bool buttonHeld, bool rewinding, float secondsAvailable)
    {
        if (IsComplete)
        {
            return;
        }

        if (rewinding)
        {
            statusText.text = "REWINDING...  " + secondsAvailable.ToString("0.0") + "s of history left";
            tintImage.color = new Color(0.5f, 0.4f, 1f, 0.18f);
        }
        else if (buttonHeld)
        {
            statusText.text = "Nothing left to rewind";
            tintImage.color = new Color(0.5f, 0.4f, 1f, 0f);
        }
        else
        {
            statusText.text = "";
            tintImage.color = new Color(0.5f, 0.4f, 1f, 0f);
        }
    }

    // ---------------------------------------------------------------------
    // Everything below just creates the user interface objects.
    // ---------------------------------------------------------------------
    private void BuildUI()
    {
        // The Canvas is the surface that all UI is drawn on.
        GameObject canvasObject = new GameObject("Puzzle HUD Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        // Scale the UI so it looks the same on any screen size.
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Purple tint that covers the screen while rewinding.
        tintImage = MakeImage("Rewind Tint", canvasObject.transform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.5f, 0.4f, 1f, 0f));
        tintImage.rectTransform.offsetMin = Vector2.zero;
        tintImage.rectTransform.offsetMax = Vector2.zero;

        // Instruction panel (top-right, so it does not overlap the OpeningDialogue controls box) with the four lines you asked for.
        Image panel = MakeImage("Instructions Panel", canvasObject.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Color(0f, 0f, 0f, 0.8f));
        panel.rectTransform.pivot = new Vector2(1f, 1f);
        panel.rectTransform.anchoredPosition = new Vector2(-24f, -24f);
        panel.rectTransform.sizeDelta = new Vector2(900f, 250f);

        Text instructions = MakeText("Instructions", panel.transform, 36, TextAnchor.MiddleLeft, Color.white);
        instructions.rectTransform.anchorMin = Vector2.zero;
        instructions.rectTransform.anchorMax = Vector2.one;
        instructions.rectTransform.offsetMin = new Vector2(24f, 12f);
        instructions.rectTransform.offsetMax = new Vector2(-24f, -12f);
        instructions.text =
            "WASD / Left Stick: Move\n" +
            "Press the Button\n" +
            "Hold R / Controller South Button: Reverse Time\n" +
            "Reach the Exit";

        // Hint message (top-centre, below the panel).
        messageText = MakeText("Hint Message", canvasObject.transform, 48, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.4f));
        messageText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        messageText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        messageText.rectTransform.pivot = new Vector2(0.5f, 1f);
        messageText.rectTransform.anchoredPosition = new Vector2(0f, -300f);
        messageText.rectTransform.sizeDelta = new Vector2(1500f, 90f);
        messageText.text = "";

        // Rewind status (bottom-centre).
        statusText = MakeText("Rewind Status", canvasObject.transform, 52, TextAnchor.MiddleCenter, new Color(0.8f, 0.75f, 1f));
        statusText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        statusText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        statusText.rectTransform.pivot = new Vector2(0.5f, 0f);
        statusText.rectTransform.anchoredPosition = new Vector2(0f, 60f);
        statusText.rectTransform.sizeDelta = new Vector2(1500f, 100f);
        statusText.text = "";
    }

    // Creates a coloured rectangle.
    private Image MakeImage(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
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

    // Creates a piece of text with a black outline so it is easy to read.
    private Text MakeText(string objectName, Transform parent, int fontSize, TextAnchor alignment, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);

        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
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
}
