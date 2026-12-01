// Sekai.UI.SelectedCostumeView
namespace Sekai.UI;

class SelectedCostumeView
{
    public SelectedCostumeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetThumbnail(int id, UnitType selectUnitType, Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B4;
        UIPartsThumbnail.Stretch(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetUp(SelectedCostumeView.ViewModel viewModel)
    {
        if (x1 == 0) goto B2;
        UI.SelectedCostumeView.SetThumbnail(/* … */);
        UI.SelectedCostumeView.SetThumbnail(/* … */);
        TailCall(Sekai.UI.SelectedCostumeView.SetThumbnail);

    B2:
        UnresolvedCall();
    }

}
