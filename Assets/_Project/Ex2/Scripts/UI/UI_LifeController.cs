using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_LifeController : MonoBehaviour
{
    [SerializeField] private LifeController _lifeController;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private Image _fillableLifeBar;
    [SerializeField] private Gradient _lifeBarGradient;

    private void OnEnable()
    {
        _lifeController.OnHpChanged += UpdateLifeBar;
    }

    public void UpdateLifeBar(int currentHp, int maxHp)
    {
        float lifePercentage = (float)currentHp / maxHp;

        _hpText.SetText($"{currentHp} / {maxHp}");
        _fillableLifeBar.fillAmount = lifePercentage;
        _fillableLifeBar.color = _lifeBarGradient.Evaluate(lifePercentage);
    }

    private void OnDisable()
    {
        _lifeController.OnHpChanged -= UpdateLifeBar;
    }
}
