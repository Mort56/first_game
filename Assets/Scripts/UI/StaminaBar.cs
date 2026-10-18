public class PlayerStamina : AbstractGenericProgressBar<Stamina>
{
    private void OnEnable()
    {
        targetObject.onFilledChange += Stamina_onFilledUp;
    }

    private void Start()
    {
        targetNormalized = targetObject.GetNormalized();
    }

    private void Stamina_onFilledUp(object sender, System.EventArgs e)
    {
        targetNormalized = targetObject.GetNormalized();
    }

    private void OnDisable()
    {
        targetObject.onFilledChange -= Stamina_onFilledUp;
    }
}
