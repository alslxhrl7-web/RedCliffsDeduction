using System.Collections.Generic;
namespace RedCliffMystery.Investigation
{
    public sealed partial class InvestigationSession
    {
        void ShowOrderReportFeedback()
        {
            var established = new List<string>();
            if (OrderReport.Has(OrderReportProof.Difference | OrderReportProof.Original)) established.Add("회수본과 승인된 원명령의 차이");
            if (OrderReport.Has(OrderReportProof.Submission)) established.Add("한진의 변경물 제출");
            if (OrderReport.Has(OrderReportProof.Intent)) established.Add("거절 답신 실제 수령 뒤 제출한 순서");
            if (OrderReport.Has(OrderReportProof.Concealment)) established.Add("전달자의 은닉과 회수 경위");
            var missing = new List<string>();
            if (OrderReport.suspect == 0) missing.Add("변경 책임자에 대한 결론을 유보했다.");
            if (OrderReport.suspect >= 2) missing.Add("다른 행위의 책임을 군령 변경의 책임으로 연결했다.");
            string[] labels = { "내용 불일치", "승인된 원명령", "변경물 제출", "답신 수령과 제출 순서", "배치 영향", "은닉·회수 경위" };
            var available = OrderFinalReport.Available(OrderState);
            for (int i = 0; i < labels.Length && missing.Count < 2; i++) {
                var bit = (OrderReportProof)(1 << i);
                if (!OrderReport.Has(bit)) missing.Add(labels[i] + ((available & bit) != 0 ? ": 확보했지만 보고에 제출하지 않았다." : ": 입증이 남아 있다."));
            }
            string field = OrderReport.HoldsOrder ? "제17호 및 대체 재발행 중지." : "군령 중지를 확정하지 못했다.";
            field += OrderReport.HoldsOrder && OrderReport.RestoresDeployment ? " 강 입구 배치 복원." : " 배치 복원은 미완료.";
            OrderFinalModal("보고에서 성립한 판단", "밝힌 사실\n" + (established.Count == 0 ? "유효한 규명 없음" : string.Join(" / ", established))
                + "\n\n남은 연결\n" + (missing.Count == 0 ? "핵심 연결은 갖춰졌다." : string.Join("\n", missing))
                + "\n\n현장 결과\n" + field);
            view.AddChoice("엔딩으로", ShowOrderEnding);
        }
    }
}
