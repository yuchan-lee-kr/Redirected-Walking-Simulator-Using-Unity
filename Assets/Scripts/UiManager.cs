using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    [SerializeField] private Playermove mapping;
    [SerializeField] private Toggle Enable_RDW;
    [SerializeField] private Button RestoreButton;
    [SerializeField] private Slider CurvatureGainSlider;
    [SerializeField] private Slider TranslationGainSlider;
    [SerializeField] private Text Curv_text;
    [SerializeField] private Text Trans_text;
    [SerializeField] private Text[] gain_text = new Text[4];
    [SerializeField] private GameObject optionPanel;
    public static bool isOptionPanelActive = false;

    void Start()
    {
        
    }

    void Update()
    {
        Curv_text.text = mapping.curvatureGain.ToString("F1") + "°/m";
        Trans_text.text = mapping.translationGain.ToString("F1") + "x";
        gain_text[0].text = mapping.curvatureGain.ToString("F1") + "°/m";
        gain_text[1].text = mapping.translationGain.ToString("F1") + "x";
        gain_text[2].text = Playermove.totalPhysicalDistance.ToString("F2") + "m";
        gain_text[3].text = Playermove.totalVirtualDistance.ToString("F2") + "m";
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if(optionPanel.activeSelf)
            {
                optionPanel.SetActive(false);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                isOptionPanelActive = false;
            }
            else
            {
                optionPanel.SetActive(true);
                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
                isOptionPanelActive = true;
            }
        }
    }
    public void ClickToggle()
    {
        mapping.rdwEnabled = !mapping.rdwEnabled;
        if(!mapping.rdwEnabled)
        {
            mapping.curvatureGain = 0f;
            mapping.translationGain = 1f;
            CurvatureGainSlider.value = 0f;
            TranslationGainSlider.value = 1f;
        }
    }
    public void UpdateCurv_gain()
    {   
        if(mapping.rdwEnabled) mapping.curvatureGain = CurvatureGainSlider.value * 10f;
    }
    public void UpdateTrans_gain()
    {
        if(mapping.rdwEnabled) mapping.translationGain = TranslationGainSlider.value;
    }
    public void Default_RDW()
    {
        if(mapping.rdwEnabled)
        {
            CurvatureGainSlider.value = 0.5f;
            TranslationGainSlider.value = 1.2f;
        }
        else
        {
            CurvatureGainSlider.value = 0f;
            TranslationGainSlider.value = 1f;
        }
    }
}
