using System;
using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>The player's credits.</summary>
    public class Wallet : MonoBehaviour
    {
        [SerializeField] private EconomyRules rules;

        public int Credits { get; private set; }
        public EconomyRules Rules => rules;
        public event Action<int> Changed;

        private void Awake() => Credits = rules != null ? rules.startingCredits : 0;

        public bool CanAfford(int amount) => amount <= Credits;

        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Credits) return false;
            Credits -= amount;
            Changed?.Invoke(Credits);
            return true;
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Credits += amount;
            Changed?.Invoke(Credits);
        }

        /// <summary>Set credits directly (save/load).</summary>
        public void Set(int amount)
        {
            Credits = Mathf.Max(0, amount);
            Changed?.Invoke(Credits);
        }
    }
}
