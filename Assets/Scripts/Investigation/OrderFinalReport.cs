using System;
using System.IO;

namespace RedCliffMystery.Investigation
{
    // Access is background context, not proof of alteration or intent.
    [Flags] public enum OrderReportProof { None = 0, Difference = 1, Original = 2, Submission = 4, Intent = 8, Impact = 16, Concealment = 32, AccessRecord = 64 }
    public enum OrderReportEnding { Bad, Normal, True }
    [Serializable]
    public sealed class OrderFinalReport
    {
        public const int EvidenceSetMask = 63;
        public int stage, suspect, proofs, action;
        public bool fromNaval, fromSupply, fromCommand;
        public OrderFinalReport Copy() => new OrderFinalReport { stage = stage, suspect = suspect, proofs = proofs, action = action, fromNaval = fromNaval, fromSupply = fromSupply, fromCommand = fromCommand };
        public bool Has(OrderReportProof proof) => ((OrderReportProof)proofs & proof) == proof;
        public static OrderReportProof Available(OrderInvestigationState state)
        {
            var result = OrderReportProof.None;
            if (state.Has(OrderFact.Compared)) result |= OrderReportProof.Difference;
            if (state.Has(OrderFact.Verified)) result |= OrderReportProof.Original;
            if (state.HasFollowUp(OrderFollowUpFact.Submitted)) result |= OrderReportProof.Submission;
            if (state.HasFollowUp(OrderFollowUpFact.Knowing)) result |= OrderReportProof.Intent;
            if (state.Has(OrderFact.Map)) result |= OrderReportProof.Impact;
            if (state.Has(OrderFact.Recovered | OrderFact.StorageTrail)) result |= OrderReportProof.Concealment;
            if (state.Has(OrderFact.Dispatch)) result |= OrderReportProof.AccessRecord;
            return result;
        }
        public void Validate(OrderInvestigationState state)
        {
            if (stage < 0 || stage > 2 || suspect < 0 || suspect > 6 || action < 0 || action > 3 || proofs < 0 || proofs > 127
                || (proofs & ~(int)Available(state)) != 0)
                throw new InvalidDataException("최종 보고에 확보하지 않은 근거나 잘못된 선택이 있습니다.");
        }
        public bool EvidenceComplete => (proofs & EvidenceSetMask) == EvidenceSetMask;
        public string DraftIssue => action == 0 ? "시행 조치를 아직 선택하지 않았다."
            : action == 3 && Has(OrderReportProof.Difference | OrderReportProof.Original)
                ? "보고한 원명령은 강 입구 유지인데, 요청은 회수본대로 철수다. 근거와 조치가 서로 어긋난다." : null;
        public bool RestoresDeployment => action == 1 && Has(OrderReportProof.Difference | OrderReportProof.Original | OrderReportProof.Impact);
        public bool HoldsOrder => (action == 1 || action == 2) && Has(OrderReportProof.Difference | OrderReportProof.Original);
        public OrderReportEnding Resolve(OrderInvestigationState state)
        {
            Validate(state);
            // Only explicitly submitted proof counts. Old interim-report flags never count.
            if (suspect >= 2 || (suspect == 1 && !Has(OrderReportProof.Submission | OrderReportProof.Intent))) return OrderReportEnding.Bad;
            bool alteration = Has(OrderReportProof.Difference | OrderReportProof.Original) || Has(OrderReportProof.Submission);
            if (!alteration) return OrderReportEnding.Bad;
            return suspect == 1 && EvidenceComplete && HoldsOrder && RestoresDeployment ? OrderReportEnding.True : OrderReportEnding.Normal;
        }
    }
}
