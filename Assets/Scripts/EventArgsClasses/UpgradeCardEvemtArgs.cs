using System;

public class UpgradeCardEventArgs : EventArgs
{
    public StatType Component {  get; }
    public float Value {  get; }

    public UpgradeCardEventArgs(StatType component, float value)
    {
        Component = component;
        Value = value;
    }
}
