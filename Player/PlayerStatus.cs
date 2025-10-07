using TMPro;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public GameObject currentHPUI;
    public GameObject currentMPUI;
    public GameObject currentHPText;
    public GameObject currentMPText;

    private int _currentHP;
    private int _currentMP;
    private TMP_Text _hpText;
    private TMP_Text _mpText;

    private void Awake()
    {
        currentHPUI = GameObject.FindGameObjectWithTag("CurrentHPUI");
        currentMPUI = GameObject.FindGameObjectWithTag("CurrentMPUI");
        _hpText = currentHPText.GetComponent<TMP_Text>();
        _mpText = currentMPText.GetComponent<TMP_Text>();
    }

    public void UpdateHPText(int newHP)
    {
        _currentHP = newHP;
        if (_hpText != null)
        {
            _hpText.text = _currentHP.ToString();
        }
    }

    public void UpdateMPText(int newMP)
    {
        _currentMP = newMP;
        if (_mpText != null)
        {
            _mpText.text = _currentMP.ToString();
        }
    }
}
