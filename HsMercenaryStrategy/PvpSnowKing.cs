using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpSnowKing : IStrategy
	{
		public (int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary mercenary = StrategyUtils.FindMercenaryForName("冰雪之王洛克霍拉", mercenaries);
			Mercenary mercenary2 = StrategyUtils.FindMercenaryForName("吉安娜·普罗德摩尔", mercenaries);
			Mercenary mercenary3 = StrategyUtils.FindMercenaryForName("巴琳达·斯通赫尔斯", mercenaries);
			Mercenary mercenary4 = StrategyUtils.FindMercenaryForName("瓦尔登·晨拥", mercenaries);
			Mercenary mercenary5 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			Mercenary mercenary6 = StrategyUtils.FindMercenaryForName("迪亚波罗", mercenaries);
			Mercenary mercenary7 = StrategyUtils.FindMercenaryForName("厨师曲奇", mercenaries);
			Mercenary mercenary8 = StrategyUtils.FindMercenaryForName("希奈丝特拉", mercenaries);
			Mercenary mercenary9 = StrategyUtils.FindMercenaryForName("阿莱克丝塔萨", mercenaries);
			Mercenary mercenary10 = StrategyUtils.FindMercenaryForName("玉珑", mercenaries);
			bool flag = mercenary != null;
			if (flag)
			{
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				Skill skill = StrategyUtils.FindSkillForName("冰雹", mercenary);
				battleTarget.SkillId = ((skill != null) ? skill.Id : -1);
				list2.Add(battleTarget);
			}
			bool flag2 = mercenary2 != null;
			if (flag2)
			{
				Target target = StrategyUtils.FindMaxHealthTarget(targets_opposite);
				List<BattleTarget> list3 = list;
				BattleTarget battleTarget2 = new BattleTarget();
				battleTarget2.TargetId = ((target != null) ? target.Id : -1);
				Skill skill2 = StrategyUtils.FindSkillForName("浮冰术", mercenary2);
				battleTarget2.SkillId = ((skill2 != null) ? skill2.Id : -1);
				list3.Add(battleTarget2);
			}
			bool flag3 = mercenary3 != null;
			if (flag3)
			{
				Target target2 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				Skill skill3 = StrategyUtils.FindSkillForName("冰霜灼烧", mercenary3);
				battleTarget3.SkillId = ((skill3 != null) ? skill3.Id : -1);
				battleTarget3.SubSkillIndex = 1;
				list4.Add(battleTarget3);
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				battleTarget4.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill4 = StrategyUtils.FindSkillForName("冰霜之刺", mercenary3);
				battleTarget4.SkillId = ((skill4 != null) ? skill4.Id : -1);
				battleTarget4.SubSkillIndex = 1;
				list5.Add(battleTarget4);
			}
			bool flag4 = mercenary4 != null;
			if (flag4)
			{
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("冰风暴", mercenary4);
				battleTarget5.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list6.Add(battleTarget5);
			}
			bool flag5 = mercenary5 != null;
			if (flag5)
			{
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				Skill skill6 = StrategyUtils.FindSkillForName("大地践踏", mercenary5);
				battleTarget6.SkillId = ((skill6 != null) ? skill6.Id : -1);
				list7.Add(battleTarget6);
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				Skill skill7 = StrategyUtils.FindSkillForName("坚韧光环", mercenary5);
				battleTarget7.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list8.Add(battleTarget7);
			}
			bool flag6 = mercenary6 != null;
			if (flag6)
			{
				List<BattleTarget> list9 = list;
				BattleTarget battleTarget8 = new BattleTarget();
				Skill skill8 = StrategyUtils.FindSkillForName("火焰践踏", mercenary6);
				battleTarget8.SkillId = ((skill8 != null) ? skill8.Id : -1);
				list9.Add(battleTarget8);
			}
			bool flag7 = mercenary8 != null;
			if (flag7)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets_friendly);
				List<BattleTarget> list10 = list;
				BattleTarget battleTarget9 = new BattleTarget();
				Skill skill9 = StrategyUtils.FindSkillForName("暮光灭绝", mercenary8);
				battleTarget9.SkillId = ((skill9 != null) ? skill9.Id : -1);
				list10.Add(battleTarget9);
				List<BattleTarget> list11 = list;
				BattleTarget battleTarget10 = new BattleTarget();
				Skill skill10 = StrategyUtils.FindSkillForName("法力壁垒", mercenary8);
				battleTarget10.SkillId = ((skill10 != null) ? skill10.Id : -1);
				battleTarget10.TargetId = ((target3 != null) ? target3.Id : -1);
				battleTarget10.TargetType = TARGETTYPE.FRIENDLY;
				list11.Add(battleTarget10);
			}
			bool flag8 = mercenary9 != null;
			if (flag8)
			{
				Target target4 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				battleTarget11.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill11 = StrategyUtils.FindSkillForName("红龙女王的计策", mercenary9);
				battleTarget11.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list12.Add(battleTarget11);
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				battleTarget12.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill12 = StrategyUtils.FindSkillForName("烈焰猛击", mercenary9);
				battleTarget12.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list13.Add(battleTarget12);
			}
			bool flag9 = mercenary7 != null;
			if (flag9)
			{
				Target target5 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list14 = list;
				BattleTarget battleTarget13 = new BattleTarget();
				battleTarget13.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill13 = StrategyUtils.FindSkillForName("小鱼快冲", mercenary7);
				battleTarget13.SkillId = ((skill13 != null) ? skill13.Id : -1);
				list14.Add(battleTarget13);
				List<BattleTarget> list15 = list;
				BattleTarget battleTarget14 = new BattleTarget();
				battleTarget14.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill14 = StrategyUtils.FindSkillForName("鱼类大餐", mercenary7);
				battleTarget14.SkillId = ((skill14 != null) ? skill14.Id : -1);
				list15.Add(battleTarget14);
			}
			bool flag10 = mercenary10 != null;
			if (flag10)
			{
				List<BattleTarget> list16 = list;
				BattleTarget battleTarget15 = new BattleTarget();
				Skill skill15 = StrategyUtils.FindSkillForName("玉火打击", mercenary10);
				battleTarget15.SkillId = ((skill15 != null) ? skill15.Id : -1);
				list16.Add(battleTarget15);
			}
			return list;
		}

		
		public string Name()
		{
			return PvpSnowKing.StrategyName;
		}

		
		public static string StrategyName = "王冰冰";
	}
}
