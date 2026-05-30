using KobiLanSimulation.Models;

namespace KobiLanSimulation.Engine
{
    public class AclEngine
    {
        public List<AclRule> Rules { get; set; } = new();

        public void AddRule(int listNum, AclAction action, Protocol proto, string srcNet, string dstNet, int? dstPort = null)
        {
            Rules.Add(new AclRule
            {
                ListNumber = listNum,
                Action = action,
                Protocol = proto,
                SourceNetwork = srcNet,
                DestinationNetwork = dstNet,
                DestinationPort = dstPort
            });
        }

        public (bool IsPermitted, AclRule? MatchedRule) Evaluate(Packet packet, int listNumber)
        {
            var aclRules = Rules.Where(r => r.ListNumber == listNumber).ToList();
            if (!aclRules.Any()) return (true, null);

            foreach (var rule in aclRules)
            {
                if (rule.Matches(packet))
                {
                    return (rule.Action == AclAction.Permit, rule);
                }
            }

            return (false, null);
        }
    }
}
