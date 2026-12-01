// Sekai.Mysekai.HashTagList
namespace Sekai.Mysekai;

class HashTagList
{
    public HashTagList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalculateHashTagWidth(string hashTag)
    {
        if (x0 == 0) goto B5;
        UI.UIPartsHashTag.SetTagText(/* … */);
        if (x0 == 0) goto B5;
        UI.UIPartsHashTag.ApplyLayout(/* … */);
        if (x0 == 0) goto B5;
        UI.UIPartsHashTag.GetWidth(/* … */);
        if (x0 == 0) goto B5;
        UI.UIPartsHashTagGroup.GetLayoutSpacing(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private List<List<MasterMysekaiFixtureTag>> CreateHashTagGroupList(MasterMysekaiFixtureTag[] hashTags)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B32;

    B4:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B37;
        if (x21 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B12:
        if (x23 == 0) goto B37;
        Mysekai.HashTagList.CalculateHashTagWidth(/* … */);
        if (x0 == 0) goto B37;
        UI.UIPartsHashTagGroup.GetWidth(/* … */);
        // fcmp s1, s0
        if (ArmCondition.LE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B16:
        if (x22 == 0) goto B37;
        UnresolvedCall();
        // cmp w27, w8
        if (ArmCondition.LT) goto B12;
        goto B26;

    B19:
        // cmp w8, #1
        if (x22 == 0) goto B33;
        if (ArmCondition.LT) goto B37;

    B22:
        if (x23 == 0) goto B37;
        Mysekai.HashTagList.CalculateHashTagWidth(/* … */);
        if (x0 == 0) goto B37;
        UI.UIPartsHashTagGroup.GetWidth(/* … */);
        // fcmp s9, s0
        if (ArmCondition.GT) goto B37;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B22;

    B26:
        if (x21 == 0) goto B37;

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);

    B32:
        return Result();

    B33:
        if (ArmCondition.LT) goto B37;
        if (x8 == 0) goto B37;
        Mysekai.HashTagList.CalculateHashTagWidth(/* … */);
        if (x0 == 0) goto B37;
        UI.UIPartsHashTagGroup.GetWidth(/* … */);
        // fcmp s8, s0

    B37:
        UnresolvedCall();
    }

    private bool NeedsAddGroup(float sumWidth, float hashTagWidth)
    {
        if (x0 == 0) goto B2;
        UI.UIPartsHashTagGroup.GetWidth(/* … */);
        // fcmp s1, s0
        return Result();

    B2:
        UnresolvedCall();
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        UI.UIPartsHashTagGroup.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void RefreshListView(bool resetScrollPosition = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.Show(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w9 == 0) goto B24;

    B19:
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);

    B6:
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.Hide(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w9 != 0) goto B19;

    B24:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);

    B14:
        UnresolvedCall();
    }

    public void SetupData(MasterMysekaiFixtureTag[] hashTags, int[] selectedTagIds, Action<UIPartsHashTagViewModel> onSelectTag)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.HashTagList.CreateHashTagGroupList(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B7;

    B5:
        TailCall(Unresolved);

    B6:
        if (x19 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    private void UpdateEnabledScroll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.UpdateEnalbeScroll);
    }

}
