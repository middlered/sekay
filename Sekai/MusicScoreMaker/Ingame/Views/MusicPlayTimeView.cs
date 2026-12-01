// Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicPlayTimeView
{
    static MusicPlayTimeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent>(/* … */);
        TailCall(Unresolved);
    }

    public MusicPlayTimeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static float CalculatePositionYFromTicksDouble(long ticks, double startTicksD, double showTicksRangeD, float height)
    {
        // fcmp d1, #0.0
        if (ArmCondition.LS) goto B2;

    B2:
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B5:
        UnresolvedCall();
    }

    private RectTransform GetEventSettingModeObject(MusicScoreEventType eventType)
    {
        if (w1 == 0) goto B5;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        if (ArmCondition.NE) goto B6;
        return Result();

    B4:
        return Result();

    B5:
        return Result();

    B6:
        return Result();
    }

    public long GetEventSettingModeSnappedTicks(MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B10;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w19, #1
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B8;
        goto B11;

    B7:
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B18;

    B10:
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B12:
        if (x20 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.GetSnappedTicksForEventSettingMode(/* … */);
        return Result();

    B18:
        return Result();

    B19:
        if (w8 != 0) goto B8;
        goto B11;

    B21:
        UnresolvedCall();
    }

    private long GetSnappedTicksForEventSettingMode(Nullable<MusicScoreEventType> eventType, long focusTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w20, #3
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B24;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B25;

    B13:
        if (x19 == 0) goto B26;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartOrTimeSignature(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax(/* … */);
        // cmp x20, x8
        if (ArmCondition.LE) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStart(/* … */);

    B20:
        return Result();

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B13;

    B25:
        if (x19 != 0) goto B14;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        return Result();
    }

    private void HideAllEventSettingModeButtons()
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

    private void HideAllEventSettingModeObjects()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B5:
        if (w9 == 0) goto B17;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeButtons);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B6;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B18:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeButtons);

    B21:
        UnresolvedCall();
    }

    public void HideEventSettingModeObject()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeObjects);
    }

    private void HideMusicPlayTimePreview(HideMusicPlayTimePreviewEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.SetFocusTickActive);
    }

    private void SetEventSettingModeText(MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B12;
        if (w20 != 0) goto B11;
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B11:
        return;

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B16:
        UnresolvedCall();
    }

    public void SetFocusTickActive(bool active)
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

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeObjects(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ShowEventSettingModeButton(MusicScoreEventType eventType)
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

    public void ShowEventSettingModeObject(MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeObjects(/* … */);
        if (w19 == 0) goto B13;

    B5:
        // cmp w19, #3
        if (ArmCondition.EQ) goto B15;
        // cmp w19, #1
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B16;
        goto B19;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideAllEventSettingModeObjects(/* … */);
        if (w19 != 0) goto B5;

    B13:
        if (w8 != 0) goto B16;
        goto B19;

    B15:
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B23;

    B18:
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (x21 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.UpdateEventSettingModeObjectPosition(/* … */);

    B23:
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.ShowEventSettingModeButton(/* … */);
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.SetEventSettingModeText(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void UpdateEventSettingModeObjectPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 == 0) goto B12;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B13;
        goto B16;

    B10:
        if (w8 != 0) goto B13;
        goto B16;

    B12:
        if (w8 == 0) goto B16;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        return;

    B15:
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w21, #3
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B26:
        if (x20 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B14;

    B29:
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.UpdateEventSettingModeObjectPosition(/* … */);
        return;

    B30:
        UnresolvedCall();
    }

    private void UpdateEventSettingModeObjectPosition(RectTransform targetObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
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
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B39;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.GetSnappedTicksForEventSettingMode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B34;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (x0 == 0) goto B34;
        _ = UnityEngine.RectTransform.rect;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w21, #3
        if (ArmCondition.NE) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        // fcmp d9, d11
        if (ArmCondition.GT) goto B33;
        // fcmp d0, d11
        if (ArmCondition.MI) goto B33;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // fcmp d10, #0.0
        if (ArmCondition.LS) goto B33;

    B33:
        if (x19 != 0) goto B38;

    B34:
        UnresolvedCall();

    B35:
        if (w8 == 0) goto B40;
        // fcmp d10, #0.0
        if (ArmCondition.HI) goto B41;

    B37:
        if (x19 == 0) goto B34;

    B38:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();
        // fcmp d10, #0.0
        if (ArmCondition.LS) goto B37;

    B41:
        if (x19 != 0) goto B38;
        goto B34;
    }

    private void UpdateMusicPlayTimePreview(UpdateMusicPlayTimePreviewEvent arg)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.UpdateEventSettingModeObjectPosition);

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.UpdateMusicPlayTimePreviewInNormalMode);
    }

    private void UpdateMusicPlayTimePreviewInEventSettingMode(UpdateMusicPlayTimePreviewEvent arg)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicPlayTimeView.UpdateEventSettingModeObjectPosition);
    }

    private void UpdateMusicPlayTimePreviewInNormalMode(UpdateMusicPlayTimePreviewEvent arg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B22;

    B6:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        if (w8 == 0) goto B11;

    B8:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (x20 != 0) goto B12;
        goto B22;

    B10:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (x20 == 0) goto B22;

    B12:
        // fcmp d9, d10
        if (ArmCondition.PL) goto B14;
        goto B19;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B20;
        // fcmp d8, #0.0
        if (ArmCondition.HI) goto B21;

    B17:
        if (x20 == 0) goto B22;

    B18:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B19:
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.SetFocusTickActive(/* … */);
        return;

    B20:
        UnresolvedCall();
        // fcmp d8, #0.0
        if (ArmCondition.LS) goto B17;

    B21:
        if (x20 != 0) goto B18;

    B22:
        UnresolvedCall();
    }

}
