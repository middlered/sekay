// Sekai.UI.Dialog.MusicDetail.VocalVersionPage
namespace Sekai.UI.Dialog.MusicDetail;

class VocalVersionPage
{
    public VocalVersionPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(int musicId, Action cellTap)
    {
        // Generated implementations: 3, 124 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B64;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x23 == 0) goto B64;
        _ = MasterMusicAllModel.MusicVocals;
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x22 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x23 == 0) goto B64;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B111;

    B19:

    B111:
        CallIndirect(x8);
        if (x0 == 0) goto B56;
        goto B24;

    B22:
        MusicShopDetailVersionInfoCell.SetLocked(/* … */);

    B113:
        if (x23 == 0) goto B56;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B58;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B115;

    B37:

    B115:
        CallIndirect(x8);
        if (x23 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B57;
        _ = MasterMusicVocalModel.IsStreamingLiveVersion;
        if (w0 != 0) goto B113;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B60;
        MusicShopDetailVersionInfoCell.SetUp(/* … */);
        if (x8 == 0) goto B61;
        // cmp w8, #3
        if (ArmCondition.NE) goto B113;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        _ = MasterMusicVocalModel.ReleaseConditionId;
        if (x26 == 0) goto B63;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x26 != 0) goto B119;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B119:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B55;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        goto B113;

    B55:
        MusicShopDetailVersionInfoCell.SetLocked(/* … */);
        goto B113;

    B56:
        UnresolvedCall();
        goto B66;

    B57:
        UnresolvedCall();
        goto B66;

    B58:
        UnresolvedCall();
        goto B66;

    B59:
        UnresolvedCall();
        goto B66;

    B60:
        UnresolvedCall();
        goto B66;

    B61:
        UnresolvedCall();
        goto B66;

    B62:
        UnresolvedCall();
        goto B66;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;

    B121:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();

    B95:
        if (x19 == 0) goto B103;
        if (x9 == 0) goto B100;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B98;

    B100:
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        CallIndirect(x8);

    B103:
        if (x0 != 0) goto B123;
        return;

    B123:
        UnresolvedCall();

    B124:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
