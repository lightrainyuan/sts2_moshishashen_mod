using BaseLib.Abstracts;
using BaseLib.Utils;
using MyMod.MyModCode.Character;

namespace MyMod.MyModCode.Potions;

[Pool(typeof(MyModPotionPool))]
public abstract class MyModPotion : CustomPotionModel;