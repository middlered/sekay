// Sekai.ChallengeLiveFinalConfirmStageInfo
namespace Sekai;

class ChallengeLiveFinalConfirmStageInfo
{
    public ChallengeLiveFinalConfirmStageInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClickReward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ChallengeLiveRewardConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B77;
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

    B77:
        if (x21 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.GetCurrentChallengeLiveSoloStages(/* … */);
        if (x0 == 0) goto B55;
        // cmp w8, #1
        ChallengeLiveStageGauge.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.GetCurrentChallengeLiveSoloStages(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterChallengeLiveStages(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterChallengeLiveHighScoreRewards(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UserDataManager.GetChallengeLiveSoloResult(/* … */);
        if (x0 == 0) goto B55;
        if (x21 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B54;
        // cmp w8, w26
        if (ArmCondition.LE) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B24;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B55;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B55;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B69;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B55;
        if (w9 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B70;
        goto B75;

    B69:
        if (w8 == 0) goto B75;

    B70:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B76;

    B43:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B74;
        UnityEngine.Object.Destroy(/* … */);
        if (x20 != 0) goto B48;
        goto B51;

    B74:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x20 != 0) goto B48;
        goto B51;

    B41:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w8 != 0) goto B70;

    B75:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;

    B76:
        if (x20 == 0) goto B51;

    B48:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Transform.set_localScale(/* … */);

    B51:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B55;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B55;
        CallIndirect(x9);
        return;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
