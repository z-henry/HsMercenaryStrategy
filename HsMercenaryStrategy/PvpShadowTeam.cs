using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpShadowTeam : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary 亚煞极 = StrategyUtils.FindMercenaryForName("亚煞极", mercenaries);
			Mercenary 魔像师卡扎库斯 = StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", mercenaries);
			Mercenary 沃金 = StrategyUtils.FindMercenaryForName("沃金", mercenaries);
			Mercenary 希尔瓦娜斯 = StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", mercenaries);
			Mercenary 艾萨拉女王 = StrategyUtils.FindMercenaryForName("艾萨拉女王", mercenaries);
			Mercenary 巫妖王 = StrategyUtils.FindMercenaryForName("巫妖王", mercenaries);
			Mercenary 希奈丝特拉 = StrategyUtils.FindMercenaryForName("希奈丝特拉", mercenaries);
			Target minHPTarget = StrategyUtils.FindMinHealthTarget(targets_opposite);

			if (亚煞极 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("亵渎攻击", 亚煞极)?.Id ?? -1
				});
			}
			if (魔像师卡扎库斯 != null)
			{
				if (希尔瓦娜斯 != null)
				{
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("构筑魔像", 魔像师卡扎库斯)?.Id ?? -1
					});
				}
				else if (沃金 != null)
				{
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("构筑魔像", 魔像师卡扎库斯)?.Id ?? -1,
						SubSkillIndex = 0,
					});
				}
				else if (亚煞极 != null)
				{
					list.Add(new BattleTarget()
					{
						TargetId = minHPTarget?.Id ?? -1,
						SkillId = StrategyUtils.FindSkillForName("构筑魔像", 魔像师卡扎库斯)?.Id ?? -1,
						SubSkillIndex = 1,
					});
				}
			}
			if (沃金 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("暗影涌动", 沃金)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("虚弱诅咒", 沃金)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("暗影震击", 沃金)?.Id ?? -1
				});
			}
			if (希尔瓦娜斯 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("重拾灵魂", 希尔瓦娜斯)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("女妖之箭", 希尔瓦娜斯)?.Id ?? -1
				});
			}
			if (艾萨拉女王 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("傲人训诫", 艾萨拉女王)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("变换之潮", 艾萨拉女王)?.Id ?? -1
				});
			}
			if (巫妖王 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("凋零缠绕", 巫妖王)?.Id ?? -1
				});
			}
			if (希奈丝特拉 != null)
			{
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("暮光灭绝", 希奈丝特拉)?.Id ?? -1
				});
				list.Add(new BattleTarget()
				{
					TargetId = minHPTarget?.Id ?? -1,
					SkillId = StrategyUtils.FindSkillForName("法力壁垒", 希奈丝特拉)?.Id ?? -1
				});
			}
			return list;
		}


		public string Name()
		{
			return PvpShadowTeam.StrategyName;
		}

		
		public static string StrategyName = "暗影队";
	}
}
