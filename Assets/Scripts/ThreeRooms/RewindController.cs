using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace ParallaxGame
{
    // RewindController
  
    public class RewindController : MonoBehaviour
    {
        public static RewindController Instance { get; private set; }

        // True while time is running backward for the world.
        public static bool IsRewinding { get; private set; }

        // Other scripts set this to switch the power off (for example at the ending).
        public bool Locked { get; set; }

        // How many times the player has used the power (shown at the end).
        public int TimesUsed { get; private set; }

        [SerializeField] private Transform player;

        [Tooltip("Only objects this close to the player are rewound.")]
        [SerializeField] private float range = 26f;

        [SerializeField] private Material particleMaterial;
        [SerializeField] private Material lineMaterial;
        [SerializeField] private Volume rewindVolume;

        private ParticleSystem sparks;
        private ParticleSystem burst;
        private LineRenderer ring;
        private LineRenderer minuteHand;
        private LineRenderer hourHand;
        private Light auraLight;
        private AudioSource whirr;

        private float intensity;      // 0 = off, 1 = full effect (blends smoothly)
        private float auraCarry;
        private float ringYaw;
        private float minuteYaw;
        private float hourYaw;

        private readonly Color violet = new Color(0.62f, 0.45f, 1f, 1f);
        private readonly Color white = new Color(0.9f, 0.95f, 1f, 1f);

        private void Awake()
        {
            Instance = this;
            IsRewinding = false;

            if (player == null)
            {
                PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
                if (movement != null) player = movement.transform;
            }

            BuildEffects();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
                IsRewinding = false;
            }
        }

        // Is this position close enough to the player to be rewound?
        public bool InRange(Vector3 position)
        {
            if (player == null) return true;
            return (position - player.position).sqrMagnitude <= range * range;
        }

        private void Update()
        {
            bool held =
                (Keyboard.current != null && Keyboard.current.rKey.isPressed) ||
                (Gamepad.current != null && Gamepad.current.buttonSouth.isPressed);

            bool dialogue = ParallaxHUD.Instance != null && ParallaxHUD.Instance.DialogueOpen;
            bool allowed = !Locked && !dialogue;

            bool was = IsRewinding;
            IsRewinding = held && allowed && RewindBody.AnyHistory();

            if (IsRewinding && !was)
            {
                TimesUsed++;
                if (player != null) Burst(player.position + Vector3.down * 0.9f, 60);
            }

            // Blend the effects in and out.
            intensity = Mathf.MoveTowards(intensity, IsRewinding ? 1f : 0f, 4f * Time.deltaTime);

            UpdateEffects();

            if (ParallaxHUD.Instance != null)
            {
                float stored = RewindBody.MostHistorySeconds();
                ParallaxHUD.Instance.SetRewind(IsRewinding, held && allowed && !IsRewinding, stored, intensity);
            }
        }

        // ---------------------------------------------------------------------
        // Effects
        // ---------------------------------------------------------------------

        // A single spark. Called by RewindBody as objects move backward.
        public void Spark(Vector3 position)
        {
            if (sparks == null) return;

            ParticleSystem.EmitParams ep = new ParticleSystem.EmitParams();
            ep.position = position + Random.insideUnitSphere * 0.3f;
            ep.velocity = Random.onUnitSphere * 0.5f + Vector3.up * 0.4f;
            ep.startLifetime = Random.Range(0.5f, 0.9f);
            ep.startSize = Random.Range(0.08f, 0.2f);
            ep.startColor = Color.Lerp(violet, white, Random.value);
            sparks.Emit(ep, 1);
        }

        // A ring of particles flying outward.
        public void Burst(Vector3 position, int count)
        {
            if (burst == null) return;

            for (int i = 0; i < count; i++)
            {
                float angle = Random.value * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), Random.Range(0.1f, 0.6f), Mathf.Sin(angle));

                ParticleSystem.EmitParams ep = new ParticleSystem.EmitParams();
                ep.position = position + Vector3.up * 0.1f;
                ep.velocity = dir * Random.Range(2f, 5f);
                ep.startLifetime = Random.Range(0.5f, 1.0f);
                ep.startSize = Random.Range(0.12f, 0.3f);
                ep.startColor = Color.Lerp(violet, white, Random.value * 0.7f);
                burst.Emit(ep, 1);
            }
        }

        private void UpdateEffects()
        {
            Vector3 feet = player != null ? player.position + Vector3.down * 0.92f : Vector3.zero;

            // Post-processing distortion.
            if (rewindVolume != null)
            {
                rewindVolume.weight = Mathf.MoveTowards(rewindVolume.weight, intensity, 6f * Time.deltaTime);
            }

            // Light.
            if (auraLight != null)
            {
                auraLight.transform.position = feet + Vector3.up * 1.2f;
                auraLight.intensity = intensity * (3.5f + Mathf.Sin(Time.time * 9f) * 0.6f);
            }

            // Sound.
            if (whirr != null)
            {
                whirr.volume = intensity * 0.35f;
                whirr.pitch = 0.9f + intensity * 0.25f;
            }

            // Clock face on the floor.
            bool show = intensity > 0.01f;
            if (ring != null)
            {
                ring.enabled = show;
                minuteHand.enabled = show;
                hourHand.enabled = show;
            }

            if (show)
            {
                // Hands spin BACKWARD (counter-clockwise seen from above).
                ringYaw -= 40f * Time.deltaTime;
                minuteYaw -= 420f * Time.deltaTime;
                hourYaw -= 70f * Time.deltaTime;

                Color c = new Color(violet.r, violet.g, violet.b, intensity * 0.9f);

                SetLine(ring, feet + Vector3.up * 0.06f, ringYaw, c);
                SetLine(minuteHand, feet + Vector3.up * 0.07f, minuteYaw, c);
                SetLine(hourHand, feet + Vector3.up * 0.07f, hourYaw, c);

                // Particles spiral in toward the player.
                auraCarry += 45f * intensity * Time.deltaTime;
                while (auraCarry >= 1f)
                {
                    auraCarry -= 1f;
                    float a = Random.value * Mathf.PI * 2f;
                    Vector3 offset = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 1.8f;

                    ParticleSystem.EmitParams ep = new ParticleSystem.EmitParams();
                    ep.position = feet + offset + Vector3.up * Random.Range(0.1f, 1.8f);
                    ep.velocity = (-offset.normalized * 2.4f) + Vector3.up * 0.8f;
                    ep.startLifetime = 0.7f;
                    ep.startSize = Random.Range(0.08f, 0.16f);
                    ep.startColor = Color.Lerp(violet, white, Random.value);
                    sparks.Emit(ep, 1);
                }
            }
        }

        private void SetLine(LineRenderer line, Vector3 position, float yaw, Color color)
        {
            line.transform.SetPositionAndRotation(position, Quaternion.Euler(90f, yaw, 0f));
            line.startColor = color;
            line.endColor = color;
        }

        private void BuildEffects()
        {
            Gradient fade = new Gradient();
            fade.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0f, 1f) });

            sparks = MakeSystem("Rewind Sparks", 3000, fade);
            burst = MakeSystem("Rewind Burst", 1500, fade);

            // Clock face.
            GameObject ringObject = new GameObject("Rewind Clock Ring");
            ringObject.transform.SetParent(transform, false);
            ring = MakeLine(ringObject, 0.09f, true, 72);
            for (int i = 0; i < 72; i++)
            {
                float a = i / 72f * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 1.7f);
            }

            GameObject minute = new GameObject("Rewind Minute Hand");
            minute.transform.SetParent(transform, false);
            minuteHand = MakeLine(minute, 0.1f, false, 2);
            minuteHand.SetPosition(0, Vector3.zero);
            minuteHand.SetPosition(1, new Vector3(0f, 1.5f, 0f));

            GameObject hour = new GameObject("Rewind Hour Hand");
            hour.transform.SetParent(transform, false);
            hourHand = MakeLine(hour, 0.16f, false, 2);
            hourHand.SetPosition(0, Vector3.zero);
            hourHand.SetPosition(1, new Vector3(0f, 0.95f, 0f));

            // Light.
            GameObject lightObject = new GameObject("Rewind Light");
            lightObject.transform.SetParent(transform, false);
            auraLight = lightObject.AddComponent<Light>();
            auraLight.type = LightType.Point;
            auraLight.color = violet;
            auraLight.range = 8f;
            auraLight.intensity = 0f;
            auraLight.shadows = LightShadows.None;

            // Sound.
            whirr = gameObject.AddComponent<AudioSource>();
            whirr.clip = MakeWhirrClip();
            whirr.loop = true;
            whirr.volume = 0f;
            whirr.spatialBlend = 0f;
            whirr.playOnAwake = false;
            whirr.Play();
        }

        private ParticleSystem MakeSystem(string objectName, int maxParticles, Gradient colorOverLife)
        {
            GameObject go = new GameObject(objectName);
            go.transform.SetParent(transform, false);

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.duration = 5f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = 0.8f;
            main.startSpeed = 0f;
            main.startSize = 0.15f;
            main.maxParticles = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = colorOverLife;

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particleMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Play();
            return ps;
        }

        private LineRenderer MakeLine(GameObject go, float width, bool loop, int points)
        {
            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = loop;
            line.positionCount = points;
            line.widthMultiplier = width;
            line.alignment = LineAlignment.TransformZ;
            line.sharedMaterial = lineMaterial;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            return line;
        }

        // A looping "time whirr": a low tone with a slow wobble and soft ticks.
        // It is built from maths so no audio files are needed.
        private AudioClip MakeWhirrClip()
        {
            int sampleRate = 44100;
            int length = sampleRate * 2;
            float[] data = new float[length];
            float phase = 0f;

            for (int i = 0; i < length; i++)
            {
                float t = i / (float)sampleRate;

                // 220 Hz with a 1.5 Hz wobble: whole cycles fit in 2 s so it loops cleanly.
                float freq = 220f + 50f * Mathf.Sin(2f * Mathf.PI * 1.5f * t);
                phase += 2f * Mathf.PI * freq / sampleRate;

                float tone = Mathf.Sin(phase) * 0.35f + Mathf.Sin(phase * 2.01f) * 0.12f;

                // Eight soft ticks in two seconds (like a clock running backward).
                float tickTime = (t * 4f) % 1f;
                float tick = Mathf.Exp(-tickTime * 38f) * Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.35f;

                data[i] = (tone + tick) * 0.7f;
            }

            AudioClip clip = AudioClip.Create("TimeWhirr", length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
