using System.Linq;

namespace UFC3Editor;

internal sealed class BoutFact
{
	internal string key;

	internal string name;

	internal string how;

	internal string time;

	internal int outcome;

	internal int round;

	internal int wins;

	internal int losses;

	internal int draws;

	internal int streak;

	internal int finishes;

	internal string Record => wins + "–" + losses + ((draws > 0) ? ("–" + draws) : "");

	internal string When => "R" + round + ((time == "—") ? "" : (" at " + time));

	internal string Fact => name + " • " + ((outcome == 1) ? "win" : ((outcome == 2) ? "loss" : "draw")) + " • " + how + " • " + When + " • record " + Record;

	internal string Last => name.Split(new char[1] { ' ' }).Last();
}
