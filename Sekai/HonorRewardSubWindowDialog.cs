// Sekai.HonorRewardSubWindowDialog
namespace Sekai;

class HonorRewardSubWindowDialog
{
    public HonorRewardSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private int GetLiveMasterHonorMissionProgress(MasterHonor masterHonor, int level)
    {
        // Generated implementations: 3, 104 bytes total.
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
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterHonorMissions(/* … */);
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B20;
        if (x1 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x1 != 0) goto B24;

    B21:
        if (w10 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B8;

    B6:
        System.String.Format(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B8:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    public void Setup(MasterHonor master, int level)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        HonorRewardSubWindowDialog.GetLiveMasterHonorMissionProgress(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        HonorUtility.CreateHonorImage(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.DialogBase.Open);

    B9:
        UnresolvedCall();
    }

    public void Setup(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterHonor(/* … */);
        HonorRewardSubWindowDialog.Setup(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        TailCall(Sekai.DialogBase.Open);

    B7:
        UnresolvedCall();
    }

    public void Setup(UserResource resource, DialogBase.OpenSE se)
    {
        TailCall(Sekai.HonorRewardSubWindowDialog.Setup);
    }

}
