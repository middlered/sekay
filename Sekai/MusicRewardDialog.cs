// Sekai.MusicRewardDialog
namespace Sekai;

class MusicRewardDialog
{
    public MusicRewardDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        RewardUtility.GetDialogRewardMessage(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B6:
        UnresolvedCall();
    }

}
