using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public class PvpValilla : IStrategy
	{

		public (int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries)
		{
			return (0, play_mercenaries.Count);
		}
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary mercenary = StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", mercenaries);
			Mercenary mercenary2 = StrategyUtils.FindMercenaryForName("冰雪之王洛克霍拉", mercenaries);
			Mercenary mercenary3 = StrategyUtils.FindMercenaryForName("吉安娜·普罗德摩尔", mercenaries);
			Mercenary mercenary4 = StrategyUtils.FindMercenaryForName("巴琳达·斯通赫尔斯", mercenaries);
			Mercenary mercenary5 = StrategyUtils.FindMercenaryForName("瓦尔登·晨拥", mercenaries);
			Mercenary mercenary6 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			Mercenary mercenary7 = StrategyUtils.FindMercenaryForName("希奈丝特拉", mercenaries);
			Mercenary mercenary8 = StrategyUtils.FindMercenaryForName("瓦莉拉·萨古纳尔", mercenaries);
			Mercenary mercenary9 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			Mercenary mercenary10 = StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", mercenaries);
			Mercenary mercenary11 = StrategyUtils.FindMercenaryForName("沃金", mercenaries);
			Mercenary mercenary12 = StrategyUtils.FindMercenaryForName("艾萨拉女王", mercenaries);
			Mercenary mercenary13 = StrategyUtils.FindMercenaryForName("萨尔", mercenaries);
			Mercenary mercenary14 = StrategyUtils.FindMercenaryForName("穆克拉", mercenaries);
			bool flag = mercenary13 != null;
			if (flag)
			{
				Target target = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				battleTarget.TargetId = ((target != null) ? target.Id : -1);
				Skill skill = StrategyUtils.FindSkillForName("为了部落", mercenary13);
				battleTarget.SkillId = ((skill != null) ? skill.Id : -1);
				list2.Add(battleTarget);
			}
			bool flag2 = mercenary14 != null;
			if (flag2)
			{
				Target target2 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list3 = list;
				BattleTarget battleTarget2 = new BattleTarget();
				battleTarget2.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill2 = StrategyUtils.FindSkillForName("暴食香蕉", mercenary14);
				battleTarget2.SkillId = ((skill2 != null) ? skill2.Id : -1);
				list3.Add(battleTarget2);
			}
			bool flag3 = mercenary10 != null;
			if (flag3)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				Skill skill3 = StrategyUtils.FindSkillForName("重拾灵魂", mercenary10);
				battleTarget3.SkillId = ((skill3 != null) ? skill3.Id : -1);
				list4.Add(battleTarget3);
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				battleTarget4.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill4 = StrategyUtils.FindSkillForName("女妖之箭", mercenary10);
				battleTarget4.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list5.Add(battleTarget4);
			}
			bool flag4 = mercenary9 != null;
			if (flag4)
			{
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("反冲", mercenary9);
				battleTarget5.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list6.Add(battleTarget5);
			}
			bool flag5 = mercenary2 != null;
			if (flag5)
			{
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				Skill skill6 = StrategyUtils.FindSkillForName("冰雹", mercenary2);
				battleTarget6.SkillId = ((skill6 != null) ? skill6.Id : -1);
				list7.Add(battleTarget6);
			}
			bool flag6 = mercenary != null;
			if (flag6)
			{
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				Skill skill7 = StrategyUtils.FindSkillForName("构筑魔像", mercenary);
				battleTarget7.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list8.Add(battleTarget7);
			}
			bool flag7 = mercenary8 != null;
			if (flag7)
			{
				List<BattleTarget> list9 = list;
				BattleTarget battleTarget8 = new BattleTarget();
				Skill skill8 = StrategyUtils.FindSkillForName("影袭", mercenary8);
				battleTarget8.SkillId = ((skill8 != null) ? skill8.Id : -1);
				list9.Add(battleTarget8);
			}
			bool flag8 = mercenary3 != null;
			if (flag8)
			{
				Target target4 = StrategyUtils.FindMaxHealthTarget(targets_opposite);
				List<BattleTarget> list10 = list;
				BattleTarget battleTarget9 = new BattleTarget();
				battleTarget9.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill9 = StrategyUtils.FindSkillForName("浮冰术", mercenary3);
				battleTarget9.SkillId = ((skill9 != null) ? skill9.Id : -1);
				list10.Add(battleTarget9);
			}
			bool flag9 = mercenary4 != null;
			if (flag9)
			{
				Target target5 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list11 = list;
				BattleTarget battleTarget10 = new BattleTarget();
				battleTarget10.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill10 = StrategyUtils.FindSkillForName("烈焰之刺", mercenary4);
				battleTarget10.SkillId = ((skill10 != null) ? skill10.Id : -1);
				list11.Add(battleTarget10);
			}
			bool flag10 = mercenary5 != null;
			if (flag10)
			{
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				Skill skill11 = StrategyUtils.FindSkillForName("冰风暴", mercenary5);
				battleTarget11.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list12.Add(battleTarget11);
			}
			bool flag11 = mercenary6 != null;
			if (flag11)
			{
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				Skill skill12 = StrategyUtils.FindSkillForName("大地践踏", mercenary6);
				battleTarget12.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list13.Add(battleTarget12);
				List<BattleTarget> list14 = list;
				BattleTarget battleTarget13 = new BattleTarget();
				Skill skill13 = StrategyUtils.FindSkillForName("坚韧光环", mercenary6);
				battleTarget13.SkillId = ((skill13 != null) ? skill13.Id : -1);
				list14.Add(battleTarget13);
			}
			bool flag12 = mercenary11 != null;
			if (flag12)
			{
				Target target6 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list15 = list;
				BattleTarget battleTarget14 = new BattleTarget();
				Skill skill14 = StrategyUtils.FindSkillForName("暗影涌动", mercenary11);
				battleTarget14.SkillId = ((skill14 != null) ? skill14.Id : -1);
				list15.Add(battleTarget14);
				List<BattleTarget> list16 = list;
				BattleTarget battleTarget15 = new BattleTarget();
				Skill skill15 = StrategyUtils.FindSkillForName("虚弱诅咒", mercenary11);
				battleTarget15.SkillId = ((skill15 != null) ? skill15.Id : -1);
				list16.Add(battleTarget15);
				List<BattleTarget> list17 = list;
				BattleTarget battleTarget16 = new BattleTarget();
				battleTarget16.TargetId = ((target6 != null) ? target6.Id : -1);
				Skill skill16 = StrategyUtils.FindSkillForName("暗影震击", mercenary11);
				battleTarget16.SkillId = ((skill16 != null) ? skill16.Id : -1);
				list17.Add(battleTarget16);
			}
			bool flag13 = mercenary7 != null;
			if (flag13)
			{
				Target target7 = StrategyUtils.FindMinHealthTarget(targets_friendly);
				List<BattleTarget> list18 = list;
				BattleTarget battleTarget17 = new BattleTarget();
				Skill skill17 = StrategyUtils.FindSkillForName("暮光灭绝", mercenary7);
				battleTarget17.SkillId = ((skill17 != null) ? skill17.Id : -1);
				list18.Add(battleTarget17);
				List<BattleTarget> list19 = list;
				BattleTarget battleTarget18 = new BattleTarget();
				Skill skill18 = StrategyUtils.FindSkillForName("法力壁垒", mercenary7);
				battleTarget18.SkillId = ((skill18 != null) ? skill18.Id : -1);
				battleTarget18.TargetId = ((target7 != null) ? target7.Id : -1);
				battleTarget18.TargetType = TARGETTYPE.FRIENDLY;
				list19.Add(battleTarget18);
			}
			bool flag14 = mercenary12 != null;
			if (flag14)
			{
				Target target8 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list20 = list;
				BattleTarget battleTarget19 = new BattleTarget();
				Skill skill19 = StrategyUtils.FindSkillForName("傲人训诫", mercenary12);
				battleTarget19.SkillId = ((skill19 != null) ? skill19.Id : -1);
				list20.Add(battleTarget19);
				List<BattleTarget> list21 = list;
				BattleTarget battleTarget20 = new BattleTarget();
				battleTarget20.TargetId = ((target8 != null) ? target8.Id : -1);
				Skill skill20 = StrategyUtils.FindSkillForName("变换之潮", mercenary12);
				battleTarget20.SkillId = ((skill20 != null) ? skill20.Id : -1);
				list21.Add(battleTarget20);
			}
			return list;
		}

		
		public string Name()
		{
			return PvpValilla.StrategyName;
		}

		
		public static string StrategyName = "巴瓦晨";
	}
}
