namespace UnityEcosystem.Gameplay.Stats
{
    public enum StatModType
    {
        Flat = 100,
        PercentAdd = 200,
        PercentMult = 300,
    }

    /// <summary>
    /// Represents a modifier applied to a character stat (e.g., +10 Strength, +5% Speed).
    /// </summary>
    [System.Serializable]
    public class StatModifier
    {
        public float Value { get; }
        public StatModType Type { get; }
        public int Order { get; }
        public object Source { get; }

        public StatModifier(float value, StatModType type, int order, object source)
        {
            Value = value;
            Type = type;
            Order = order;
            Source = source;
        }

        public StatModifier(float value, StatModType type, object source) : this(value, type, (int)type, source) { }
    }
}
