// Sekai.UIPartsMusicCollaborationRibbon
namespace Sekai;

class UIPartsMusicCollaborationRibbon
{
    public UIPartsMusicCollaborationRibbon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetText(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // fcmp s0, s2
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public bool get_Lock()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    public void set_Lock(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
