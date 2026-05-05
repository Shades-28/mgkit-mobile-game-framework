using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Rinval.MSKit
{
    public enum ResultMode { Win, Lose, RoundResult }

    /// <summary>End-of-round panel with optional star rating and animated reward payout. Modular: ResultMode picks which header to show; an arcade game with no fail state simply never calls Show(Lose). Reward animation reuses CurrencyManager.Add(fromWorldPos: ...) so the existing CoinFlySpawner handles the visual.</summary>
    [AddComponentMenu("MGKit/Result Panel")]
    public class ResultPanel : UIPanel
    {
        [Header("Bindings")]
        public TMP_Text titleText;
        public Image[] stars;
        public TMP_Text rewardText;
        public Button continueButton;
        public Button retryButton;

        [Header("Headers (per mode)")]
        public string winTitle = "Level Complete!";
        public string loseTitle = "Try Again";
        public string roundTitle = "Round Result";

        [Header("Reward animation")]
        public Vector3 worldRewardSpawnPoint;

        [Header("Events")]
        public UnityEvent OnContinue;
        public UnityEvent OnRetry;

        protected override void Awake()
        {
            base.Awake();
            if (continueButton != null) continueButton.onClick.AddListener(HandleContinue);
            if (retryButton != null) retryButton.onClick.AddListener(HandleRetry);
        }

        public void Show(ResultMode mode, int starsEarned, int rewardAmount, string currencyTag = "coins")
        {
            if (!UIManager.HasInstance) { gameObject.SetActive(true); return; }
            UIManager.Instance.Push(this);
            ApplyMode(mode);
            FillStars(starsEarned);
            if (rewardText != null) rewardText.text = $"+{rewardAmount}";
            StartCoroutine(AwardRoutine(rewardAmount, currencyTag));
        }

        private void HandleContinue()
        {
            try { OnContinue?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"ResultPanel.OnContinue threw: {e}"); }
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }

        private void HandleRetry()
        {
            try { OnRetry?.Invoke(); }
            catch (System.Exception e) { MSLogger.Error($"ResultPanel.OnRetry threw: {e}"); }
            if (UIManager.HasInstance) UIManager.Instance.Pop();
        }

        private void ApplyMode(ResultMode mode)
        {
            if (titleText == null) return;
            switch (mode)
            {
                case ResultMode.Win: titleText.text = winTitle; break;
                case ResultMode.Lose: titleText.text = loseTitle; break;
                case ResultMode.RoundResult: titleText.text = roundTitle; break;
            }
        }

        private void FillStars(int count)
        {
            if (stars == null) return;
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] != null)
                {
                    var c = stars[i].color;
                    c.a = i < count ? 1f : 0.25f;
                    stars[i].color = c;
                }
            }
        }

        private IEnumerator AwardRoutine(int amount, string tag)
        {
            yield return new WaitForSeconds(0.4f);
            if (amount > 0 && CurrencyManager.HasInstance)
                CurrencyManager.Instance.Add(tag, amount, worldRewardSpawnPoint);
        }
    }
}
