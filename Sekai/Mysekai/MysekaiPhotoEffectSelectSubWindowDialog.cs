// Sekai.Mysekai.MysekaiPhotoEffectSelectSubWindowDialog
namespace Sekai.Mysekai;

class MysekaiPhotoEffectSelectSubWindowDialog
{
    public MysekaiPhotoEffectSelectSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog.Close);
    }

    private UIPartsPhotoEffectThumbnail.ViewData CreateThumbnailViewData(MasterMysekaiPhotoEffect masterMysekaiPhotoEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w20, w24
        CallConstructor<UIPartsPhotoEffectThumbnail.ViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private void OnSelectedThumbnail(int photoEffectId)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B10;
        // cmp w8, w9
        UIPartsPhotoEffectThumbnail.ViewData.UpdateSelected(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;
        if (x20 == 0) goto B10;

    B8:
        if (x0 == 0) goto B10;
        FixedSizeReuseScroller.Refresh(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x8 == 0) goto B11;
        // cmp w9, w19
        if (ArmCondition.LS) goto B12;
        if (x21 == 0) goto B11;
        UIPartsPhotoEffectThumbnail.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void RefreshScroller()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B3:
        UnresolvedCall();
    }

    public void Setup(int selectedEffectId, Action<int> onSelectedEffect)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = MasterDataManager.MasterMysekaiPhotoEffectAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiPhotoEffectSelectSubWindowDialog.SetupScroller(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        goto B14;
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogException(/* … */);
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MasterDataManager.MasterMysekaiPhotoEffectAll;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void SetupScroller()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

}
