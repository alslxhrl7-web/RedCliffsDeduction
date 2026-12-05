using System;
namespace RedCliffMystery.Investigation
{
    public sealed partial class InvestigationSession
    {
        public const string ReplyBefore = "답신 수령이 먼저";
        public const string ReplyAfter = "완성물 반납이 먼저";
        public const string ReplyDispatch = "승인 측 발송 기록";
        public const string ReplyReceipt = "한진의 수령 기록";
        public const string ReplyWitnessChoice = "담당자의 직접 전달 진술";
        public const string ReplyCheck = "비교 결과 확인";
        string ReplyEvidenceName => OrderState.replyEvidence == 1 ? ReplyDispatch : OrderState.replyEvidence == 2 ? ReplyReceipt : OrderState.replyEvidence == 3 ? ReplyWitnessChoice : "선택하지 않음";
        public void ShowOrderReplyOrder()
        {
            bool done = HasFollowUp(OrderFollowUpFact.Knowing);
            string left = HasFollowUp(OrderFollowUpFact.Rejection)
                ? "[거절 회신]\n강 입구 유지를 바꾸지 않는다.\n내용 보존 재작성만 진행하라."
                : "[거절 회신]\n아직 확보하지 않았다.";
            string right = HasFollowUp(OrderFollowUpFact.Submitted)
                ? "[확인한 제출]\n한진이 반납한 완성물.\n지시: 감시선 본진 철수."
                : "[제출 경위]\n아직 입증하지 않았다.";
            if (HasFollowUp(OrderFollowUpFact.Delivery))
                right += "\n\n[수령 기록]\n답신 전달·수령 표시 다음 항목에 완성물 반납.";
            else if (HasFollowUp(OrderFollowUpFact.DeliveryWitness))
                right += "\n\n[직접 전달 진술]\n답신을 건넨 뒤 완성물을 받았다.";
            OrderModal("3 / 3 · 답신과 제출의 순서", left + "\n\n" + right);
            if (done)
            {
                view.AddChoice("기록한 판단 확인", () => {
                    OrderModal("순서에서 확인한 사실과 판단", "확인: 거절 답신이 실제 전달된 뒤, 한진이 그와 반대되는 철수 본문을 제출했다.\n\n판단: 승인 위반을 알고 제출했다는 근거가 된다. 수령 사실만으로 읽은 심리 상태나 적과의 내통까지 단정하지 않는다.");
                    view.AddChoice("수첩으로", ShowOrderFollowUp);
                });
            }
            else
            {
                view.AddChoicePair(ReplyBefore, () => SelectReplyOrder(1), ReplyAfter, () => SelectReplyOrder(2));
                view.AddChoicePair("순서를 뒷받침할 자료 선택", ShowReplyEvidence, ReplyCheck, CheckReplyReasoning);
            }
            view.AddChoicePair("비교 도움말", ShowReplyHint, "수첩으로", ShowOrderFollowUp);
            view.SetFooterHint(done ? "기록한 판단 · 재열람 무료" : "초안: " + (OrderState.replyOrder == 1 ? ReplyBefore : OrderState.replyOrder == 2 ? ReplyAfter : "순서 미선택") + " / 근거: " + ReplyEvidenceName);
            view.ShowEvidencePair(left, right);
        }
        void SelectReplyOrder(int order)
        {
            OrderState.replyOrder = order;
            ShowOrderReplyOrder(); AutoSaveProgress();
        }
        void ShowReplyEvidence()
        {
            OrderModal("순서를 뒷받침할 자료", "확보한 자료를 다시 읽고, 한진에게 실제로 전달된 때와 반납의 선후를 뒷받침할 근거를 연결한다. 선택만으로 판단이 확정되지는 않는다.");
            if (HasFollowUp(OrderFollowUpFact.Rejection)) view.AddChoice(ReplyDispatch, () => SelectReplyEvidence(1));
            if (HasFollowUp(OrderFollowUpFact.Delivery)) view.AddChoice(ReplyReceipt, () => SelectReplyEvidence(2));
            if (HasFollowUp(OrderFollowUpFact.DeliveryWitness)) view.AddChoice(ReplyWitnessChoice, () => SelectReplyEvidence(3));
            view.AddChoice("비교로", ShowOrderReplyOrder);
        }
        void SelectReplyEvidence(int source)
        {
            OrderState.replyEvidence = source;
            string text = source == 1 ? RejectionReply : source == 2 ? ReplyDelivery : ReplyWitness;
            OrderModal(ReplyEvidenceName, text);
            PlaytestObserver.SourceRead(ReplyEvidenceName);
            view.AddChoice("이 자료를 연결하고 비교로", ShowOrderReplyOrder);
            AutoSaveProgress();
        }
        void CheckReplyReasoning()
        {
            string problem = OrderState.ReplyDraftIssue;
            PlaytestObserver.Judgment(3, "순서 " + OrderState.replyOrder + " / 자료 " + OrderState.replyEvidence,
                OrderState.CanOrderReply && HasOrder(OrderFact.Verified), problem == null);
            if (problem != null) { FollowFeedback(problem, ShowOrderReplyOrder); return; }
            FollowRecord(OrderFollowUpFact.Sequence | OrderFollowUpFact.Knowing, "답신 수령과 제출 순서 입증", "", ShowOrderFollowUp);
            AutoSaveProgress();
        }
        void ShowReplyHint()
        {
            OrderState.replyHint = Math.Min(3, OrderState.replyHint + 1);
            string hint = OrderState.replyHint == 1 ? "회신을 보냈다는 사실과 한진이 받았다는 사실은 구분해야 한다."
                : OrderState.replyHint == 2 ? "확보한 수령 표시 또는 직접 전달 진술에서, 완성물 반납이 앞인지 뒤인지 살펴보자."
                : OrderState.CanOrderReply ? "확보한 수령 기록·진술에는 답신 전달 다음에 완성물 반납이 나온다. 거절된 변경 내용과 반납물의 지시를 함께 비교하자."
                : "현재 자료로 실제 수령과 반납의 순서를 확정할 수 없다. 발송 이후의 인계 경위를 더 확인하자.";
            OrderModal("비교 도움말 " + OrderState.replyHint + " / 3", hint);
            view.AddChoice("비교로", ShowOrderReplyOrder);
            if (OrderState.replyHint < 3) view.AddChoice("다음 도움말", ShowReplyHint);
            AutoSaveProgress();
        }
    }
}
