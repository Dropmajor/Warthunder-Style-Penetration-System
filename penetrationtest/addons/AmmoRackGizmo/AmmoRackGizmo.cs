#if TOOLS
using Godot;
using System;

[Tool]
public partial class AmmoRackGizmo : EditorNode3DGizmoPlugin
{
	public AmmoRackGizmo(EditorUndoRedoManager undoRedo)
	{
        CreateMaterial("AmmoGizmoMaterial", new Color(0, 1, 0));
    }

    public AmmoRackGizmo()
    {
        CreateMaterial("AmmoGizmoMaterial", new Color(0, 1, 0));
    }

    public override void _Redraw(EditorNode3DGizmo gizmo)
    {
        base._Redraw(gizmo);
        gizmo.Clear();
        var ammoRack = (AmmoRack)gizmo.GetNode3D();

        float diameter = ammoRack._shellDiameter * 1.57f;
        var shellLineSet = new[]
        {
            //top
            new Vector3(-diameter / 2,-ammoRack._shellHeight / 2,-diameter / 2),
            new Vector3(-diameter / 2,ammoRack._shellHeight / 2, -diameter / 2),
                              
            new Vector3(-diameter / 2,ammoRack._shellHeight / 2,-diameter / 2),
            new Vector3(diameter / 2, ammoRack._shellHeight / 2,-diameter / 2),
                              
            new Vector3(diameter / 2,ammoRack._shellHeight / 2, -diameter / 2),
            new Vector3(diameter / 2,-ammoRack._shellHeight / 2,-diameter / 2),

            new Vector3(diameter / 2,-ammoRack._shellHeight / 2, -diameter / 2),
            new Vector3(-diameter / 2,-ammoRack._shellHeight / 2,-diameter / 2),   
            
            new Vector3(-diameter / 2,-ammoRack._shellHeight / 2,diameter / 2),
            new Vector3(-diameter / 2,ammoRack._shellHeight / 2, diameter / 2),
                            
            new Vector3(-diameter / 2,ammoRack._shellHeight / 2,diameter / 2),
            new Vector3(diameter / 2,ammoRack._shellHeight / 2, diameter / 2),
                             
            new Vector3(diameter / 2,ammoRack._shellHeight / 2, diameter / 2),
            new Vector3(diameter / 2,-ammoRack._shellHeight / 2,diameter / 2),
                            
            new Vector3(diameter / 2,-ammoRack._shellHeight / 2, diameter / 2),
            new Vector3(-diameter / 2,-ammoRack._shellHeight / 2,diameter / 2),  

            new Vector3(-diameter / 2,ammoRack._shellHeight / 2, -diameter / 2),
            new Vector3(-diameter / 2,ammoRack._shellHeight / 2, diameter / 2),

            new Vector3(diameter / 2,ammoRack._shellHeight / 2, -diameter / 2),
            new Vector3(diameter / 2,ammoRack._shellHeight / 2, diameter / 2),

            new Vector3(diameter / 2,-ammoRack._shellHeight / 2, -diameter / 2),
            new Vector3(diameter / 2,-ammoRack._shellHeight / 2, diameter / 2),
        };

        float halfZWidth = (ammoRack._ammoRackDepth - 1) * diameter / 2f;
        float halfXWidth = (ammoRack._ammoRackWidth - 1) * diameter / 2f;
        for (int i = 0; i < ammoRack._ammoRackDepth; i++)
        {
            float zOffset = diameter * i;
            for (int j = 0; j < ammoRack._ammoRackWidth; j++)
            {
                float xOffset = diameter * j;
                Vector3 totalOffset = new Vector3(xOffset - halfXWidth, 0, zOffset - halfZWidth);
                for (int k = 0; k < shellLineSet.Length - 1; k++)
                {
                    Vector3 start = shellLineSet[k] + totalOffset;
                    Vector3 end = shellLineSet[k + 1] + totalOffset;
                    gizmo.AddLines([start, end], GetMaterial("AmmoGizmoMaterial", gizmo));
                }
            }
        }
    }

    public override string _GetGizmoName()
    {
        return "Ammo Gizmo";
    }

    public override bool _HasGizmo(Node3D forNode3d)
    {
        return forNode3d is AmmoRack;
    }
}
#endif
