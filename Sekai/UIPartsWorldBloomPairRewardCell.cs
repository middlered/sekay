// Sekai.UIPartsWorldBloomPairRewardCell
namespace Sekai;

class UIPartsWorldBloomPairRewardCell
{
    public UIPartsWorldBloomPairRewardCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private static string GetChapterText(int chapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnDestroy()
    {
        TailCall(Sekai.UIPartsWorldBloomPairRewardCell.ReleaseHonor);
    }

    private void ReleaseHonor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        if (x9 == 0) goto B4;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;
        goto B4;

    B18:
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x19 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        goto B25;

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int thresholdPoint, List<UserResource> resources, int leftChapterNo, int rightChapterNo, bool isCleared, Action<List<UserResource>> onClick)
    {
        // Generated implementations: 1, 44 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UIPartsWorldBloomPairRewardCell.GetChapterText(/* … */);
        if (x26 == 0) goto B33;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B5:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        UIPartsWorldBloomPairRewardCell.GetChapterText(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B76;
        UnresolvedCall();
        if (x25 == 0) goto B33;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B33;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B13:
        if (w8 == 0) goto B76;
        UnresolvedCall();
        if (x23 == 0) goto B33;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (w21 == 0) goto B19;
        if (x8 == 0) goto B33;
        System.String.IsNullOrEmpty(/* … */);
        goto B20;

    B19:

    B20:
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsWorldBloomPairRewardCell.ReleaseHonor(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B30;

    B23:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B33;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B35;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B23;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B24;

    B33:
        UnresolvedCall();

    B34:

    B35:
        CallIndirect(x9);

    B36:
        if (x20 == 0) goto B70;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x20 == 0) goto B71;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if (x0 == 0) goto B72;
        _ = UserResource.ResourceType;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterHonor(/* … */);
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        HonorUtility.Instantiate(/* … */);
        if (x1 == 0) goto B36;
        if (x0 == 0) goto B74;
        UnresolvedCall();
        goto B36;

    B59:
        UserResourceFactory.CreateThumbnail(/* … */);
        goto B36;

    B60:
        if (x20 == 0) goto B68;

    B61:
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);

    B68:
        if (x19 != 0) goto B78;
        return;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();

    B78:
        UnresolvedCall();
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B61;
        goto B68;

    B94:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
