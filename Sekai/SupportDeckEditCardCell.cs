// Sekai.SupportDeckEditCardCell
namespace Sekai;

class SupportDeckEditCardCell
{
    public SupportDeckEditCardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterEvent masterEvent, int gameCharacterId, CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        if (x21 == 0) goto B17;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B10;
        WorldBloomChapterUtility.GetSupportDeckBonus(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B17;
        CallIndirect(x9);
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B17;
        goto B15;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B15:
        CallIndirect(x9);
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

}
