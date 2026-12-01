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
        // Generated implementations: 8, 1956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void AbsorbExp(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<AnimateGauge>d__23>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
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
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B30:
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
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
        // Generated implementations: 7, 1216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<AreaExpUnitCell.<PlayCore>d__19>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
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
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        LevelUtility.GetLvMax(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B41;
        _ = UnitUpdateExpResult.UnitType;
        if (x22 == 0) goto B41;
        AreaExpUnitInformationSetter.SetupStatus(/* … */);
        AreaExpUnitCell.ClearElements(/* … */);
        if (x8 == 0) goto B41;
        if (x9 == 0) goto B42;
        goto B15;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        AreaExpUnitExpElement.Setup(/* … */);
        if (x0 != 0) goto B39;
        goto B41;

    B15:
        if (x0 == 0) goto B41;
        // cmp w22, w8
        if (ArmCondition.GE) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B41;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        // cmp w22, w8
        if (ArmCondition.NE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B41;
        AreaExpUnitExpElement.Setup(/* … */);
        if (x0 == 0) goto B41;

    B39:
        UnresolvedCall();

    B40:
        if (x8 != 0) goto B15;

    B41:
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x20 == 0) goto B41;
        UnityEngine.Transform.set_localScale(/* … */);
        UnresolvedCall();
        return;
    }

    public AreaExpUnitCell.ViewData get_Data()
    {
        return Result();
    }

}
