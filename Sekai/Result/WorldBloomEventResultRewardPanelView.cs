// Sekai.Result.WorldBloomEventResultRewardPanelView
namespace Sekai.Result;

class WorldBloomEventResultRewardPanelView
{
    public WorldBloomEventResultRewardPanelView()
    {
        TailCall(Sekai.Result.EventResultRewardPanelViewBase..ctor);
    }

    private string GetChapterText(int chapterNo)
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

    public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, bool isInBreakTime, MasterEvent masterEvent, MasterWorldBloom masterWorldBloom)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Result.EventResultRewardPanelViewBase.SetupInternal(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetCharacterColor(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        WorldBloomChapterUtility.GetSDCharacterSpriteName(/* … */);
        if (x21 == 0) goto B9;
        AtlasImage.set_SpriteName(/* … */);
        Result.WorldBloomEventResultRewardPanelView.GetChapterText(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

}
