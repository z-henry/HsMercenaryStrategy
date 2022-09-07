using System;
using System.Collections.Generic;

namespace HsMercenaryStrategy
{
	
	public interface IStrategy
	{

		List<BattleTarget> GetBattleTargets(List<Target> targets_opposite, List<Target> targets_friendly);

		(int hand_index, int play_index) GetEnterOrder(List<Target> hand_mercenaries, List<Target> play_mercenaries);

		string Name();
	}
}
