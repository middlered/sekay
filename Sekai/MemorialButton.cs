// Sekai.MemorialButton
namespace Sekai;

class MemorialButton
{
    public MemorialButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideEventPointBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void PlayAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Animator.Play);

    B8:
        UnresolvedCall();
    }

    public void Setup(Action onClick, CardDetailMemorialViewData memorialViewData)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        MemorialButton.TryGetPointEvent(/* … */);
        if (w0 == 0) goto B2;
        MemorialButton.SetupEventPointBalloon(/* … */);
        return;

    B2:
        MemorialButton.HideEventPointBalloon(/* … */);
        return;
    }

    private void SetupEventPointBalloon(MasterEvent pointEvent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B28;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x21 == 0) goto B31;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B14:
        if (w8 == 0) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B28:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void ShowAsGrayOut()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        MemorialButton.StopAnimation(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B4:
        UnresolvedCall();
    }

    private void StopAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Animator.Play);

    B8:
        UnresolvedCall();
    }

    private bool TryGetPointEvent(CardDetailMemorialViewData memorialViewData, out MasterEvent pointEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

}
