// Sekai.MusicShopDetailVersionInfoCell
namespace Sekai;

class MusicShopDetailVersionInfoCell
{
    public MusicShopDetailVersionInfoCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLocked(bool locked, MasterReleaseCondition master, Action onTapReleaseConditionsBalloon)
    {
        // Generated implementations: 2, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetUp(MasterMusicVocalModel masterVocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        _ = MasterMusicVocalModel.Caption;
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetVocalOrHyphenText(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        MusicShopDetailVersionInfoCell.SetLocked(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B9:
        UnresolvedCall();
    }

}
