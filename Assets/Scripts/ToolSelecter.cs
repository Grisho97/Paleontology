using UnityEngine;
using UnityEngine.UI;
public enum PikedTool{Empty, Brush, Shovel, Pickaxe}
public class ToolSelecter : MonoBehaviour
{
    [SerializeField]
    RectTransform hintText;
    [SerializeField]
    Sprite buttonPressedTexture;
    [SerializeField]
    Sprite buttonDegfaultTexture;
    [SerializeField]
    Button brushButton;
    [SerializeField]
    Button shovelButton;
    [SerializeField]
    Button pickaxeButton;
    Button[] buttons;
    PikedTool pikedTool = PikedTool.Empty;
    public void ShowTrueTool(PikedTool trueTool)
    {
        hintText.gameObject.SetActive(true);
        switch (trueTool)
        {
            case(PikedTool.Brush): brushButton.image.color = Color.red; break; 
            case(PikedTool.Shovel): shovelButton.image.color = Color.red; break; 
            case(PikedTool.Pickaxe): pickaxeButton.image.color = Color.red; break; 
        }
    }
    public void SetPikedToolInDefault()
    {
        pikedTool = PikedTool.Empty;
        foreach(Button button1 in buttons)
        {
            button1.image.sprite = buttonDegfaultTexture;
        }
    }
    public PikedTool GetPikedTool()
    {
        return pikedTool;
    }
    void SelectTool(PikedTool pikedTool, Button button)
    {
        foreach(Button button1 in buttons)
        {
            button1.image.sprite = buttonDegfaultTexture;
        }
        button.image.color = Color.white;
        hintText.gameObject.SetActive(false);
        button.image.sprite = buttonPressedTexture;
        this.pikedTool = pikedTool;
    }
    void Start()
    {
        brushButton.onClick.AddListener(()=>SelectTool(PikedTool.Brush, brushButton));
        shovelButton.onClick.AddListener(()=>SelectTool(PikedTool.Shovel, shovelButton));
        pickaxeButton.onClick.AddListener(()=>SelectTool(PikedTool.Pickaxe, pickaxeButton));
        buttons = new Button[] {brushButton, shovelButton, pickaxeButton}; 
    }

    void Update()
    {
        
    }
}
