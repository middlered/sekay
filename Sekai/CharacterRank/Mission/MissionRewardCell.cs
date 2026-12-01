// Sekai.CharacterRank.Mission.MissionRewardCell
namespace Sekai.CharacterRank.Mission;

class MissionRewardCell
{
    public MissionRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(int rewardExp, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        CharacterArchiveMissionUtility.GetRewardUserResource(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (x21 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x19 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B14;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

}
