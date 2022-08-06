using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpArcaneDragon : IStrategy
	{
		
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary 奈法利安 = StrategyUtils.FindMercenaryForName("奈法利安", mercenaries);
			Mercenary 鞭笞者特里高雷 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			Mercenary 雷诺 = StrategyUtils.FindMercenaryForName("雷诺·杰克逊", mercenaries);
			Mercenary 穆克拉 = StrategyUtils.FindMercenaryForName("穆克拉", mercenaries);
			Mercenary 米尔豪斯 = StrategyUtils.FindMercenaryForName("米尔豪斯·法力风暴", mercenaries);
			Mercenary 凯恩 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			Mercenary 珑心 = StrategyUtils.FindMercenaryForName("珑心", mercenaries);
			Mercenary 泰兰德 = StrategyUtils.FindMercenaryForName("泰兰德·语风", mercenaries);
			Target minHPTarget = StrategyUtils.FindMinHealthTarget(targets_opposite);

			if (鞭笞者特里高雷 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("反冲", 鞭笞者特里高雷)?.Id ?? -1
				});
			}
			if (奈法利安 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("龙人突袭", 奈法利安)?.Id ?? -1
				});
			}
			if (穆克拉 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("暴食香蕉", 穆克拉)?.Id ?? -1
				});
			}
			if (凯恩 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("大地践踏", 凯恩)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("坚韧光环", 凯恩)?.Id ?? -1
				});
			}
			if (泰兰德 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("坚韧光环", 凯恩)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("奥术齐射", 泰兰德)?.Id ?? -1
				});
			}
			if (米尔豪斯 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("奥术箭", 米尔豪斯)?.Id ?? -1
				});
			}
			if (珑心 != null)
			{
				if (泰兰德 == null && 穆克拉 == null && 奈法利安 == null && 鞭笞者特里高雷 == null && 雷诺 == null && 米尔豪斯 == null)
				{
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("天神之息", 珑心)?.Id ?? -1
					});
				}
				else
				{
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("星火祝福", 珑心)?.Id ?? -1
					});
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("天神之息", 珑心)?.Id ?? -1
					});
				}
			}
			if (雷诺 != null)
			{
				if (雷诺.)
				{

				}
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("宝藏是我的", 雷诺)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("傲人肌肉", 雷诺)?.Id ?? -1
				});

			}
			return list;
		}

		
		public string Name()
		{
			return PvpArcaneDragon.StrategyName;
		}

		
		public static string StrategyName = "奥术龙";
	}
}
