// Sekai.InGameCutInCharacterUnlockDialog
namespace Sekai;

class InGameCutInCharacterUnlockDialog
{
    public InGameCutInCharacterUnlockDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    private void Setup(int mainCharacterId, int pairCharacterId, int level)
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
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B18;
        BondsUtility.GetMasterBondRewards(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        SubWindowDialog.SetMessageBodyText(/* … */);

    B14:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        AssetBundleNames.GetInGameVoiceFileName(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B39:
        DialogBase.Open(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B36;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B17;

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int mainCharacterId, int pairCharacterId, int level, DialogBase.OpenSE se)
    {
        TailCall(Sekai.InGameCutInCharacterUnlockDialog.Setup);
    }

    // Generated implementations without a unique parent method: 1.
}
