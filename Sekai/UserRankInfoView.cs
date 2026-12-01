// Sekai.UserRankInfoView
namespace Sekai;

class UserRankInfoView
{
    public UserRankInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(GetAnotherProfileResponse response, bool isSvl)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        // cmp w21, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        LevelUtility.GetLvMax(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w9, w20
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x19 == 0) goto B8;
        UIPartsGaugeExp.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Refresh(GetUserProfileResponse response, bool isSvl)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        // cmp w21, #0
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        LevelUtility.GetLvMax(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w9, w21
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x19 == 0) goto B9;
        UIPartsGaugeExp.Setup(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
