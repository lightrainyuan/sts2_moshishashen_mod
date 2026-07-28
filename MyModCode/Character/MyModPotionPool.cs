using BaseLib.Abstracts;
using MyMod.MyModCode.Extensions;
using Godot;

namespace MyMod.MyModCode.Character;

public class MyModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => MyMod.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}