using System;

public class ExperienceBar : AbstractGenericProgressBar<ExperienceManager>
{
    public static event EventHandler onBarFilledUp;

    private void Start()
    {
        targetNormalized = targetObject.GetNormalized();
    }

    private void OnEnable()
    {
        ExperienceOrb.onTakeOrb += ChangeExperienceBarValue;
    }

    private void ChangeExperienceBarValue(object sender, System.EventArgs e)
    {
        targetNormalized = targetObject.GetNormalized();
    }

    private void OnDisable()
    {
        ExperienceOrb.onTakeOrb -= ChangeExperienceBarValue;
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (progressBar.fillAmount > 0.99f)
        {
            onBarFilledUp?.Invoke(this, EventArgs.Empty);
            progressBar.fillAmount = 0f;
            targetNormalized = targetObject.GetNormalized();
        }
    }
}
