using UnityEngine;

public class PlayerStamina : AbstractGenericProgressBar<Stamina>
{
    [SerializeField] private Stamina stamina;

    private void Start()
    {
        targetNormalized = stamina.GetNormalized();
    }
    private void OnEnable()
    {
        stamina.onFilledChange += Stamina_onFilledUp;
    }

    private void Stamina_onFilledUp(object sender, System.EventArgs e)
    {
        targetNormalized = stamina.GetNormalized();
    }

    private void OnDisable()
    {
        stamina.onFilledChange -= Stamina_onFilledUp;
    }
}
