// Sekai.UIPartsToggle
namespace Sekai;

class UIPartsToggle
{
    public UIPartsToggle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void UpdateView(UIPartsToggleBase.State state)
    {
        if (x0 == 0) goto B4;
        // cmp w1, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        // cmp w19, #2
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
