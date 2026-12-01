// Sekai.StoryFavorite.StoryFavoriteSelectListView.ViewData
namespace Sekai.StoryFavorite;

class StoryFavoriteSelectListView.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public ViewData(MasterEventStory eventStory, bool hasComment, bool isSetting = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ViewData(MasterUnitStoryEpisodeGroup unitStoryEpisodeGroupMaster, bool hasComment, bool isSetting = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override bool Equals(object target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B48;
        System.Enum.ToString(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B49;

    B48:
        System.Enum.ToString(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B9:
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B14:

    B15:
        System.Enum.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B16:
        return Result();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (x8 == 0) goto B52;

    B21:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B22:
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (x8 == 0) goto B30;

    B25:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B31;

    B26:
        if (x8 != 0) goto B21;

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B51;

    B29:
        if (x8 != 0) goto B25;

    B30:

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        // cmp w20, w19
        // ccmp w21, w8, #0, eq
        return Result();
    }

    public Nullable<int> GetStoryId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B4:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B5:
        if (x8 != 0) goto B4;

    B6:
        return Result();
    }

    public string GetStoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        System.Enum.ToString(/* … */);
        return Result();
    }

    public bool IsAppearCharacters(int[] charaIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        StoryFavorite.StoryFavoriteSelectListView.ViewData.SetupCharaList(/* … */);
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void SetupCharaList()
    {
        // Generated implementations: 5, 464 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B62;
        if (x24 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B62;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEpisodeCharacters(/* … */);
        if (w8 == 0) goto B14;
        if (x22 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B9;

    B27:
        if (x8 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B62;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x22 != 0) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.LT) goto B61;
        goto B41;

    B40:
        // cmp w27, w8
        if (ArmCondition.GE) goto B61;

    B41:
        if (x19 == 0) goto B62;
        if (x8 == 0) goto B62;
        // cmp w9, w8
        if (ArmCondition.NE) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEpisodeCharacters(/* … */);
        if (w8 == 0) goto B48;
        if (x23 != 0) goto B52;
        goto B49;

    B48:
        UnresolvedCall();
        if (x23 != 0) goto B52;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B55;
        if (x23 != 0) goto B59;
        goto B56;

    B55:
        UnresolvedCall();
        if (x23 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B40;

    B61:
        return;

    B62:
        UnresolvedCall();
    }

    public bool get_IsEmpty()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        // cmp x8, #0
        return Result();
    }

}
