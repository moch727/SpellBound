using UnityEngine;

public abstract class IWindow : MonoBehaviour
{
    public abstract void Display(UIManager uiManager, PlayerScript player);
    public abstract void Exit();
}

public sealed class NullWindow : IWindow
{
    //"Illegal" :(
    public static IWindow instance = new NullWindow();
    // void Awake()
    // {
    //     instance = new GameObject("NullWindow", typeof(NullWindow)).GetComponent<NullWindow>();
    // }
    public override void Display(UIManager uiManager, PlayerScript player) { }

    public override void Exit() { }
}
