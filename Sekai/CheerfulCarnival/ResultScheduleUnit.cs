// Sekai.CheerfulCarnival.ResultScheduleUnit
namespace Sekai.CheerfulCarnival;

class ResultScheduleUnit
{
    public ResultScheduleUnit()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void HideResult()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void RefreshAggregate()
    {
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void RefreshAnnouncedEmpty()
    {
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void RefreshForAnnounced(Texture2D icon, ResultScheduleUnit.ResultType resultType)
    {
        if (x0 == 0) goto B2;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CheerfulCarnival.ResultScheduleUnit.SetResult(/* … */);
        TailCall(Sekai.CheerfulCarnival.ResultScheduleUnit.ShowResult);

    B2:
        UnresolvedCall();
    }

    public void RefreshForNotYetAnnounced(DateTime endTime, ResultScheduleUnit.DateTextType dateTextType)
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
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B19;
        if (w21 != 0) goto B43;
        if (w8 == 0) goto B31;
        _ = System.DateTime.Minute;
        // cmp w0, #0x1e
        if (ArmCondition.GE) goto B32;

    B14:
        if (w8 == 0) goto B35;

    B15:
        _ = System.DateTime.Minute;
        System.DateTime.AddMinutes(/* … */);
        _ = System.DateTime.Second;
        System.DateTime.AddSeconds(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        WordingManager.Get(/* … */);
        _ = System.DateTime.Month;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B46;

    B42:
        CallIndirect(x9);

    B43:
        return;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.DateTime.op_Subtraction(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = System.TimeSpan.Days;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = System.TimeSpan.Days;
        goto B45;

    B31:
        UnresolvedCall();
        _ = System.DateTime.Minute;
        // cmp w0, #0x1e
        if (ArmCondition.LT) goto B14;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        System.DateTime.AddHours(/* … */);
        if (w8 != 0) goto B15;

    B35:
        UnresolvedCall();
        goto B15;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = System.TimeSpan.Hours;

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B42;

    B46:
        UnresolvedCall();
    }

    private void SetResult(ResultScheduleUnit.ResultType resultType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B12;
        if (x0 == 0) goto B14;
        goto B11;

    B7:
        if (x0 == 0) goto B14;
        goto B11;

    B9:
        if (x0 == 0) goto B14;

    B11:
        AtlasImage.set_SpriteName(/* … */);

    B12:
        if (x0 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    public void ShowResult()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B16:
        UnresolvedCall();
    }

}
