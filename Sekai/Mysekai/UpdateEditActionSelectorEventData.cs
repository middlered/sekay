// Sekai.Mysekai.UpdateEditActionSelectorEventData
namespace Sekai.Mysekai;

class UpdateEditActionSelectorEventData
{
    public UpdateEditActionSelectorEventData(FixtureController target, bool isEnableDecideButton, bool isEnableCancelButton, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B4;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        Mysekai.FixtureController.CanCleanUp(/* … */);
        Mysekai.FixtureController.CanRotation(/* … */);
        Mysekai.UpdateEditActionSelectorEventData.CreateFixtureOffset(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public UpdateEditActionSelectorEventData(FixtureController target, bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDecideButton, bool isEnableCancelButton, bool isUpdatePosition, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x22 == 0) goto B4;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        Mysekai.UpdateEditActionSelectorEventData.CreateFixtureOffset(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public UpdateEditActionSelectorEventData(Vector3 position, bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDecideButton, bool isEnableCancelButton, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private float CreateFixtureOffset(FixtureController target)
    {
        if (x1 == 0) goto B4;
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        _ = Mysekai.FixtureController.GridSizeOrigin;
        if (w21 == 0) goto B3;
        _ = Mysekai.FixtureController.GridSizeOrigin;
        _ = Mysekai.FixtureController.GridSizeOrigin;
        // fcmp s0, s1
        // fcmp s0, s2
        return Result();

    B3:
        // fcmp s0, s1
        // fcmp s0, s2
        return Result();

    B4:
        UnresolvedCall();
    }

    public UpdateEditActionSelectorEventData.ContentListSetType get_ContentListSetTypeValue()
    {
        return Result();
    }

    public bool get_IsEnableCancelButton()
    {
        return Result();
    }

    public bool get_IsEnableDecideButton()
    {
        return Result();
    }

    public bool get_IsShowDeleteButton()
    {
        return Result();
    }

    public bool get_IsShowRotation()
    {
        return Result();
    }

    public bool get_IsShowSelector()
    {
        return Result();
    }

    public bool get_IsUpdatePosition()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public Vector3 get_Target()
    {
        return Result();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

}
