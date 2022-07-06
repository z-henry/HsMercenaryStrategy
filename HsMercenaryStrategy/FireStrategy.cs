using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	// Token: 0x02000003 RID: 3
	public class FireStrategy : IStrategy
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000028CC File Offset: 0x00000ACC
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary mercenary;
			if ((mercenary = StrategyUtils.FindMercenaryForName("安东尼", mercenaries)) == null)
			{
				mercenary = (StrategyUtils.FindMercenaryForName("赤精", mercenaries) ?? StrategyUtils.FindMercenaryForName("巴琳达", mercenaries));
			}
			Mercenary mercenary2 = mercenary;
			Target target = StrategyUtils.FindMaxHealthTarget(targets_opposite);
			bool flag = mercenary2 != null;
			if (flag)
			{
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				battleTarget.TargetId = ((target != null) ? target.Id : -1);
				Skill skill = StrategyUtils.FindSkillForName("火球", mercenary2);
				int skillId;
				if (skill == null)
				{
					Skill skill2 = StrategyUtils.FindSkillForName("烈焰之歌", mercenary2);
					if (skill2 == null)
					{
						Skill skill3 = StrategyUtils.FindSkillForName("烈焰之刺", mercenary2);
						skillId = ((skill3 != null) ? skill3.Id : -1);
					}
					else
					{
						skillId = skill2.Id;
					}
				}
				else
				{
					skillId = skill.Id;
				}
				battleTarget.SkillId = skillId;
				list2.Add(battleTarget);
			}
			Mercenary mercenary3 = StrategyUtils.FindMercenaryForName("迦顿", mercenaries);
			bool flag2 = mercenary3 != null;
			if (flag2)
			{
				List<BattleTarget> list3 = list;
				BattleTarget battleTarget2 = new BattleTarget();
				Skill skill4 = StrategyUtils.FindSkillForName("地狱火", mercenary3);
				battleTarget2.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list3.Add(battleTarget2);
			}
			Mercenary mercenary4 = StrategyUtils.FindMercenaryForName("拉格纳罗斯", mercenaries);
			bool flag3 = mercenary4 != null;
			if (flag3)
			{
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("死吧，虫子", mercenary4);
				battleTarget3.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list4.Add(battleTarget3);
			}
			Mercenary mercenary5 = StrategyUtils.FindMercenaryForName("水元素", mercenaries);
			bool flag4 = mercenary5 != null;
			if (flag4)
			{
				Skill skill6 = StrategyUtils.FindSkillForName("攻击", mercenary5);
				Target target2 = StrategyUtils.FindSlowestTarget(targets_opposite);
				list.Add(new BattleTarget
				{
					TargetId = ((target2 != null) ? target2.Id : -1),
					SkillId = ((skill6 != null) ? skill6.Id : -1)
				});
			}
			return list;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002A74 File Offset: 0x00000C74
		public string Name()
		{
			return FireStrategy.StrategyName;
		}

		// Token: 0x04000002 RID: 2
		public static string StrategyName = "PVE火焰队策略";
	}
}
