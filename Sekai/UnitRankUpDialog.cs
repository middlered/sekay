// Sekai.UnitRankUpDialog
namespace Sekai;

class UnitRankUpDialog
{
    public UnitRankUpDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        TailCall(Sekai.DialogBase.Awake);
    }

    public override void Close()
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
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B12;
        ColorFader.Play(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.OpenPreprocess(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        // cmp w8, #8
        if (ArmCondition.NE) goto B16;
        goto B20;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B22;
        ColorFader.Play(/* … */);
        // cmp w8, #8
        if (ArmCondition.EQ) goto B20;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        // cmp w9, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B22;
        SoundManager.PlaySEOneShot(/* … */);

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.RankUp.RankUpUnit.Setup);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public void Setup(UnitType unitType, int beforeRank, int afterRank)
    {
        return;
    }

}
