using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	// Token: 0x02000002 RID: 2
	internal class SnowKing : IStrategy
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly)
		{
			List<BattleTarget> list = new List<BattleTarget>();
			Mercenary mercenary = StrategyUtils.FindMercenaryForName("冰雪之王洛克霍拉", mercenaries);
			bool flag = mercenary != null;
			if (flag)
			{
				List<BattleTarget> list2 = list;
				BattleTarget battleTarget = new BattleTarget();
				Skill skill = StrategyUtils.FindSkillForName("冰雹", mercenary);
				battleTarget.SkillId = ((skill != null) ? skill.Id : -1);
				list2.Add(battleTarget);
			}
			Mercenary mercenary2 = StrategyUtils.FindMercenaryForName("吉安娜·普罗德摩尔", mercenaries);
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
			Mercenary mercenary3 = StrategyUtils.FindMercenaryForName("巴琳达·斯通赫尔斯", mercenaries);
			bool flag3 = mercenary3 != null;
			if (flag3)
			{
				Target target2 = StrategyUtils.FindMaxHealthTarget(targets_opposite);
				List<BattleTarget> list4 = list;
				BattleTarget battleTarget3 = new BattleTarget();
				battleTarget3.TargetId = ((target2 != null) ? target2.Id : -1);
				Skill skill3 = StrategyUtils.FindSkillForName("烈焰之刺", mercenary3);
				battleTarget3.SkillId = ((skill3 != null) ? skill3.Id : -1);
				list4.Add(battleTarget3);
			}
			Mercenary mercenary4 = StrategyUtils.FindMercenaryForName("瓦尔登·晨拥", mercenaries);
			bool flag4 = mercenary4 != null;
			if (flag4)
			{
				List<BattleTarget> list5 = list;
				BattleTarget battleTarget4 = new BattleTarget();
				Skill skill4 = StrategyUtils.FindSkillForName("冰风暴", mercenary4);
				battleTarget4.SkillId = ((skill4 != null) ? skill4.Id : -1);
				list5.Add(battleTarget4);
			}
			Mercenary mercenary5 = StrategyUtils.FindMercenaryForName("凯恩·血蹄", mercenaries);
			bool flag5 = mercenary5 != null;
			if (flag5)
			{
				List<BattleTarget> list6 = list;
				BattleTarget battleTarget5 = new BattleTarget();
				Skill skill5 = StrategyUtils.FindSkillForName("大地践踏", mercenary5);
				battleTarget5.SkillId = ((skill5 != null) ? skill5.Id : -1);
				list6.Add(battleTarget5);
			}
			Mercenary mercenary6 = StrategyUtils.FindMercenaryForName("迪亚波罗", mercenaries);
			bool flag6 = mercenary6 != null;
			if (flag6)
			{
				List<BattleTarget> list7 = list;
				BattleTarget battleTarget6 = new BattleTarget();
				Skill skill6 = StrategyUtils.FindSkillForName("火焰践踏", mercenary6);
				battleTarget6.SkillId = ((skill6 != null) ? skill6.Id : -1);
				list7.Add(battleTarget6);
			}
			Mercenary mercenary7 = StrategyUtils.FindMercenaryForName("希奈丝特拉", mercenaries);
			bool flag7 = mercenary7 != null;
			if (flag7)
			{
				List<BattleTarget> list8 = list;
				BattleTarget battleTarget7 = new BattleTarget();
				Skill skill7 = StrategyUtils.FindSkillForName("暮光灭绝", mercenary7);
				battleTarget7.SkillId = ((skill7 != null) ? skill7.Id : -1);
				list8.Add(battleTarget7);
			}
			Mercenary mercenary8 = StrategyUtils.FindMercenaryForName("魔像师卡扎库斯", mercenaries);
			bool flag8 = mercenary8 != null;
			if (flag8)
			{
				List<BattleTarget> list9 = list;
				BattleTarget battleTarget8 = new BattleTarget();
				Skill skill8 = StrategyUtils.FindSkillForName("构筑魔像", mercenary8);
				battleTarget8.SkillId = ((skill8 != null) ? skill8.Id : -1);
				list9.Add(battleTarget8);
			}
			Mercenary mercenary9 = StrategyUtils.FindMercenaryForName("亚煞极", mercenaries);
			bool flag9 = mercenary9 != null;
			if (flag9)
			{
				Target target3 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list10 = list;
				BattleTarget battleTarget9 = new BattleTarget();
				battleTarget9.TargetId = ((target3 != null) ? target3.Id : -1);
				Skill skill9 = StrategyUtils.FindSkillForName("亵渎攻击", mercenary9);
				battleTarget9.SkillId = ((skill9 != null) ? skill9.Id : -1);
				list10.Add(battleTarget9);
			}
			Mercenary mercenary10 = StrategyUtils.FindMercenaryForName("沃金", mercenaries);
			bool flag10 = mercenary10 != null;
			if (flag10)
			{
				Target target4 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list11 = list;
				BattleTarget battleTarget10 = new BattleTarget();
				battleTarget10.TargetId = ((target4 != null) ? target4.Id : -1);
				Skill skill10 = StrategyUtils.FindSkillForName("虚弱诅咒", mercenary10);
				battleTarget10.SkillId = ((skill10 != null) ? skill10.Id : -1);
				list11.Add(battleTarget10);
			}
			Mercenary mercenary11 = StrategyUtils.FindMercenaryForName("希尔瓦娜斯·风行者", mercenaries);
			bool flag11 = mercenary11 != null;
			if (flag11)
			{
				Target target5 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list12 = list;
				BattleTarget battleTarget11 = new BattleTarget();
				battleTarget11.TargetId = ((target5 != null) ? target5.Id : -1);
				Skill skill11 = StrategyUtils.FindSkillForName("重拾灵魂", mercenary11);
				battleTarget11.SkillId = ((skill11 != null) ? skill11.Id : -1);
				list12.Add(battleTarget11);
			}
			Mercenary mercenary12 = StrategyUtils.FindMercenaryForName("艾萨拉女王", mercenaries);
			bool flag12 = mercenary12 != null;
			if (flag12)
			{
				Target target6 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list13 = list;
				BattleTarget battleTarget12 = new BattleTarget();
				battleTarget12.TargetId = ((target6 != null) ? target6.Id : -1);
				Skill skill12 = StrategyUtils.FindSkillForName("傲人训诫", mercenary12);
				battleTarget12.SkillId = ((skill12 != null) ? skill12.Id : -1);
				list13.Add(battleTarget12);
			}
			Mercenary mercenary13 = StrategyUtils.FindMercenaryForName("斯卡布斯·刀油", mercenaries);
			bool flag13 = mercenary13 != null;
			if (flag13)
			{
				Target target7 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list14 = list;
				BattleTarget battleTarget13 = new BattleTarget();
				battleTarget13.TargetId = ((target7 != null) ? target7.Id : -1);
				Skill skill13 = StrategyUtils.FindSkillForName("暗影之刃", mercenary13);
				battleTarget13.SkillId = ((skill13 != null) ? skill13.Id : -1);
				list14.Add(battleTarget13);
			}
			Mercenary mercenary14 = StrategyUtils.FindMercenaryForName("巫妖王", mercenaries);
			bool flag14 = mercenary14 != null;
			if (flag14)
			{
				Target target8 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list15 = list;
				BattleTarget battleTarget14 = new BattleTarget();
				battleTarget14.TargetId = ((target8 != null) ? target8.Id : -1);
				Skill skill14 = StrategyUtils.FindSkillForName("凋零缠绕", mercenary14);
				battleTarget14.SkillId = ((skill14 != null) ? skill14.Id : -1);
				list15.Add(battleTarget14);
			}
			Mercenary mercenary15 = StrategyUtils.FindMercenaryForName("鞭笞者特里高雷", mercenaries);
			bool flag15 = mercenary15 != null;
			if (flag15)
			{
				Target target9 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list16 = list;
				BattleTarget battleTarget15 = new BattleTarget();
				battleTarget15.TargetId = ((target9 != null) ? target9.Id : -1);
				Skill skill15 = StrategyUtils.FindSkillForName("反冲", mercenary15);
				battleTarget15.SkillId = ((skill15 != null) ? skill15.Id : -1);
				list16.Add(battleTarget15);
			}
			Mercenary mercenary16 = StrategyUtils.FindMercenaryForName("奈法利安", mercenaries);
			bool flag16 = mercenary16 != null;
			if (flag16)
			{
				Target target10 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list17 = list;
				BattleTarget battleTarget16 = new BattleTarget();
				battleTarget16.TargetId = ((target10 != null) ? target10.Id : -1);
				Skill skill16 = StrategyUtils.FindSkillForName("龙人突袭", mercenary16);
				battleTarget16.SkillId = ((skill16 != null) ? skill16.Id : -1);
				list17.Add(battleTarget16);
			}
			Mercenary mercenary17 = StrategyUtils.FindMercenaryForName("穆克拉", mercenaries);
			bool flag17 = mercenary17 != null;
			if (flag17)
			{
				Target target11 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list18 = list;
				BattleTarget battleTarget17 = new BattleTarget();
				battleTarget17.TargetId = ((target11 != null) ? target11.Id : -1);
				Skill skill17 = StrategyUtils.FindSkillForName("暴食香蕉", mercenary17);
				battleTarget17.SkillId = ((skill17 != null) ? skill17.Id : -1);
				list18.Add(battleTarget17);
			}
			Mercenary mercenary18 = StrategyUtils.FindMercenaryForName("珑心", mercenaries);
			bool flag18 = mercenary18 != null;
			if (flag18)
			{
				Target target12 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list19 = list;
				BattleTarget battleTarget18 = new BattleTarget();
				battleTarget18.TargetId = ((target12 != null) ? target12.Id : -1);
				Skill skill18 = StrategyUtils.FindSkillForName("星火祝福", mercenary18);
				battleTarget18.SkillId = ((skill18 != null) ? skill18.Id : -1);
				list19.Add(battleTarget18);
			}
			Mercenary mercenary19 = StrategyUtils.FindMercenaryForName("泰兰德·语风", mercenaries);
			bool flag19 = mercenary19 != null;
			if (flag19)
			{
				List<BattleTarget> list20 = list;
				BattleTarget battleTarget19 = new BattleTarget();
				Skill skill19 = StrategyUtils.FindSkillForName("奥术齐射", mercenary19);
				battleTarget19.SkillId = ((skill19 != null) ? skill19.Id : -1);
				list20.Add(battleTarget19);
			}
			Mercenary mercenary20 = StrategyUtils.FindMercenaryForName("厨师曲奇", mercenaries);
			bool flag20 = mercenary20 != null;
			if (flag20)
			{
				Target target13 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list21 = list;
				BattleTarget battleTarget20 = new BattleTarget();
				battleTarget20.TargetId = ((target13 != null) ? target13.Id : -1);
				Skill skill20 = StrategyUtils.FindSkillForName("小鱼快冲", mercenary20);
				battleTarget20.SkillId = ((skill20 != null) ? skill20.Id : -1);
				list21.Add(battleTarget20);
			}
			Mercenary mercenary21 = StrategyUtils.FindMercenaryForName("阿莱克丝塔萨", mercenaries);
			bool flag21 = mercenary21 != null;
			if (flag21)
			{
				Target target14 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list22 = list;
				BattleTarget battleTarget21 = new BattleTarget();
				battleTarget21.TargetId = ((target14 != null) ? target14.Id : -1);
				Skill skill21 = StrategyUtils.FindSkillForName("红龙女王的计策", mercenary21);
				battleTarget21.SkillId = ((skill21 != null) ? skill21.Id : -1);
				list22.Add(battleTarget21);
			}
			Mercenary mercenary22 = StrategyUtils.FindMercenaryForName("砮皂", mercenaries);
			bool flag22 = mercenary22 != null;
			if (flag22)
			{
				Target target15 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list23 = list;
				BattleTarget battleTarget22 = new BattleTarget();
				battleTarget22.TargetId = ((target15 != null) ? target15.Id : -1);
				Skill skill22 = StrategyUtils.FindSkillForName("神牛赐福", mercenary22);
				battleTarget22.SkillId = ((skill22 != null) ? skill22.Id : -1);
				list23.Add(battleTarget22);
			}
			Mercenary mercenary23 = StrategyUtils.FindMercenaryForName("瓦莉拉·萨古纳尔", mercenaries);
			bool flag23 = mercenary23 != null;
			if (flag23)
			{
				Target target16 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list24 = list;
				BattleTarget battleTarget23 = new BattleTarget();
				battleTarget23.TargetId = ((target16 != null) ? target16.Id : -1);
				Skill skill23 = StrategyUtils.FindSkillForName("影袭", mercenary23);
				battleTarget23.SkillId = ((skill23 != null) ? skill23.Id : -1);
				list24.Add(battleTarget23);
			}
			Mercenary mercenary24 = StrategyUtils.FindMercenaryForName("变装大师", mercenaries);
			bool flag24 = mercenary24 != null;
			if (flag24)
			{
				Target target17 = StrategyUtils.FindMinHealthTarget(targets_opposite);
				List<BattleTarget> list25 = list;
				BattleTarget battleTarget24 = new BattleTarget();
				battleTarget24.TargetId = ((target17 != null) ? target17.Id : -1);
				Skill skill24 = StrategyUtils.FindSkillForName("流变打击", mercenary24);
				battleTarget24.SkillId = ((skill24 != null) ? skill24.Id : -1);
				list25.Add(battleTarget24);
			}
			return list;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000028A0 File Offset: 0x00000AA0
		public string Name()
		{
			return SnowKing.StrategyName;
		}

		// Token: 0x04000001 RID: 1
		public static string StrategyName = "冰暗影奥术野兽";
	}
}
