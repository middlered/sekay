// Sekai.MusicScoreMaker.Ingame.Views.LaneLinePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class LaneLinePreview
{
    public LaneLinePreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void UpdateView(float scale, float centerX)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        // cmp w22, w23
        if (ArmCondition.GT) goto B15;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B16;
        // cmp w22, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B16;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B5;
        goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
