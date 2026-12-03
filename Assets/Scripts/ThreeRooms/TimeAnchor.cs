using System.Collections.Generic;
using UnityEngine;

namespace ParallaxGame
{
    // TimeAnchor
    // -------------------------------------------------------------------------
    // Marks an object (like the Lecture Hall cart) that time reversal cannot touch.
    //
    //   * It always looks different: steel body, pale ice-white glowing trim and a
    //     floating padlock. Everything rewindable in the game is wood, brass or
    //     violet-lit, so the ice-white glow becomes "this ignores rewinding".
    //     The glow breathes slowly, like a held breath.
    //
    //   * When the player holds the rewind button while near it, the glow flares,
    //     flickers and a dull buzz plays. The first time, the player thinks out loud
    //     about why. Later attempts show a short reminder instead.
    public class TimeAnchor : MonoBehaviour
    {
        [SerializeField] private string objectName = "cart";

        [Tooltip("How close the player must be for a rewind attempt to count as trying it on this object.")]
        [SerializeField] private float noticeDistance = 14f;

        [SerializeField] private string[] firstTimeLines = new string[]
        {
            "Nothing. I'm reaching for the cart and there's nothing to grab. It's like pulling on a wall.",
            "Ice-white trim. Steel, not wood. Everything else in this house remembers where it was. This doesn't.",
            "Someone built it to stand outside of time. Whatever I do, the cart keeps its own schedule.",
            "The stompers will still rewind. The cart won't. I'll have to ride it, and fix the stompers instead."
        };

        [SerializeField] private string reminderTitle = "The cart is anchored in time";
        [SerializeField] private string reminderBody = "Rewinding can't move it. The stompers still obey.";

        private static bool explainedOnce;

        // Reset between play sessions (it is static).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            explainedOnce = false;
        }

        private Transform player;
        private Renderer[] glowRenderers;
        private Color[] baseEmission;
        private Light[] lights;
        private float[] baseLightIntensity;
        private MaterialPropertyBlock block;
        private AudioSource audioSource;
        private AudioClip denyClip;
        private bool wasRewinding;
        private float denyUntil;
        private float lastDeny = -99f;

        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        private void Start()
        {
            PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
            if (movement != null) player = movement.transform;

            block = new MaterialPropertyBlock();

            List<Renderer> list = new List<Renderer>();
            List<Color> colors = new List<Color>();
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                Material m = r.sharedMaterial;
                if (m != null && m.name.Contains("glowAnchor") && m.HasProperty(EmissionId))
                {
                    list.Add(r);
                    colors.Add(m.GetColor(EmissionId));
                }
            }
            glowRenderers = list.ToArray();
            baseEmission = colors.ToArray();

            lights = GetComponentsInChildren<Light>();
            baseLightIntensity = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) baseLightIntensity[i] = lights[i].intensity;

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            denyClip = MakeDenyClip();
        }

        private void Update()
        {
            bool rewinding = RewindController.IsRewinding;

            // A new press of the rewind button, close to the object.
            if (rewinding && !wasRewinding && player != null &&
                Vector3.Distance(player.position, transform.position) <= noticeDistance)
            {
                Deny();
            }
            wasRewinding = rewinding;

            Animate();
        }

        private void Deny()
        {
            if (Time.unscaledTime - lastDeny < 1.5f) return;
            lastDeny = Time.unscaledTime;
            denyUntil = Time.unscaledTime + 1.3f;

            if (audioSource != null && denyClip != null) audioSource.PlayOneShot(denyClip, 0.6f);

            ParallaxHUD hud = ParallaxHUD.Instance;
            if (hud == null) return;

            if (!explainedOnce)
            {
                explainedOnce = true;
                hud.ShowDialogue("", firstTimeLines, null);
            }
            else
            {
                hud.Toast(reminderTitle, reminderBody, 3f);
            }
        }

        // Slow breathing normally; a hard flare and flicker right after a refusal.
        private void Animate()
        {
            float breathe = 0.82f + 0.18f * Mathf.Sin(Time.unscaledTime * 1.6f);
            float k = breathe;

            float left = denyUntil - Time.unscaledTime;
            if (left > 0f)
            {
                float flicker = Mathf.Sin(Time.unscaledTime * 55f) > 0f ? 1f : 0.25f;
                k = Mathf.Lerp(breathe, 2.6f * flicker, Mathf.Clamp01(left / 1.3f));
            }

            for (int i = 0; i < glowRenderers.Length; i++)
            {
                if (glowRenderers[i] == null) continue;
                glowRenderers[i].GetPropertyBlock(block);
                block.SetColor(EmissionId, baseEmission[i] * k);
                glowRenderers[i].SetPropertyBlock(block);
            }

            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] != null) lights[i].intensity = baseLightIntensity[i] * k;
            }
        }

        // A short, dull, falling buzz: "the power is not there".
        private static AudioClip MakeDenyClip()
        {
            int rate = 44100;
            int length = (int)(rate * 0.38f);
            float[] data = new float[length];
            float phase = 0f;
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)rate;
                float freq = Mathf.Lerp(190f, 70f, t / 0.38f);
                phase += 2f * Mathf.PI * freq / rate;
                float square = Mathf.Sign(Mathf.Sin(phase)) * 0.35f + Mathf.Sin(phase) * 0.35f;
                float envelope = Mathf.Clamp01(1f - t / 0.38f) * Mathf.Clamp01(t / 0.01f);
                float gate = Mathf.Sin(t * 2f * Mathf.PI * 22f) > -0.3f ? 1f : 0.3f;
                data[i] = square * envelope * gate;
            }

            AudioClip clip = AudioClip.Create("AnchorDeny", length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
