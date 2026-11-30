// Sekai.AreaExpUnitCell
namespace Sekai;

class AreaExpUnitCell
{
    public AreaExpUnitCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator AbsoluteExpCore(Action onFinished)
    {
        // Generated implementations: 8, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<AbsoluteExpCore>d__21>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void AbsorbExp(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<AbsoluteExpCore>d__21>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private IEnumerator AnimateGauge()
    {
        // Generated implementations: 6, 648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<AnimateGauge>d__23>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ClearElements()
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
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B20:

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Close(Action onFinished)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<>c__DisplayClass24_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B4:
        UnresolvedCall();
    }

    private void OnFinishElementExpAnimation()
    {
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        return;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<AnimateGauge>d__23>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    public void Play(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<PlayCore>d__19>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private IEnumerator PlayCore(Action onFinished)
    {
        // Generated implementations: 7, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<PlayCore>d__19>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Setup(AreaExpUnitCell.ViewData viewData)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        LevelUtility.GetLvMax(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        _ = UnitUpdateExpResult.UnitType;
        if (x22 == 0) goto B33;
        AreaExpUnitInformationSetter.SetupStatus(/* … */);
        AreaExpUnitCell.ClearElements(/* … */);
        if (x8 == 0) goto B33;
        if (x9 == 0) goto B29;
        goto B15;

    B14:
        if (x8 == 0) goto B33;

    B15:
        if (x0 == 0) goto B33;
        // cmp w22, w8
        if (ArmCondition.GE) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B33;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        // cmp w22, w8
        if (ArmCondition.NE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        goto B27;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;

    B27:
        AreaExpUnitExpElement.Setup(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        goto B14;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x20 == 0) goto B33;
        UnityEngine.Transform.set_localScale(/* … */);
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();
    }

    public AreaExpUnitCell.ViewData get_Data()
    {
        return Result();
    }

}
