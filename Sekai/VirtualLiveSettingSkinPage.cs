// Sekai.VirtualLiveSettingSkinPage
namespace Sekai;

class VirtualLiveSettingSkinPage
{
    public VirtualLiveSettingSkinPage()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateData()
    {
        // Generated implementations: 3, 92 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        if (x19 == 0) goto B114;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        if (x26 == 0) goto B114;
        // cmp w8, #1
        if (x21 == 0) goto B36;
        if (ArmCondition.LT) goto B37;

    B13:
        UnresolvedCall();
        CallConstructor<AvatarSkinCell.CostumeViewData>(/* … */);
        if (x23 == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w21, w24
        if (ArmCondition.NE) goto B24;
        if (w8 == 0) goto B24;
        goto B33;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B32;
        if (x8 == 0) goto B114;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #0
        goto B33;

    B32:

    B33:
        if (x0 == 0) goto B114;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B13;
        goto B37;

    B36:
        if (ArmCondition.GE) goto B113;

    B37:
        if (x19 == 0) goto B114;
        UnresolvedCall();
        if (w0 == 0) goto B41;
        // cmp w2, #1
        if (ArmCondition.LT) goto B42;
        System.Array.Clear(/* … */);
        goto B42;

    B41:

    B42:
        if (x28 == 0) goto B114;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if (w8 == 0) goto B109;
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B114;
        if (x24 == 0) goto B114;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        if (x26 == 0) goto B114;
        // cmp w8, #1
        if (ArmCondition.LT) goto B64;

    B54:
        UnresolvedCall();
        CallConstructor<AvatarSkinCell.AccessoryViewData>(/* … */);
        if (x24 == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        // cmp w22, w25
        // ccmp w8, #0, #4, eq
        if (x0 == 0) goto B114;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B54;

    B64:
        if (x19 == 0) goto B114;
        UnresolvedCall();
        if (w0 == 0) goto B107;
        // cmp w2, #1
        if (ArmCondition.LT) goto B68;
        System.Array.Clear(/* … */);

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B114;
        if (x23 == 0) goto B114;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        if (x25 == 0) goto B114;
        // cmp w8, #1
        if (ArmCondition.LT) goto B88;

    B78:
        UnresolvedCall();
        CallConstructor<AvatarSkinCell.CoordinateViewData>(/* … */);
        if (x23 == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B83;
        goto B84;

    B82:
        if ((w9 & (1UL << 0)) != 0) goto B84;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        // cmp w22, w24
        // ccmp w8, #0, #4, eq
        if (x0 == 0) goto B114;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B78;

    B88:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x23 != 0) goto B94;
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B94:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x21 != 0) goto B100;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B100:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        if (x21 != 0) goto B106;
        if (w9 != 0) goto B105;
        UnresolvedCall();

    B105:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B106:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B107:
        if ((w8 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B109:
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();

    B111:
        UnresolvedCall();
        // cmp w8, #0
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B113:
        UnresolvedCall();
        CallConstructor<AvatarSkinCell.CostumeViewData>(/* … */);

    B114:
        UnresolvedCall();
    }

    public override void Decide()
    {
        TailCall(Sekai.VirtualLiveSettingSkinPage.ExecuteAPI);
    }

    private void ExecuteAPI()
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
        CallConstructor<UserAvatarRequest>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B27;
        if (x21 == 0) goto B27;
        if (w8 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B23;

    B13:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B24;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B25;

    B17:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B21;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B22;

    B21:

    B22:

    B23:

    B24:

    B25:
        UnresolvedCall();
        CallConstructor<PutUserAvatarAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public AvatarSkinCell.ViewData GetCurrentData()
    {
        return Result();
    }

    public override string GetName()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(Sekai.WordingManager.Get);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public VirtualLiveSettingSkinPage.SkinType GetSkinType()
    {
        return Result();
    }

    public override void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override void InitializeData()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.VirtualLiveSettingSkinPage.CreateData);

    B2:
        return;
    }

    private void InitializeList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    private void InitializeTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        CallIndirect(x8);
        return;

    B7:
        UnresolvedCall();
    }

    public bool IsOnlyDefault()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #2
        return Result();
    }

    private void OnClickCell(AvatarSkinCell cell)
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        // cmp w22, w0
        if (ArmCondition.EQ) goto B24;
        if (x8 == 0) goto B11;
        goto B11;

    B10:
        if (x20 == 0) goto B25;

    B11:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B17;
        if (x23 == 0) goto B18;

    B15:
        if (x22 != 0) goto B21;
        goto B25;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B25;

    B21:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnFinishAPI(APICore<UserAvatarRequest, UserAvatarResponse> param)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        CallIndirect(x8);
        CP.SystemUtility.SafeCallback(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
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
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AvatarSkinCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnTabSelectIndexChanged(int index)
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

    B2:
        if (x20 == 0) goto B55;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w8 == 0) goto B13;

    B7:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B55;
        goto B19;

    B12:
        if (w8 != 0) goto B7;

    B13:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B55;
        goto B19;

    B16:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B55;

    B19:
        UI.CustomText.SetWordingKey(/* … */);
        if (x0 == 0) goto B55;
        UI.CustomText.UpdateWordingText(/* … */);
        if (w8 == 0) goto B31;

    B21:
        if (x21 != 0) goto B35;
        goto B32;

    B23:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B25:
        if (w8 == 0) goto B53;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B21;

    B31:
        UnresolvedCall();
        if (x21 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B43;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        goto B48;

    B43:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;

    B48:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B50;
        // cmp w9, #0

    B50:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        VirtualLiveSettingSkinPage.InitializeList(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B55:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        CallIndirect(x9);
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        CallIndirect(x8);
        return;

    B3:
        UnresolvedCall();
    }

    public override void Setup()
    {
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveSettingSkinPage.InitializeTab);
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B9;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #0

    B8:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
