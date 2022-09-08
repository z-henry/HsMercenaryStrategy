using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class FireStrategy : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(int turn, List<Target> targets, List<Target> targets_friendly, List<Target> targets_opposite_graveyrad)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Target mercenary;
			if ((mercenary = StrategyUtils.FindMercenaryForName("安东尼", targets_friendly)) == null)
			{
				mercenary = (StrategyUtils.FindMercenaryForName("赤精", targets_friendly) ?? StrategyUtils.FindMercenaryForName("巴琳达", targets_friendly));
			}
			Target mercenary2 = mercenary;
			Target target = StrategyUtils.FindMaxHealthTarget(targets);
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
			Target mercenary3 = StrategyUtils.FindMercenaryForName("迦顿", targets_friendly);
			bool flag2 = mercenary3 != null;
			if (flag2)
			{
				List<BattleTarget> list3 = list;
				BattleTarget battleTarget2 = new BattleTarget();
				Skill skill4 = StrategyUtils.FindSkillForName("地狱火", mercenary3);
				battleTarget2.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list3.Add(battleTarget2);
			}
			Target mercenary4 = StrategyUtils.FindMercenaryForName("拉格纳罗斯", targets_friendly);
			bool flag3 = mercenary4 != null;
			if (flag3)
			{
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("死吧，虫子", mercenary4);
				battleTarget3.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list4.Add(battleTarget3);
			}
			Target mercenary5 = StrategyUtils.FindMercenaryForName("水元素", targets_friendly);
			bool flag4 = mercenary5 != null;
			if (flag4)
			{
				Skill skill6 = StrategyUtils.FindSkillForName("攻击", mercenary5);
				Target target2 = StrategyUtils.FindSlowestTarget(targets);
				list.Add(new BattleTarget
				{
					TargetId = ((target2 != null) ? target2.Id : -1),
					SkillId = ((skill6 != null) ? skill6.Id : -1)
				});
			}
			Target mercenary6 = StrategyUtils.FindMercenaryForName("瓦尔登·晨拥", targets_friendly);
			bool flag5 = mercenary6 != null;
			if (flag5)
			{
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				Skill skill7 = StrategyUtils.FindSkillForName("冰风暴", mercenary6);
				battleTarget4.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list5.Add(battleTarget4);
			}
			Target mercenary7 = StrategyUtils.FindMercenaryForName("冰雪之王洛克霍拉", targets_friendly);
			bool flag6 = mercenary7 != null;
			if (flag6)
			{
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				Skill skill8 = StrategyUtils.FindSkillForName("冰雹", mercenary7);
				battleTarget5.SkillId = ((skill8 != null) ? skill8.Id : -1);
				list6.Add(battleTarget5);
			}
			Target mercenary8 = StrategyUtils.FindMercenaryForName("吉安娜·普罗德摩尔", targets_friendly);
			bool flag7 = mercenary8 != null;
			if (flag7)
			{
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				battleTarget6.TargetId = ((target != null) ? target.Id : -1);
				Skill skill9 = StrategyUtils.FindSkillForName("浮冰术", mercenary8);
				battleTarget6.SkillId = ((skill9 != null) ? skill9.Id : -1);
				list7.Add(battleTarget6);
			}
			Target mercenary9 = StrategyUtils.FindMercenaryForName("珑心", targets_friendly);
			bool flag8 = mercenary9 != null;
			if (flag8)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				battleTarget7.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill10 = StrategyUtils.FindSkillForName("星火祝福", mercenary9);
				battleTarget7.SkillId = ((skill10 != null) ? skill10.Id : -1);
				list8.Add(battleTarget7);
			}
			Target mercenary10 = StrategyUtils.FindMercenaryForName("泰兰德·语风", targets_friendly);
			bool flag9 = mercenary10 != null;
			if (flag9)
			{
				List<BattleTarget> list9 = list;
				BattleTarget battleTarget8 = new BattleTarget();
				Skill skill11 = StrategyUtils.FindSkillForName("奥术齐射", mercenary10);
				battleTarget8.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list9.Add(battleTarget8);
			}
			Target mercenary11 = StrategyUtils.FindMercenaryForName("重拳先生", targets_friendly);
			bool flag10 = mercenary11 != null;
			if (flag10)
			{
				Target target4 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list10 = list;
				BattleTarget battleTarget9 = new BattleTarget();
				battleTarget9.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill12 = StrategyUtils.FindSkillForName("落水追击", mercenary11);
				battleTarget9.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list10.Add(battleTarget9);
			}
			Target mercenary12 = StrategyUtils.FindMercenaryForName("海盗帕奇斯", targets_friendly);
			bool flag11 = mercenary12 != null;
			if (flag11)
			{
				Target target5 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list11 = list;
				BattleTarget battleTarget10 = new BattleTarget();
				battleTarget10.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill13 = StrategyUtils.FindSkillForName("眼魔船长", mercenary12);
				battleTarget10.SkillId = ((skill13 != null) ? skill13.Id : -1);
				list11.Add(battleTarget10);
			}
			Target mercenary13 = StrategyUtils.FindMercenaryForName("玛法里奥·怒风", targets_friendly);
			bool flag12 = mercenary13 != null;
			if (flag12)
			{
				Target target6 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				battleTarget11.TargetId = ((target6 != null) ? target6.Id : -1);
				Skill skill14 = StrategyUtils.FindSkillForName("塞纳里奥波动", mercenary13);
				battleTarget11.SkillId = ((skill14 != null) ? skill14.Id : -1);
				list12.Add(battleTarget11);
			}
			Target mercenary14 = StrategyUtils.FindMercenaryForName("古夫·符文图腾", targets_friendly);
			bool flag13 = mercenary14 != null;
			if (flag13)
			{
				Target target7 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				battleTarget12.TargetId = ((target7 != null) ? target7.Id : -1);
				Skill skill15 = StrategyUtils.FindSkillForName("活体荆棘", mercenary14);
				battleTarget12.SkillId = ((skill15 != null) ? skill15.Id : -1);
				list13.Add(battleTarget12);
			}
			Target mercenary15 = StrategyUtils.FindMercenaryForName("布鲁坎", targets_friendly);
			bool flag14 = mercenary15 != null;
			if (flag14)
			{
				List<BattleTarget> list14 = list;
				BattleTarget battleTarget13 = new BattleTarget();
				battleTarget13.TargetId = ((target != null) ? target.Id : -1);
				Skill skill16 = StrategyUtils.FindSkillForName("闪电链", mercenary15);
				battleTarget13.SkillId = ((skill16 != null) ? skill16.Id : -1);
				list14.Add(battleTarget13);
			}
			Target mercenary16 = StrategyUtils.FindMercenaryForName("奈法利安", targets_friendly);
			bool flag15 = mercenary16 != null;
			if (flag15)
			{
				Target target8 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list15 = list;
				BattleTarget battleTarget14 = new BattleTarget();
				battleTarget14.TargetId = ((target8 != null) ? target8.Id : -1);
				Skill skill17 = StrategyUtils.FindSkillForName("暗影烈焰", mercenary16);
				battleTarget14.SkillId = ((skill17 != null) ? skill17.Id : -1);
				list15.Add(battleTarget14);
			}
			Target mercenary17 = StrategyUtils.FindMercenaryForName("希奈丝特拉", targets_friendly);
			bool flag16 = mercenary17 != null;
			if (flag16)
			{
				Target target9 = StrategyUtils.FindMinHealthTarget(targets);
				List<BattleTarget> list16 = list;
				BattleTarget battleTarget15 = new BattleTarget();
				Skill skill18 = StrategyUtils.FindSkillForName("暮光灭绝", mercenary17);
				battleTarget15.SkillId = ((skill18 != null) ? skill18.Id : -1);
				list16.Add(battleTarget15);
				List<BattleTarget> list17 = list;
				BattleTarget battleTarget16 = new BattleTarget();
				battleTarget16.TargetId = ((target9 != null) ? target9.Id : -1);
				Skill skill19 = StrategyUtils.FindSkillForName("法力壁垒", mercenary17);
				battleTarget16.SkillId = ((skill19 != null) ? skill19.Id : -1);
				list17.Add(battleTarget16);
			}

			return list;
		}


		public string Name()
		{
			return FireStrategy.StrategyName;
		}

		
		public static string StrategyName = "PVE策略";
	}
}
