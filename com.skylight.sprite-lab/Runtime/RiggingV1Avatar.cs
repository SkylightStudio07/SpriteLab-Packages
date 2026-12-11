using System.Collections;
using UnityEngine;

namespace SpriteLab.RiggingV1
{
    public sealed class RiggingV1Avatar : MonoBehaviour
    {
        [Header("Expression layers")]
        [SerializeField] private SpriteRenderer[] openEyes = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer[] closedEyes = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer mouthOpen;
        [SerializeField] private SpriteRenderer mouthClosed;
        [Tooltip("웃는 눈(eye_smile) 레이어. 웃는 동안에는 뜬 눈·감은 눈 대신 이것만 보인다")]
        [SerializeField] private SpriteRenderer[] smileEyes = new SpriteRenderer[0];
        [SerializeField, Range(0f, 1f)] private float eyeSmileAmount;

        [Header("Automatic preview")]
        [SerializeField] private bool automaticBlink = true;
        [SerializeField] private Vector2 blinkInterval = new Vector2(2.5f, 5.5f);
        [SerializeField] private float blinkDuration = 0.12f;
        [SerializeField] private bool automaticLipSync;
        [SerializeField, Range(0f, 1f)] private float mouthOpenAmount;

        [Header("Hair sway")]
        [SerializeField] private Transform[] hairParts = new Transform[0];
        [SerializeField] private float hairAngle = 2.5f;
        [SerializeField] private float hairSpeed = 1.4f;

        [Header("Equipment and cloth idle")]
        [SerializeField] private Transform[] equipmentParts = new Transform[0];
        [SerializeField] private Transform[] clothParts = new Transform[0];
        [SerializeField, Range(0f, 2f)] private float equipmentAngle = 0.75f;
        [SerializeField, Range(0f, 2f)] private float clothAngle = 0.55f;

        private Quaternion[] hairRest = new Quaternion[0];
        private Quaternion[] equipmentRest = new Quaternion[0];
        private Quaternion[] clothRest = new Quaternion[0];
        private Coroutine blinkRoutine;
        private float eyeOpenAmount = 1f;

        public void Configure(
            SpriteRenderer[] eyesOpen,
            SpriteRenderer[] eyesClosed,
            SpriteRenderer openMouth,
            SpriteRenderer closedMouth,
            Transform[] hair,
            Transform[] equipment = null,
            Transform[] cloth = null,
            SpriteRenderer[] eyesSmile = null)
        {
            openEyes = eyesOpen ?? new SpriteRenderer[0];
            closedEyes = eyesClosed ?? new SpriteRenderer[0];
            smileEyes = eyesSmile ?? new SpriteRenderer[0];
            eyeSmileAmount = 0f;
            mouthOpen = openMouth;
            mouthClosed = closedMouth;
            hairParts = hair ?? new Transform[0];
            equipmentParts = equipment ?? new Transform[0];
            clothParts = cloth ?? new Transform[0];
            CacheRestPose();
            SetEyeOpen(1f);
            SetMouthOpen(0f);
        }

        public void ApplyPreviewSettings(
            bool blink,
            Vector2 interval,
            float duration,
            bool lipSync,
            float mouthAmount,
            float hairSwayAngle,
            float hairSwaySpeed,
            float equipmentSwayAngle,
            float clothSwayAngle)
        {
            automaticBlink = blink;
            blinkInterval = new Vector2(Mathf.Max(0.1f, interval.x), Mathf.Max(Mathf.Max(0.1f, interval.x), interval.y));
            blinkDuration = Mathf.Max(0.02f, duration);
            automaticLipSync = lipSync;
            mouthOpenAmount = Mathf.Clamp01(mouthAmount);
            hairAngle = Mathf.Max(0f, hairSwayAngle);
            hairSpeed = Mathf.Max(0f, hairSwaySpeed);
            equipmentAngle = Mathf.Max(0f, equipmentSwayAngle);
            clothAngle = Mathf.Max(0f, clothSwayAngle);
            if (!automaticLipSync) SetMouthOpen(mouthOpenAmount);
            UpdateBlinkRoutine();
        }

        private void Awake()
        {
            CacheRestPose();
            SetEyeOpen(1f);
            SetMouthOpen(mouthOpenAmount);
        }

        private void OnEnable()
        {
            UpdateBlinkRoutine();
        }

        private void OnDisable()
        {
            if (blinkRoutine != null) StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }

