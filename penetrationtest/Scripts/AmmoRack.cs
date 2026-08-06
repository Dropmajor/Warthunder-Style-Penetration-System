using Godot;
using System.Collections.Generic;

[Tool]
public partial class AmmoRack : Node3D
{
    
    public int currentQuantity;
    [Export(PropertyHint.None, "suffix:mm")]
    float ShellDiameter
    {
        get => _shellDiameter * 1000;
        set
        {
            _shellDiameter = value / 1000;
            UpdateGizmos();
        }
    }
    public float _shellDiameter = 0.05f;

    [Export(PropertyHint.None, "suffix:cm")]
    float ShellHeight
    {
        get => _shellHeight * 100;
        set
            {
            _shellHeight = value / 100;
            UpdateGizmos();
        }
    }
    public float _shellHeight = 0.05f;
    [Export]
    int AmmoRackDepth
    {
        get => _ammoRackDepth;
        set
        {
            _ammoRackDepth = value;
            UpdateGizmos();
        }
    }
    public int _ammoRackDepth = 1;
    [Export]
    int AmmoRackWidth
    {
        get => _ammoRackWidth;
        set
        {
            _ammoRackWidth = value;
            UpdateGizmos();
        }
    }
    public int _ammoRackWidth = 10;
    [Export]
    PackedScene AmmoDamageModelPrefab;
    public DamageableComponent[] Ammo;
    [Export]
    public PackedScene ammoRackSidePiece;
    [Export]
    public PackedScene ammoRackCornerPiece;

    public void CreateAmmo()
    {
        List<DamageableComponent> ammoPieces = new List<DamageableComponent>();
        DamageableComponent firstAmmoPiece = (DamageableComponent)AmmoDamageModelPrefab.Instantiate();
        float prefabWidth = firstAmmoPiece.GetAabb().Size.X;
       
        float diameter = _shellDiameter * 1.57f;
        float diameterDiff = diameter / prefabWidth;
        float heightDiff = _shellHeight / firstAmmoPiece.GetAabb().Size.Y;
        Vector3 scalingFactor = new Vector3(diameterDiff, heightDiff, diameterDiff);

        float halfZWidth = (_ammoRackDepth - 1) * diameter / 2f;
        float halfXWidth = (_ammoRackWidth - 1) * diameter / 2f;

        for (int i = 0; i < _ammoRackDepth; i++)
        {
            float yOffset = diameter * i;
            for (int j = 0; j < _ammoRackWidth; j++)
            {
                DamageableComponent ammoPiece = (DamageableComponent)AmmoDamageModelPrefab.Instantiate();
                float xOffset = (diameter * j);
                ammoPiece.Position = new Vector3(xOffset - halfXWidth, 0, yOffset - halfZWidth);
                ammoPiece.Scale = scalingFactor;
                this.AddChild(ammoPiece);
                ammoPieces.Add(ammoPiece);
            }
        }

        CreateVisualRack();
        Ammo = ammoPieces.ToArray();
    }



    private void CreateVisualRack()
    {
        float diameter = _shellDiameter * 1.57f;
        float[] heights = { _shellHeight * 0.05f, -_shellHeight * 0.4f };
        for(int i = 0; i < heights.Length; i++)
        {
            int offsetSign = 1;
            for (int j = 0; j < 2; j++)
            {
                MeshInstance3D ammoContainerTop = (MeshInstance3D)ammoRackSidePiece.Instantiate();
                MeshInstance3D ammoContainerSide = (MeshInstance3D)ammoRackSidePiece.Instantiate();
                this.AddChild(ammoContainerTop);
                this.AddChild(ammoContainerSide);
                float widthDiff = (_ammoRackWidth * diameter) / ammoContainerTop.GetAabb().Size.X;
                float depthDiff = (_ammoRackDepth * diameter) / ammoContainerTop.GetAabb().Size.X;
                ammoContainerTop.Scale *= new Vector3(widthDiff, 1, 1);
                ammoContainerSide.Scale *= new Vector3(depthDiff, 1, 1);
                ammoContainerTop.Position = new Vector3(0, heights[i], (_ammoRackDepth * diameter * offsetSign) / 2 + ammoContainerTop.GetAabb().Size.Z/2 * offsetSign);
                ammoContainerSide.Position = new Vector3((_ammoRackWidth * diameter * offsetSign) / 2, heights[i], 0);
                ammoContainerSide.RotateY(Mathf.DegToRad(90));


                MeshInstance3D ammoRackTopCorner = (MeshInstance3D)ammoRackCornerPiece.Instantiate();
                MeshInstance3D ammoRackBottomCorner = (MeshInstance3D)ammoRackCornerPiece.Instantiate();
                this.AddChild(ammoRackTopCorner);
                this.AddChild(ammoRackBottomCorner);
                ammoRackTopCorner.Position = new Vector3((_ammoRackWidth * diameter * offsetSign) / 2, heights[i], (_ammoRackDepth * diameter) / 2);
                ammoRackBottomCorner.Position = new Vector3((_ammoRackWidth * diameter * offsetSign) / 2, heights[i], (_ammoRackDepth * diameter * -1) / 2);
                ammoRackBottomCorner.Scale = new Vector3(1 * offsetSign, -1, -1);
                ammoRackTopCorner.Scale = new Vector3(1 * offsetSign, 1, 1);
                offsetSign *= -1;

                ammoContainerTop.SetLayerMaskValue(2, true);
                ammoContainerSide.SetLayerMaskValue(2, true);
                ammoRackTopCorner.SetLayerMaskValue(2, true);
                ammoRackBottomCorner.SetLayerMaskValue(2, true);
            }
        }
    }
}
