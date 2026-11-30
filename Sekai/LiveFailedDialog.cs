// Sekai.LiveFailedDialog
namespace Sekai;

class LiveFailedDialog
{
    public LiveFailedDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    public void Setup(LiveTournamentMode tournamentMode = (LiveTournamentMode)0)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B9;
        goto B6;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        // cmp w20, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B16:
        if (w8 == 0) goto B29;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B18:
        System.String.Format(/* … */);
        if (x19 != 0) goto B25;
        goto B31;

    B20:
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B31;

    B25:
        CallIndirect(x9);

    B26:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B25;

    B31:
        UnresolvedCall();
    }

}
