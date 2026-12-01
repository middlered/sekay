// Sekai.DeckEditWorldBloomInitialModel
namespace Sekai;

class DeckEditWorldBloomInitialModel
{
    public DeckEditWorldBloomInitialModel(ScreenLayerDeckEdit.BootData bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B12;

    B9:
        return Result();

    B10:
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B13;

    B12:
        return Result();

    B13:
        return Result();
    }

    private int GetHeldWorldBloomSupportDeckIndex()
    {
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B2;

    B2:
        return Result();
    }

    public void SetInitialChapterType(DeckEditWorldBloomInitialModel.InitialChapterType initialChapterType)
    {
        return;
    }

    public void SetShouldSupportDeckCreateFlag(bool shouldCreateSupportDeck)
    {
        return;
    }

    public DeckEditWorldBloomInitialModel.InitialChapterType get_ChapterType()
    {
        return Result();
    }

    public bool get_ShouldCreateSupportDeck()
    {
        return Result();
    }

    public int get_SupportDeckIndex()
    {
        return Result();
    }

    private void set_ChapterType(DeckEditWorldBloomInitialModel.InitialChapterType value)
    {
        return;
    }

    private void set_ShouldCreateSupportDeck(bool value)
    {
        return;
    }

}
