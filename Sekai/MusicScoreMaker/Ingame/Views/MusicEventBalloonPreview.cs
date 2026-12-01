// Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicEventBalloonPreview
{
    public MusicEventBalloonPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners);

    B2:
        return;
    }

    private int GetEventIdByCurrentSettingMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent>(/* … */);
        if (x21 == 0) goto B13;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B10;
        return Result();

    B10:
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void OnBalloonClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.GetEventIdByCurrentSettingMode(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent>(/* … */);
        if (x21 == 0) goto B7;
        if (x20 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetEventActive(MusicScoreEventType eventType, bool active, int id = -1, string showValue = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B13;
        if (w23 != 0) goto B15;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w22
        if (ArmCondition.NE) goto B10;
        // cmp w8, w20
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B10:
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        goto B27;

    B13:
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.UpdateSeparatorVisibility);

    B16:
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w22
        if (ArmCondition.NE) goto B22;
        // cmp w8, w20
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        return;

    B22:
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B28;
        CallIndirect(x9);

    B27:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview.UpdateSeparatorVisibility);

    B28:
        UnresolvedCall();
    }

    public void SetTimeSignatureErrorActive(bool hasError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (x20 != 0) goto B11;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B11:
        // cmp w19, #0
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener);

    B4:
        return;
    }

    private void UpdateSeparatorVisibility()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (w9 == 0) goto B18;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B5:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        goto B21;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        goto B16;

    B15:

    B16:
        if (x20 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B4;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B19:
        return;

    B20:

    B21:
        if (x20 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

}
