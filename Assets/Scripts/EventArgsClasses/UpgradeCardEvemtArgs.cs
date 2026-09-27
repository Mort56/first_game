using System;

public class UpgradeCardEventArgs : EventArgs
{
    public TypeOfComponentsChangedByUpgradeCards Component {  get; }
    public float Value {  get; }

    public UpgradeCardEventArgs(TypeOfComponentsChangedByUpgradeCards component, float value)
    {
        Component = component;
        Value = value;
    }
}