        private void Update()
        {
            if (automaticLipSync)
                SetMouthOpen(Mathf.SmoothStep(0f, 1f, (Mathf.Sin(Time.time * 7f) + 1f) * 0.5f));

            for (var i = 0; i < hairParts.Length && i < hairRest.Length; i++)
            {
                if (!hairParts[i]) continue;
                var sway = Mathf.Sin(Time.time * hairSpeed + i * 0.73f) * hairAngle / (1f + i * 0.12f);
                hairParts[i].localRotation = hairRest[i] * Quaternion.Euler(0f, 0f, sway);
            }
            for (var i = 0; i < equipmentParts.Length && i < equipmentRest.Length; i++)
                if (equipmentParts[i]) equipmentParts[i].localRotation = equipmentRest[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 1.15f + 0.35f + i * 0.2f) * equipmentAngle);
            for (var i = 0; i < clothParts.Length && i < clothRest.Length; i++)
                if (clothParts[i]) clothParts[i].localRotation = clothRest[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 0.92f + 1.1f + i * 0.31f) * clothAngle);
        }

        public void SetEyeOpen(float amount)
        {
            eyeOpenAmount = Mathf.Clamp01(amount);
            ApplyEyes();
        }

        // 0 = 평소 눈, 1 = 웃는 눈. 웃는 동안 깜빡임은 웃는 눈에 가려 보이지 않는다
        public void SetEyeSmile(float amount)
        {
            eyeSmileAmount = Mathf.Clamp01(amount);
            ApplyEyes();
        }

        private void ApplyEyes()
        {
            var smile = smileEyes.Length > 0 ? eyeSmileAmount : 0f;
            SetAlpha(openEyes, eyeOpenAmount * (1f - smile));
            SetAlpha(closedEyes, (1f - eyeOpenAmount) * (1f - smile));
            SetAlpha(smileEyes, smile);
        }

        private void OnValidate()
        {
            if (Application.isPlaying) ApplyEyes();
        }

        public void SetMouthOpen(float amount)
        {
            mouthOpenAmount = Mathf.Clamp01(amount);
            SetMouthShape(mouthOpenAmount, mouthOpenAmount);
        }

        // 벌린 입이 얼마나 보이는지(visibility)와 얼마나 벌어졌는지(openness)를 따로 정한다.
        // 웃을 때 살짝 벌린 입: visibility 1, openness 작게 → 다문 입과 겹쳐 비치지 않고 낮게 벌어진 입만 보인다
        public void SetMouthShape(float visibility, float openness)
        {
            visibility = Mathf.Clamp01(visibility);
            SetAlpha(mouthOpen, visibility);
            SetAlpha(mouthClosed, 1f - visibility);
            if (mouthOpen)
            {
                var scale = mouthOpen.transform.localScale;
                scale.y = Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(openness));
                mouthOpen.transform.localScale = scale;
            }
        }

        private IEnumerator BlinkLoop()
        {
            while (isActiveAndEnabled && automaticBlink)
            {
                yield return new WaitForSeconds(Random.Range(blinkInterval.x, blinkInterval.y));
                SetEyeOpen(0f);
                yield return new WaitForSeconds(blinkDuration);
                SetEyeOpen(1f);
            }
            blinkRoutine = null;
            SetEyeOpen(1f);
        }

        private void UpdateBlinkRoutine()
        {
            if (blinkRoutine != null)
            {
                StopCoroutine(blinkRoutine);
                blinkRoutine = null;
            }
            if (isActiveAndEnabled && automaticBlink) blinkRoutine = StartCoroutine(BlinkLoop());
            else SetEyeOpen(1f);
        }

        private void CacheRestPose()
        {
            hairRest = new Quaternion[hairParts.Length];
            for (var i = 0; i < hairParts.Length; i++)
                hairRest[i] = hairParts[i] ? hairParts[i].localRotation : Quaternion.identity;
            equipmentRest = CacheRotations(equipmentParts);
            clothRest = CacheRotations(clothParts);
        }

        private static Quaternion[] CacheRotations(Transform[] parts)
        {
            var result = new Quaternion[parts.Length];
            for (var i = 0; i < parts.Length; i++) result[i] = parts[i] ? parts[i].localRotation : Quaternion.identity;
            return result;
        }

        private static void SetAlpha(SpriteRenderer[] renderers, float alpha)
        {
            foreach (var renderer in renderers)
                SetAlpha(renderer, alpha);
        }

        private static void SetAlpha(SpriteRenderer renderer, float alpha)
        {
            if (!renderer) return;
            var color = renderer.color;
            color.a = alpha;
            renderer.color = color;
            renderer.enabled = alpha > 0.001f;
        }
    }
}
