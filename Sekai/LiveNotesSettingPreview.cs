// Sekai.LiveNotesSettingPreview
namespace Sekai;

class LiveNotesSettingPreview
{
    static LiveNotesSettingPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LiveNotesSettingPreview()
    {
        TailCall(Sekai.BaseNoteView..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    private void SetNoteShowRate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B8;
        NoteShowRateSettingPreview.Setup(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Material.SetFloat);

    B8:
        UnresolvedCall();
    }

    private void SetNoteSpeed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B4:
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        return;
    }

    private void SetNoteTiming()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B4:
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        return;
    }

    public void SetSettings(ValueTuple<float, float, float, float> setting)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B12;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 == 0) goto B10;

    B5:
        LiveSettingData.CalculateNoteShowRate(/* … */);
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B10:
        UnresolvedCall();
    }

    public void Setup(GraphicRaycaster raycaster, int noteSkinIndex)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B6:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        // cmp w26, w8
        if (ArmCondition.GE) goto B43;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x27 == 0) goto B52;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B54;

    B13:
        // cmp w26, w8
        if (ArmCondition.HS) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        // cmp w26, w9
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B52;
        // cmp w26, w9
        if (ArmCondition.HS) goto B53;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Transform.localPosition;
        if (x25 == 0) goto B52;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B52;
        // cmp w26, w9
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        // cmp w10, w11
        if (ArmCondition.LS) goto B53;
        if (x0 == 0) goto B52;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B52;
        // cmp w26, w9
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        if (x8 == 0) goto B52;
        // cmp w26, w9
        if (ArmCondition.HS) goto B53;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        _ = UnityEngine.GameObject.transform;
        if (x27 == 0) goto B52;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B54;

    B40:
        // cmp w26, w8
        if (ArmCondition.HS) goto B53;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B8;

    B43:
        if (x8 == 0) goto B52;
        // cmp w9, w10
        if (ArmCondition.LS) goto B53;
        if (x0 == 0) goto B52;
        InputTimeEffectList.Setup(/* … */);
        if (x0 == 0) goto B52;
        NoteShowRateSettingPreview.Setup(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.Material.SetFloat(/* … */);
        return;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateNote(float currentTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();

    B63:
        LiveNotesSettingPreview.SetNoteSpeed(/* … */);
        LiveNotesSettingPreview.SetNoteTiming(/* … */);
        LiveNotesSettingPreview.SetNoteShowRate(/* … */);
        if (w8 == 0) goto B68;
        Live.LiveConfig.GetNoteDisplayOffsetTime(/* … */);
        if (w8 == 0) goto B69;

    B6:
        // fcmp s0, s1
        goto B9;

    B7:

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w25, w9
        if (ArmCondition.GE) goto B59;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x9 == 0) goto B61;
        // cmp w25, w10
        if (ArmCondition.HS) goto B62;
        // fcmp s8, #0.0
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B61;
        // cmp w25, w9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B61;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B61;
        // cmp w25, w9
        if (ArmCondition.HS) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x22 == 0) goto B61;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s11, s0
        if (ArmCondition.LT) goto B41;
        if (x8 == 0) goto B61;
        // cmp w25, w9
        if (ArmCondition.HS) goto B62;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B61;
        // cmp w25, w9
        if (ArmCondition.HS) goto B62;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        if (x22 == 0) goto B61;
        UnityEngine.Transform.set_localPosition(/* … */);

    B41:
        // fcmp s11, s0
        if (ArmCondition.PL) goto B7;
        if (w8 == 0) goto B47;
        // fcmp s0, s9
        if (ArmCondition.LE) goto B48;

    B44:
        if (w8 == 0) goto B57;
        // fcmp s1, s2
        if (ArmCondition.PL) goto B8;
        goto B67;

    B47:
        UnresolvedCall();
        // fcmp s0, s9
        if (ArmCondition.GT) goto B44;

    B48:
        // fcmp s11, s1
        if (ArmCondition.LE) goto B52;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        goto B55;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:

    B55:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B8;
        goto B67;

    B57:
        UnresolvedCall();
        // fcmp s1, s2
        if (ArmCondition.PL) goto B8;

    B67:
        goto B8;

    B59:
        if (x0 == 0) goto B61;
        TailCall(Sekai.InputTimeEffectList.EffectUpdate);

    B68:
        UnresolvedCall();
        Live.LiveConfig.GetNoteDisplayOffsetTime(/* … */);
        if (w8 != 0) goto B6;

    B69:
        UnresolvedCall();
        goto B6;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
    }

    private void UpdateSetting()
    {
        LiveNotesSettingPreview.SetNoteSpeed(/* … */);
        LiveNotesSettingPreview.SetNoteTiming(/* … */);
        TailCall(Sekai.LiveNotesSettingPreview.SetNoteShowRate);
    }

    public float get_NoteShowRate()
    {
        return Result();
    }

    public float get_NoteSpeed()
    {
        return Result();
    }

    public float get_NoteTiming()
    {
        return Result();
    }

    public void set_NoteShowRate(float value)
    {
        return;
    }

    public void set_NoteSpeed(float value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_NoteTiming(float value)
    {
        return;
    }

}
