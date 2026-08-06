using Godot;
using System.Linq;

public partial class DamageModel : Node3D
{
    [Export]
    DamageComponent[] modelComponents;
    [Export]
    AmmoRack[] AmmoRacks;

    public override void _Ready()
    { 
        foreach(AmmoRack rack in AmmoRacks)
        {
            rack.CreateAmmo();
        }
        VisualiseModel(true);
    }

    public DamageComponent[] GetAllModelComponents()
    {
        return AmmoRacks
            .SelectMany(x => x.Ammo)
            .Concat(modelComponents)
            .ToArray();
    }

    void VisualiseModel(bool visible)
    {
        foreach (DamageComponent component in modelComponents)
        {
            if(component is ArmourPlate plate)
            {
                //plate.Display(70);
            }
        }
    }
}
