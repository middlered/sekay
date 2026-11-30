// Sekai.GachaRewardBox
namespace Sekai;

class GachaRewardBox
{
    public GachaRewardBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Play(bool skip, bool openEffect = true)
    {
        GachaRewardBox.SetActiveEffect(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsRewardBox.Play);

    B3:
        UnresolvedCall();
    }

    public void Review()
    {
        GachaRewardBox.SetActiveEffect(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetActiveEffect(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, w10
        if (ArmCondition.GE) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B14;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B13;
        // cmp w9, w10
        if (ArmCondition.HS) goto B14;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void Setup(UserResource resource, GachaRewardBox.Rarity rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B9;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.sizeDelta;
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B9;
        UIPartsRewardBox.SetupSprite(/* … */);
        GachaRewardBox.SetActiveEffect(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
