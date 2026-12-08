using System;

public class Stat
{
    public float value {  get; private set; }
    public bool lowerIsBetter { get; private set; }
    public event Action<float> onValueChanged;

    public Stat(float value, bool lowerIsBetter=false)
    {
        this.value = value;
        this.lowerIsBetter = lowerIsBetter;
    }

    public void Add(float amount)
    {
        value += amount;
        onValueChanged?.Invoke(value);
    }

    public void Set(float value)
    {
        this.value = value;
    }
}
