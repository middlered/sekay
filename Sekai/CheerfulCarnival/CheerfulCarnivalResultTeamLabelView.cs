// Sekai.CheerfulCarnival.CheerfulCarnivalResultTeamLabelView
namespace Sekai.CheerfulCarnival;

class CheerfulCarnivalResultTeamLabelView
{
    public CheerfulCarnivalResultTeamLabelView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayLoseFade(float duration)
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    public void Refresh(string partyName, Texture teamFlag, Sprite[] memberSprites)
    {
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B21;
        // cmp w21, #1
        if (ArmCondition.LT) goto B14;

    B5:
        if (x8 == 0) goto B21;
        // cmp w21, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B21;
        // cmp w21, w9
        if (ArmCondition.HS) goto B23;
        // cmp w21, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w8, w21
        if (ArmCondition.LT) goto B5;

    B14:
        if (x8 == 0) goto B21;

    B16:
        // cmp w21, w9
        if (ArmCondition.GE) goto B22;
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B16;

    B21:
        UnresolvedCall();

    B22:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B23:
        UnresolvedCall();
    }

    public void SkipLoseFade()
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (w0 == 0) goto B3;
        TailCall(DG.Tweening.ShortcutExtensions.DOKill);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
