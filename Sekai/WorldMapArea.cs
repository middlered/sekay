// Sekai.WorldMapArea
namespace Sekai;

class WorldMapArea
{
    public WorldMapArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Highlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        WorldMapAreaContainer.Highlight(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B12;
        ColorFader.FindFadeTarget(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        return;

    B12:
        UnresolvedCall();
    }

    public bool IsExistNewTalk()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void Lowlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        WorldMapAreaContainer.Lowlight(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B9:
        if (x20 == 0) goto B12;
        ColorFader.FindFadeTarget(/* … */);
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B5;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B9;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void OnUpdateViewWorldMapCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B36;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B36;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B36;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.Transform.set_localScale);

    B36:
        UnresolvedCall();
    }

    private void SetUpShopIcons()
    {
        // Generated implementations: 1, 24 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B12;
        if (x23 == 0) goto B13;

    B6:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B108:
        if (x9 == 0) goto B109;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B9;

    B109:
        UnresolvedCall();
        goto B110;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B108;

    B16:
        UnresolvedCall();

    B17:

    B110:
        CallIndirect(x9);

    B19:
        if (x22 == 0) goto B61;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x22 == 0) goto B63;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B62;
        // cmp w9, w8
        if (ArmCondition.NE) goto B19;
        if (x21 == 0) goto B65;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B66;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B69;
        // cmp w23, w8
        if (ArmCondition.GT) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B75;
        WorldMapShopIcon.SetUp(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B74;
        UnityEngine.Transform.set_localPosition(/* … */);

    B49:
        if (x0 == 0) goto B72;
        UnresolvedCall();
        goto B19;

    B51:
        if (x20 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x19 != 0) goto B71;

    B60:
        return;

    B61:
        UnresolvedCall();
        goto B76;

    B62:
        UnresolvedCall();
        goto B76;

    B63:
        UnresolvedCall();
        goto B76;

    B64:
        UnresolvedCall();
        goto B76;

    B65:
        UnresolvedCall();
        goto B76;

    B66:
        UnresolvedCall();
        goto B76;

    B67:
        UnresolvedCall();
        goto B76;

    B68:
        UnresolvedCall();
        goto B76;

    B69:
        UnresolvedCall();
        goto B76;

    B70:
        UnresolvedCall();
        goto B76;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B76;

    B73:
        UnresolvedCall();
        goto B76;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B59;

    B114:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(WorldMapAreaContainer container, Camera uiCamera, WorldMapCamera worldMapCamera, UserArea userArea, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterArea(/* … */);
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = MasterAreaModel.ReleaseConditionId;
        if (x24 == 0) goto B33;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        // cmp w24, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        // cmp w24, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = MasterAreaModel.DisplayName;
        if (x24 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x24 == 0) goto B33;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.NE) goto B34;

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B33;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        WorldMapArea.SetupBalloon(/* … */);
        WorldMapArea.SetUpShopIcons(/* … */);
        if (x0 == 0) goto B33;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B33;
        TailCall(UnityEngine.Transform.set_localPosition);

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private void SetupBalloon(UserArea userArea, AreaTimeType areaTimeType)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B19;
        if (x25 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B9;

    B56:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        // cmp w26, w8
        if (ArmCondition.GE) goto B19;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B48;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 == 0) goto B59;
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B8;
        goto B16;

    B59:
        UnresolvedCall();
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B8;

    B16:
        if (x0 == 0) goto B48;
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if (x24 != 0) goto B56;
        goto B48;

    B19:
        if (x9 == 0) goto B48;
        if (ArmCondition.LT) goto B50;
        // cmp w10, w9
        // cmp w10, #0
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;

    B23:
        if (x0 != 0) goto B30;
        goto B48;

    B50:
        if (w9 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B47;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B29:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B30:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        if (x22 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B47;
        if (x0 == 0) goto B48;
        WorldMapBalloon.SetupRealityCollaboWorldView(/* … */);
        goto B47;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B44:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    public void SetupLimitedArea(Camera uiCamera, WorldMapCamera worldMapCamera, MasterArea masterArea, UserArea userArea, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = MasterAreaModel.DisplayName;
        if (x23 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x23 == 0) goto B22;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B23;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        WorldMapArea.SetupBalloon(/* … */);
        if (x0 == 0) goto B22;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B22;
        TailCall(UnityEngine.Transform.set_localPosition);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public void SwitchBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.LT) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B11;
        WorldMapBalloon.ChangeTo(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void UpdateStatus(UserArea userArea, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B5;
        // cmp x9, x1
        if (ArmCondition.NE) goto B7;

    B5:
        UnresolvedCall();
        TailCall(Sekai.WorldMapArea.SetupBalloon);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public WorldMapAreaContainer get_Container()
    {
        return Result();
    }

    public Transform get_HereRoot()
    {
        return Result();
    }

    public bool get_IsStay()
    {
        return Result();
    }

    public MasterAreaModel get_MasterArea()
    {
        return Result();
    }

    public MasterReleaseCondition get_MasterReleaseCondition()
    {
        return Result();
    }

    public Action<WorldMapArea> get_OnClickArea()
    {
        return Result();
    }

    public void set_IsStay(bool value)
    {
        return;
    }

    public void set_OnClickArea(Action<WorldMapArea> value)
    {
        TailCall(Unresolved);
    }

}
