using Godot;
using System;
using System.ComponentModel;
using static PenetrationSystem;

public partial class UIManager : Node3D
{
    public static UIManager instance;

    [ExportCategory("Caliber")]
    [Export]
    RichTextLabel caliberText;
    [Export]
    Slider shellCaliberSlider;
    [Export]
    RichTextLabel caliberTextLabel;

    [ExportCategory("Mass")]
    [Export]
    Slider shellMassSlider;
    [Export]
    RichTextLabel massText;

    [ExportCategory("Velocity")]
    [Export]
    Slider shellVelocitySlider;
    [Export]
    RichTextLabel velocityText;

    [ExportCategory("Distance")]
    [Export]
    Slider distance;
    [Export]
    RichTextLabel distanceText;
    
    [ExportCategory("Distance")]
    [Export]
    Control coreMassContainer;
    [Export]
    Slider coreMassSlider;
    [Export]
    RichTextLabel coreMassText;

    [ExportCategory("Distance")]
    [Export] 
    Control heFillerContainer;
    [Export]
    Slider heFillerSlider;
    [Export]
    RichTextLabel heFillerText;

    [Export]
    RichTextLabel totalPenetration;
    [Export]
    ButtonGroup typeButtons;

    public override void _Ready()
    {
        instance = this;
        shellMassSlider.ValueChanged += ShellMassSlider_ValueChanged;
        shellMassSlider.Value = Camera.mass;
        shellVelocitySlider.ValueChanged += ShellVelocitySlider_ValueChanged;
        shellVelocitySlider.Value = Camera.velocity;
        shellCaliberSlider.ValueChanged += ShellCaliberSlider_ValueChanged;
        shellCaliberSlider.Value = Camera.caliber;
        distance.ValueChanged += Distance_ValueChanged;
        distance.Value = Camera.distance;
        heFillerSlider.ValueChanged += HeFillerSlider_ValueChanged;
        heFillerSlider.Value = Camera.heFiller;
        heFillerContainer.Visible = false;
        coreMassSlider.ValueChanged += CoreMassSlider_ValueChanged;
        coreMassSlider.Value = Camera.coreMass;
        coreMassContainer.Visible = false;

        for(int i = 0; i < typeButtons.GetButtons().Count; i++)
        {
            ShellType type = (ShellType)i;
            typeButtons.GetButtons()[i].Connect("pressed", Callable.From(() => UpdateShellType(type))); 
        }
    }

    private void CoreMassSlider_ValueChanged(double value)
    {
        coreMassText.Text = value.ToString() + "kg";
        Camera.coreMass = (float)value;
        GetPenetration();
    }

    private void HeFillerSlider_ValueChanged(double value)
    {
        heFillerText.Text = value.ToString() + "g";
        Camera.heFiller = (int)value;
        GetPenetration();
    }

    private void Distance_ValueChanged(double value)
    {
        distanceText.Text = value.ToString() + "m";
        Camera.distance = (int)value;
        GetPenetration();
    }

    private void ShellCaliberSlider_ValueChanged(double value)
    {
        caliberText.Text = shellCaliberSlider.Value + "mm";
        Camera.caliber = (int)value;
        GetPenetration();
    }

    private void ShellVelocitySlider_ValueChanged(double value)
    {
        velocityText.Text = shellVelocitySlider.Value + "m/s";
        Camera.velocity = (float)value;
        GetPenetration();
    }

    private void ShellMassSlider_ValueChanged(double value)
    {
        massText.Text = shellMassSlider.Value + "kg";
        Camera.mass = (float)value;
        GetPenetration();

    }

    private void UpdateShellType(ShellType type)
    {
        Camera.type = type;
        caliberTextLabel.Text = "Caliber";
        heFillerContainer.Visible = false;
        coreMassContainer.Visible = false;
        switch(type)
        {
            case ShellType.APCR:
                caliberTextLabel.Text = "Core Caliber";
                coreMassContainer.Visible = true;
                break;
            case ShellType.APHE:
                heFillerContainer.Visible = true;
                break;
        }
        GetPenetration();
    }

    void GetPenetration()
    {
        Shell shell = Camera.CreateShell();
        shell.velocity = PenetrationSystem.CalculateVelocityAtDistance(shell, Camera.distance);
        totalPenetration.Text = "Penetration at " + distance.Value + "m: " + shell.CalculatePenetration(0);
    }
}
