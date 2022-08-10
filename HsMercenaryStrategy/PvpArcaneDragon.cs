using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpArcaneDragon : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries)
		{
			int 鞭笞者特里高雷 = StrategyUtils.FindMercenaryIndexForName("鞭笞者特里高雷", play_mercenaries);
			if (鞭笞者特里高雷 == 0)
				return (0, 鞭笞者特里高雷);
			else if (鞭笞者特里高雷 > 0)
				return (0, 鞭笞者特里高雷 + 1);
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			targets_opposite = targets_opposite.FindAll((Target t) => t.Enable == true);
			targets_friendly = targets_opposite.FindAll((Target t) => t.Enable == true);

			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary 奈法利安 = StrategyUtils.FindMercenaryForName("奈法利安", mercenaries);
			Mercenary 鞭笞者特里高雷 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			Mercenary 雷诺 = StrategyUtils.FindMercenaryForName("雷诺·杰克逊", mercenaries);
			Mercenary 穆克拉 = StrategyUtils.FindMercenaryForName("穆克拉", mercenaries);
			Mercenary 米尔豪斯 = StrategyUtils.FindMercenaryForName("米尔豪斯·法力风暴", mercenaries);
			Mercenary 凯恩 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			Mercenary 珑心 = StrategyUtils.FindMercenaryForName("珑心", mercenaries);
			Mercenary 泰兰德 = StrategyUtils.FindMercenaryForName("泰兰德·语风", mercenaries);
			Mercenary 龙人5 = StrategyUtils.FindMercenaryForName("龙人5", mercenaries);

			List<Target> focusTargets = new List<Target>();
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("鞭笞者特里高雷", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("吉安娜·普罗德摩尔", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("冰雪之王洛克霍拉", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("希奈丝特拉", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("珑心", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("米尔豪斯·法力风暴", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("希尔瓦娜斯·风行者", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("沃金", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("周卓", targets_opposite));
			focusTargets.Add(StrategyUtils.FindSpecNameTarget("恩佐斯", targets_opposite));
			focusTargets.Add(StrategyUtils.FindMinHealthTarget(targets_opposite));
			int common_targetid = StrategyUtils.GetTargetId(focusTargets);

			if (鞭笞者特里高雷 != null)
			{
				list.Add(new BattleTarget()
				{
					SkillId = StrategyUtils.FindSkillForName("反冲", 鞭笞者特里高雷)?.Id ?? -1,
					SkillName = "反冲",
				});
			}
			if (龙人5 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("攻击", 龙人5)?.Id ?? -1,
					SkillName = "攻击",
				});
			}
			if (奈法利安 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("龙人突袭", 奈法利安)?.Id ?? -1,
					SkillName = "龙人突袭",
				});
			}
			if (穆克拉 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("暴食香蕉", 穆克拉)?.Id ?? -1,
					SkillName = "暴食香蕉",
				});
			}
			if (凯恩 != null)
			{
				if (珑心 != null || 奈法利安 != null || 鞭笞者特里高雷 != null)
				{
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("大地践踏", 凯恩)?.Id ?? -1,
						SkillName = "大地践踏",
					});
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("坚韧光环", 凯恩)?.Id ?? -1,
						SkillName = "坚韧光环",
					});
				}
				else if (珑心 != null)
				{
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("大地践踏", 凯恩)?.Id ?? -1,
						SkillName = "大地践踏",
					});
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("先祖勾拳", 凯恩)?.Id ?? -1,
						SkillName = "先祖勾拳",
					});
				}
			}
			if (泰兰德 != null)
			{
// 				list.Add(new BattleTarget()
// 				{
// 					SkillId = StrategyUtils.FindSkillForName("艾露恩的赐福", 泰兰德)?.Id ?? -1,
// 					SkillName = "艾露恩的赐福",
// 				});
				list.Add(new BattleTarget()
				{
					SkillId = StrategyUtils.FindSkillForName("奥术齐射", 泰兰德)?.Id ?? -1,
					SkillName = "奥术齐射",
				});
			}
			if (米尔豪斯 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("奥术箭", 米尔豪斯)?.Id ?? -1,
					SkillName = "奥术箭",
				});
			}
			if (珑心 != null)
			{
				if (泰兰德 != null || 穆克拉 != null && 奈法利安 != null && 鞭笞者特里高雷 != null && 雷诺 != null && 米尔豪斯 != null)
				{
					list.Add(new BattleTarget()
					{
						SkillId = StrategyUtils.FindSkillForName("星火祝福", 珑心)?.Id ?? -1,
						SkillName = "星火祝福",
					});
				}
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("天神之息", 珑心)?.Id ?? -1,
					SkillName = "天神之息",
				});
			}
			if (雷诺 != null)
			{
				list.Add(new BattleTarget()
				{
					SkillId = StrategyUtils.FindSkillForName("宝藏是我的", 雷诺)?.Id ?? -1,
					SkillName = "宝藏是我的",
				});
				list.Add(new BattleTarget()
				{
					TargetId = common_targetid,
					SkillId = StrategyUtils.FindSkillForName("傲人肌肉", 雷诺)?.Id ?? -1,
					SkillName = "傲人肌肉",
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
