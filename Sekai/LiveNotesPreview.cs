// Sekai.LiveNotesPreview
namespace Sekai;

class LiveNotesPreview
{
    public LiveNotesPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        _ = UnityEngine.Time.timeSinceLevelLoad;
        _ = UnityEngine.Time.timeSinceLevelLoad;
        return;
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

    private void SetNoteSpeed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.EQ) goto B2;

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

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();

    B29:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.localPosition;
        if (x22 == 0) goto B24;
        UnityEngine.Transform.set_localPosition(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B24;
        // cmp w10, w11
        if (ArmCondition.HS) goto B25;
        if (x0 == 0) goto B24;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = LiveSettingData.NoteShowRate;
        if (x20 == 0) goto B24;
        NoteShowRateSettingPreview.Setup(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.Material.SetFloat);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = UnityEngine.Time.timeSinceLevelLoad;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        // fcmp s1, s0
        if (ArmCondition.NE) goto B7;

    B3:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B15;
        goto B29;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Time.timeSinceLevelLoad;
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        // fcmp s1, s0
        if (ArmCondition.EQ) goto B3;

    B7:
        if (w8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (w8 == 0) goto B14;

    B10:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B15;
        goto B29;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.LT) goto B29;

    B15:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Live.LiveConfig.GetNoteDisplayOffsetTime(/* … */);
        // fcmp s1, #0.0
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s9, s0
        if (ArmCondition.GE) goto B44;

    B29:
        return;

    B44:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localPosition;
        if (x19 == 0) goto B35;
        TailCall(UnityEngine.Transform.set_localPosition);

    B35:
        UnresolvedCall();
    }

    public float get_NoteSpeed()
    {
        return Result();
    }

    public void set_NoteSpeed(float value)
    {
        return;
    }

}
