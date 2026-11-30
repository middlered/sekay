// Sekai.VirtualLiveAvatarMotionLiveSelector
namespace Sekai;

class VirtualLiveAvatarMotionLiveSelector
{
    public VirtualLiveAvatarMotionLiveSelector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public float CalcCellAngle(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.DialListView.CalcAngle);

    B2:
        UnresolvedCall();
    }

    protected override void CreateCellList()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        goto B12;

    B22:

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B59;

    B26:
        UnresolvedCall();
        goto B59;

    B27:
        UnresolvedCall();
        goto B59;

    B28:
        UnresolvedCall();
        goto B59;

    B29:
        UnresolvedCall();
        goto B59;

    B30:
        UnresolvedCall();
        goto B59;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        goto B53;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w20, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B52:
        UnresolvedCall();

    B53:
        // cmp w20, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Debug.LogError(/* … */);
        goto B24;

    B58:
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override int GetCellNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void Hide(Action onCompleted)
    {
        // Generated implementations: 3, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B16:
        UnresolvedCall();
    }

    public bool IsInDragArea(float dragDistance)
    {
        // fcmp s1, s0
        if (ArmCondition.LS) goto B2;
        return Result();

    B2:
        // fcmp s1, s0
        return Result();
    }

    private void OnClickCell(MasterAvatarMotion master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x11, x8
        if (ArmCondition.NE) goto B6;
        // cmp x9, x8
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        VirtualLiveAvatarMotionCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override void Show(Action onCompleted)
    {
        // Generated implementations: 3, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B16:
        UnresolvedCall();
    }

    public CustomButton get_BgLayer()
    {
        return Result();
    }

    public CustomButton get_CenterButton()
    {
        return Result();
    }

    public float get_ListViewInterval()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<ListViewItem> get_ListViewItems()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
