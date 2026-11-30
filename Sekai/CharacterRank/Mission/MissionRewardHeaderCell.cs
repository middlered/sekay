// Sekai.CharacterRank.Mission.MissionRewardHeaderCell
namespace Sekai.CharacterRank.Mission;

class MissionRewardHeaderCell
{
    public MissionRewardHeaderCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(int rewardExp, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.CharacterRank.Mission.MissionRewardCell.Setup);

    B4:
        UnresolvedCall();
    }

}
