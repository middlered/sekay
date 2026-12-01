// Sekai.VirtualLivePenlightSelector
namespace Sekai;

class VirtualLivePenlightSelector
{
    public VirtualLivePenlightSelector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.localPosition;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public float CalcCellAngle(int index)
    {
        // cmp w8, #0
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.DialListView.CalcAngle);

    B5:
        UnresolvedCall();
    }

    public override void Close()
    {
        TailCall(Sekai.VirtualLivePenlightSelector.Close);
    }

    public void Close(bool shouldCloseCanvas = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B5;

    B4:

    B5:
        VirtualLivePenlightSelector.Hide(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        VirtualLivePenlightSelector.CloseUnitSelector(/* … */);
        if (w20 == 0) goto B10;
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B13;
        CP.SystemUtility.SafeCallback(/* … */);

    B10:
        return;

    B13:
        UnresolvedCall();
    }

    public void CloseUnitSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B9;
        if (x0 != 0) goto B7;
        goto B17;

    B6:
        if (x0 == 0) goto B17;

    B7:
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B8:
        UI.CustomButton.SetActive(/* … */);
        return;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B8;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    protected override void CreateCellList()
    {
        VirtualLivePenlightSelector.CreateNormalCharacterDialCellList(/* … */);
        TailCall(Sekai.VirtualLivePenlightSelector.CreateSubGameCharacterDialCellList);
    }

    private void CreateNormalCharacterDialCellList()
    {
        // Generated implementations: 3, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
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

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterPenlightColorMap(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;

    B13:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    private List<VirtualLivePenlightSelectorUnitIconConfiguration> CreateNormalUnitCellList()
    {
        // Generated implementations: 3, 300 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<VirtualLivePenlightSelectorUnitIconConfiguration>(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterPenlightColorMap(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B30;
        if (x1 != 0) goto B33;
        goto B31;

    B30:
        UnresolvedCall();
        if (x1 != 0) goto B33;

    B31:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x1 != 0) goto B38;
        goto B36;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B36:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x1 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    private void CreateSubGameCharacterDialCellList()
    {
        // Generated implementations: 4, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterSubGameCharacterPenlightColors(/* … */);
        if (x0 == 0) goto B14;
        if (w9 == 0) goto B34;
        if (x20 != 0) goto B38;
        goto B35;

    B8:
        return;

    B34:
        UnresolvedCall();
        if (x20 != 0) goto B38;

    B35:
        if (w10 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B15;

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B15:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x21 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B30:
        UnresolvedCall();
    }

    private List<VirtualLivePenlightSelectorUnitIconConfiguration> CreateSubGameCharacterUnitCellList()
    {
        // Generated implementations: 5, 368 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterSubGameCharacterPenlightColors(/* … */);
        if (x0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x21 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x21 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B30;
        if (x21 != 0) goto B34;
        goto B31;

    B30:
        UnresolvedCall();
        if (x21 != 0) goto B34;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();
    }

    private List<VirtualLivePenlightSelectorUnitIconConfiguration> CreateUnitCellList(VirtualLivePenlightSelector.DisplayType displayType)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B22;
        if (w20 != 0) goto B8;
        VirtualLivePenlightSelector.CreateNormalUnitCellList(/* … */);
        if (x19 == 0) goto B5;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B16;

    B22:
        VirtualLivePenlightSelector.CreateSubGameCharacterUnitCellList(/* … */);
        if (x19 != 0) goto B7;

    B5:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;
    }

    public override void Drop(int index)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        // cmp w8, #0
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        // cmp w8, #0
        if (x0 == 0) goto B16;
        UI.DialListView.CalcAngle(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        // cmp w8, #0
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override int GetCellNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if (x8 == 0) goto B20;
        return Result();

    B6:
        if (x8 == 0) goto B20;
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private int GetCurrentSelectedNormalUnitId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B6;

    B2:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(Sekai.VirtualLivePenlightSelector.GetUnitIdByColor);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        TailCall(Sekai.VirtualLivePenlightSelector.GetUnitIdByColor);
    }

    private int GetCurrentSelectedSubGameUnitId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B6;

    B2:
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(Sekai.VirtualLivePenlightSelector.GetSubGameUnitIdByColor);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        TailCall(Sekai.VirtualLivePenlightSelector.GetSubGameUnitIdByColor);
    }

    private int GetSubGameUnitIdByColor(MasterSubGameCharacterPenlightColorModel penlightColor)
    {
        // Generated implementations: 1, 200 bytes total.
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
        if (x19 == 0) goto B22;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = MasterSubGameCharacterPenlightColorModel.PenlightColorDisplayPositionTypeId;
        if (x20 == 0) goto B22;
        _ = MasterSubGameCharacterPenlightColorModel.GroupId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetSubGameCharacterPenlightColors(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B10:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B15:
        TailCall(Sekai.MasterSubGameCharacterPenlightColorModel.get_Id);

    B18:
        _ = MasterSubGameCharacterPenlightColorModel.Id;
        return Result();

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B25;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B22:
        UnresolvedCall();
    }

    private int GetUnitIdByColor(MasterPenlightColorModel penlightColor)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        _ = MasterPenlightColorModel.CharacterId;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterPenlightColorMap(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        TailCall(Sekai.MasterPenlightColorModel.get_Id);

    B8:
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void Hide(Action onCompleted, bool shouldCloseCanvas = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        _ = UnityEngine.UI.Selectable.image;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x24 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (w8 == 0) goto B27;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B27:
        if (x0 == 0) goto B32;
        _ = UnityEngine.UI.Selectable.image;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B31;
        return;

    B31:
        TailCall(DG.Tweening.TweenExtensions.Complete);

    B32:
        UnresolvedCall();
    }

    public override void Hide(Action onCompleted)
    {
        TailCall(Sekai.VirtualLivePenlightSelector.Hide);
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

    private bool IsInDragAreaButton(Vector2 pointerPos, CustomButton button)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.CanvasGroup.alpha;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B13;
        if (x19 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B13;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B14;
        if (x22 == 0) goto B15;

    B12:
        // cmp x9, x8
        goto B16;

    B13:
        goto B26;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B15:

    B16:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B27;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B23;

    B20:
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B24;
        goto B27;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;

    B24:
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s0

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public bool IsInDragAreaOffButton(Vector2 pointerPos)
    {
        TailCall(Sekai.VirtualLivePenlightSelector.IsInDragAreaButton);
    }

    public bool IsInDragAreaUnitListButton(Vector2 pointerPos)
    {
        TailCall(Sekai.VirtualLivePenlightSelector.IsInDragAreaButton);
    }

    private void OnClickColorItem(int index)
    {
        TailCall(Sekai.VirtualLivePenlightSelector.SetColor);
    }

    protected override void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x10, x9

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        VirtualLivePenlightColorCell.Setup(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B10:
        UnresolvedCall();
    }

    protected override void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B6;
        if (x21 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        goto B10;

    B6:
        if (x21 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;
        goto B13;

    B9:
        // cmp x9, x8

    B10:
        if (x0 != 0) goto B14;
        goto B16;

    B12:
        // cmp x9, x8

    B13:
        if (x0 == 0) goto B16;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B16;
        CallIndirect(x9);
        return;

    B16:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B22;
        // cmp w9, #0
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomButton.SetActive(/* … */);
        VirtualLivePenlightSelector.SetTabIconImage(/* … */);
        VirtualLiveDialSelectorBase.Open(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);
        if (x8 == 0) goto B13;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B16;
        VirtualLivePenlightSelector.Close(/* … */);

    B13:
        return;

    B16:
        UnresolvedCall();
    }

    public void OpenUnitSelector(bool isClickedUnitButton = false)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B6:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 == 0) goto B32;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        VirtualLivePenlightSelector.GetUnitIdByColor(/* … */);
        if (w21 != 0) goto B85;

    B10:
        if (w8 == 0) goto B99;

    B82:
        if ((w8 & (1UL << 0)) == 0) goto B100;
        goto B114;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B89;
        if (w8 == 0) goto B52;

    B15:
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 == 0) goto B53;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        VirtualLivePenlightSelector.GetSubGameUnitIdByColor(/* … */);
        if (w21 != 0) goto B90;

    B19:
        if (w8 == 0) goto B109;

    B84:
        if ((w8 & (1UL << 0)) == 0) goto B110;
        goto B114;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B24:
        if (w8 == 0) goto B73;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        goto B114;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B31:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 != 0) goto B7;

    B32:
        if (w21 == 0) goto B10;

    B85:
        if (w8 == 0) goto B94;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B95;

    B87:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B40;
        goto B116;

    B89:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B52:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 != 0) goto B16;

    B53:
        if (w21 == 0) goto B19;

    B90:
        if (w8 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B104;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B61;
        goto B116;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B72:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B73:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B94:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B87;

    B95:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        VirtualLivePenlightSelector.GetUnitIdByColor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B116;

    B40:
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B116;
        UnitIconFancyScroll.Open(/* … */);
        if (x0 == 0) goto B116;
        UI.CustomButton.SetActive(/* … */);
        if (w8 != 0) goto B82;

    B99:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B114;

    B100:
        if (x0 == 0) goto B116;
        UnitIconFancyScroll.FindIndex(/* … */);
        if (x22 == 0) goto B116;
        if ((w8 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        UnresolvedCall();

    B121:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        FancyScrollView.Scroller.ScrollTo(/* … */);
        goto B113;

    B103:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;

    B104:
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        VirtualLivePenlightSelector.GetSubGameUnitIdByColor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B116;

    B61:
        MasterDataManager.GetSubGameCharacterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B116;
        UnitIconFancyScroll.Open(/* … */);
        if (x0 == 0) goto B116;
        UI.CustomButton.SetActive(/* … */);
        if (w8 != 0) goto B84;

    B109:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B114;

    B110:
        if (x0 == 0) goto B116;
        UnitIconFancyScroll.FindIndex(/* … */);
        if (x0 == 0) goto B116;
        CallIndirect(x9);

    B113:
        VirtualLivePenlightSelector.SetColor(/* … */);

    B114:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B116;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B116:
        UnresolvedCall();
    }

    public override void Pickup(int index, float offsetRadius = 50)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        // cmp w8, #0
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        // cmp w8, #0
        if (x0 == 0) goto B16;
        UI.DialListView.CalcAngle(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        // cmp w8, #0
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void RefreshList()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        UI.DialListView.CreateViewItem(/* … */);
        // cmp w8, #0
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        UI.DialListView.CreateViewItem(/* … */);
        // cmp w8, #0
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.DialListView.CreateViewItem);

    B4:
        UnresolvedCall();
    }

    public void ResetSelectedIndex()
    {
        return;
    }

    public void SetColor(PenlightColorData colorData, bool shouldIgnoreOpposite = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B69;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B69;

    B6:
        // cmp w8, #0
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B15;
        if (w8 == 0) goto B73;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        goto B39;

    B12:
        if (w8 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        goto B45;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B73:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;

    B21:
        if (w8 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;

    B23:
        if (x0 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B39;

    B75:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;

    B26:
        if (w8 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.NE) goto B79;

    B28:
        if (x0 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        goto B45;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B31:
        if (w8 == 0) goto B18;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        goto B50;

    B77:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x8 != 0) goto B48;
        goto B69;

    B78:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;

    B79:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x8 == 0) goto B69;

    B48:
        if (x22 == 0) goto B69;
        CallIndirect(x9);

    B50:
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        if (x8 == 0) goto B53;
        CallIndirect(x9);

    B53:
        VirtualLivePenlightSelector.SetPenlightIcon(/* … */);
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        // cmp w8, #1
        if (ArmCondition.NE) goto B86;
        if (x0 == 0) goto B69;
        _ = UnityEngine.CanvasGroup.alpha;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B90;
        if (w8 == 0) goto B87;
        // cmp w8, #0
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        if (x0 != 0) goto B63;
        goto B69;

    B86:

    B87:
        if (x0 == 0) goto B69;

    B63:
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B89;
        if (x8 == 0) goto B89;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B89;
        if (x0 == 0) goto B69;
        VirtualLivePenlightSelector.SetColor(/* … */);

    B89:
        return;

    B90:
        if (x22 != 0) goto B63;

    B69:
        UnresolvedCall();
    }

    public void SetColor(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        if (x0 == 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.LE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B8;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        VirtualLivePenlightSelector.SetColor(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetDisplayType(int index, bool shouldPlayShowAnimation = true)
    {
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        CallIndirect(x9);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B4;
        if (w21 != 0) goto B5;
        TailCall(Sekai.VirtualLivePenlightSelector.SetupNormalGameCharacterView);

    B4:
        TailCall(Sekai.VirtualLivePenlightSelector.SetupSubGameCharacterView);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetMultiMode(bool isMulti)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.UI.Image.set_sprite);

    B5:
        UnresolvedCall();
    }

    public void SetOppositeSelector(VirtualLivePenlightSelector oppositeSelector)
    {
        TailCall(Unresolved);
    }

    public void SetOppositeUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B12;
        if (x20 == 0) goto B24;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitType);

    B8:
        if (x20 == 0) goto B24;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitType);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private void SetPenlightIcon(PenlightColorData colorData, bool isOpposite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B13:
        UnresolvedCall();
    }

    private void SetTabIconImage()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B19;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        UnresolvedCall();
        goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        UnresolvedCall();

    B15:
        System.String.Format(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);

    B18:
        return;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
    }

    public void SetUnitType(MasterPenlightColorModel penlightColor, MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor, bool shouldPlayShowAnimation = true, bool isForce = false)
    {
        if (x1 == 0) goto B4;
        _ = MasterPenlightColorModel.IsExist;
        if (w0 == 0) goto B4;
        _ = MasterPenlightColorModel.IsOff;
        if (w0 == 0) goto B10;
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        VirtualLivePenlightSelector.SetColor(/* … */);
        goto B9;

    B4:
        if (x23 == 0) goto B9;
        _ = MasterSubGameCharacterPenlightColorModel.IsExist;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitTypeSubGameCharacter);

    B9:
        return;

    B10:
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B16;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomButton.SetActive(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.VirtualLivePenlightSelector.SetupNormalGameCharacterView);

    B14:
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomButton.SetActive(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.VirtualLivePenlightSelector.SetupSubGameCharacterView);

    B16:
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitTypeNormalGameCharacter);

    B17:
        UnresolvedCall();
    }

    private void SetUnitTypeNormalGameCharacter(MasterPenlightColorModel color, bool shouldPlayShowAnimation = true, bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x22 == 0) goto B29;
        // cmp w9, w8
        // ccmp w23, #0, #0, eq
        if (ArmCondition.EQ) goto B40;
        CallIndirect(x9);
        if (w20 == 0) goto B6;
        VirtualLivePenlightSelector.Show(/* … */);

    B6:
        if ((w23 & (1UL << 0)) == 0) goto B8;
        goto B33;

    B8:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);

    B33:
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (w23 == 0) goto B34;
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        if (w8 != 0) goto B36;
        goto B35;

    B34:
        if (w8 != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        AtlasImage.set_SpriteName(/* … */);
        if (x25 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x8 == 0) goto B40;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B40;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x22 == 0) goto B29;
        VirtualLivePenlightSelector.SetUnitType(/* … */);
        if (x0 == 0) goto B29;
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (w20 == 0) goto B40;
        if (x0 == 0) goto B29;
        VirtualLivePenlightSelector.Hide(/* … */);

    B40:
        return;

    B29:
        UnresolvedCall();
    }

    private void SetUnitTypeSubGameCharacter(MasterSubGameCharacterPenlightColorModel color, bool shouldPlayShowAnimation = true, bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B31;
        // cmp w8, #0
        // ccmp w23, #0, #0, ne
        if (ArmCondition.EQ) goto B42;
        _ = MasterSubGameCharacterPenlightColorModel.PenlightColorDisplayPositionTypeId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B6;
        if (w23 == 0) goto B42;

    B6:
        _ = MasterSubGameCharacterPenlightColorModel.PenlightColorDisplayPositionTypeId;
        CallIndirect(x9);
        if (w20 == 0) goto B8;
        VirtualLivePenlightSelector.Show(/* … */);

    B8:
        if ((w23 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B34:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);

    B35:
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (w23 == 0) goto B36;
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        if (w8 != 0) goto B38;
        goto B37;

    B36:
        if (w8 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        AtlasImage.set_SpriteName(/* … */);
        if (x26 == 0) goto B31;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x22 == 0) goto B31;
        VirtualLivePenlightSelector.SetUnitType(/* … */);
        if (x0 == 0) goto B31;
        VirtualLivePenlightSelector.SetColor(/* … */);
        if (w20 == 0) goto B42;
        if (x0 == 0) goto B31;
        VirtualLivePenlightSelector.Hide(/* … */);

    B42:
        return;

    B31:
        UnresolvedCall();
    }

    public void SetVisible(bool isVisible)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Selectable.image;
        if (x0 == 0) goto B22;
        TailJumpIndirect(x3);

    B19:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Selectable.image;
        if (x0 == 0) goto B22;
        TailJumpIndirect(x3);

    B22:
        UnresolvedCall();
    }

    public override void Setup()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        VirtualLiveDialSelectorBase.Setup(/* … */);
        if (x0 == 0) goto B24;
        UnitIconFancyScroll.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        VirtualLivePenlightSelector.CreateUnitCellList(/* … */);
        if (x20 == 0) goto B24;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetActive(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B24;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B24;
        UI.CustomButton.SetActive(/* … */);
        CallIndirect(x9);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B22;
        if (w20 != 0) goto B23;
        VirtualLivePenlightSelector.SetupNormalGameCharacterView(/* … */);
        goto B23;

    B22:
        VirtualLivePenlightSelector.SetupSubGameCharacterView(/* … */);

    B23:
        VirtualLivePenlightSelector.Hide(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void SetupNormalGameCharacterView(bool shouldPlayShowAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B35;
        UnitIconFancyScroll.Open(/* … */);
        goto B12;

    B9:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UI.CustomButton.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B19;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B17:
        if (x0 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        CallIndirect(x9);

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B27;

    B21:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 == 0) goto B28;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        VirtualLivePenlightSelector.GetUnitIdByColor(/* … */);
        goto B29;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B27:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if (w0 != 0) goto B22;

    B28:

    B29:
        if (x20 == 0) goto B35;
        UnitIconFancyScroll.FindIndex(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UnitIconFancyScroll.GetItemByIndex(/* … */);
        if (x0 == 0) goto B34;
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitTypeNormalGameCharacter);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void SetupSubGameCharacterSelector(int subGameCharacterPenlightColorGroupId)
    {
        // Generated implementations: 1, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B13;
        VirtualLivePenlightSelector.CreateUnitCellList(/* … */);
        if (x20 == 0) goto B14;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        if (x0 == 0) goto B14;
        UnitIconFancyScroll.Setup(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnitIconFancyScroll.GetItemByIndex(/* … */);
        if (x0 == 0) goto B14;
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UI.UIPartsTabGroup.Setup(/* … */);
        VirtualLivePenlightSelector.SetTabIconImage(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupSubGameCharacterView(bool shouldPlayShowAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B35;
        UnitIconFancyScroll.Open(/* … */);
        goto B12;

    B9:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UI.CustomButton.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B19;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B17:
        if (x0 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        CallIndirect(x9);

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B27;

    B21:
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 == 0) goto B28;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        VirtualLivePenlightSelector.GetSubGameUnitIdByColor(/* … */);
        goto B29;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B27:
        UnresolvedCall();
        _ = Core.VirtualLive.PenlightColorData.ExistSubGameCharacterPenlightColor;
        if (w0 != 0) goto B22;

    B28:

    B29:
        if (x20 == 0) goto B35;
        UnitIconFancyScroll.FindIndex(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UnitIconFancyScroll.GetItemByIndex(/* … */);
        if (x0 == 0) goto B34;
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitTypeSubGameCharacter);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void Show(bool shouldShowUnitListButton, Action onCompleted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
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

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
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
        if (x24 != 0) goto B13;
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
        if (w22 == 0) goto B19;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B19:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B22:
        UnresolvedCall();
    }

    public override void Show(Action onCompleted)
    {
        TailCall(Sekai.VirtualLivePenlightSelector.Show);
    }

    public void SyncColorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w10, #0
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.VirtualLivePenlightSelector.SetUnitType);

    B6:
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

    public PenlightColorData get_CurrentCharacterColorData()
    {
        // cmp w9, #0
        return Result();
    }

    public VirtualLivePenlightSelector.DisplayType get_CurrentDisplayType()
    {
        return Result();
    }

    public UnitIconFancyScroll get_CurrentUnitSelector()
    {
        // cmp w8, #0
        return Result();
    }

    public float get_ListViewInterval()
    {
        if (w8 == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public List<ListViewItem> get_ListViewItems()
    {
        if (w8 == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public CustomButton get_MultiModeButton()
    {
        return Result();
    }

    public CustomButton get_OffButton()
    {
        return Result();
    }

    public int get_SelectedIndex()
    {
        return Result();
    }

    public CustomButton get_UnitListButton()
    {
        return Result();
    }

    private DialListView get_currentListView()
    {
        // cmp w8, #0
        return Result();
    }

    private DialListView get_notUsedListView()
    {
        // cmp w8, #0
        return Result();
    }

    private void set_SelectedIndex(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 6.
}
