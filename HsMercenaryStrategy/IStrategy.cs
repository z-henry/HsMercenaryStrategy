using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public interface IStrategy
	{

		List<BattleTarget> GetBattleTargets(List<Mercenary> mercenaries, List<Target> targets_opposite, List<Target> targets_friendly);

		(int hand_index, int play_index) GetEnterOrder(List<Mercenary> hand_mercenaries, List<Mercenary> play_mercenaries);

		string Name();
	}
}
