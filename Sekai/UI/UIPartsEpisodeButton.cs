// Sekai.UI.UIPartsEpisodeButton
namespace Sekai.UI;

class UIPartsEpisodeButton
{
    public UIPartsEpisodeButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool active, bool enableButton)
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void SetActiveSkipBalloon(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(UIPartsEpisodeButton.ViewData viewData)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 != 0) goto B7;
        if (x8 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);

    B7:
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if (x8 == 0) goto B24;
        // cmp w8, #0
        // cmp w0, w9
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if (x8 == 0) goto B24;
        // cmp w8, #0
        // cmp w0, w9
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B24;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if (x8 == 0) goto B24;
        // cmp w9, #0
        // cmp w0, w10
        if (ArmCondition.EQ) goto B22;
        if (x0 == 0) goto B24;
        // cmp w9, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;

    B22:
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B24:
        UnresolvedCall();
    }

}
