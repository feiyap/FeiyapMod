using System;
using ChronoArkATBCoop.Core;
using ChronoArkATBCoop.UI;
using Steamworks;
using UnityEngine;

namespace ChronoArkATBCoop.Net
{
    /// <summary>
    /// 战斗权威指令执行协调器：负责将房主审核通过的战斗指令在所有客户端确定性重放
    /// </summary>
    public class BattleSyncCoordinator
    {
        private readonly HostAuthorityRouter _router;

        public BattleSyncCoordinator(HostAuthorityRouter router)
        {
            _router = router;
            _router.OnApprovedCommandExecute += HandleApprovedCommand;
            _router.OnFullResyncReceived += CoopSaveSyncService.ApplyReceivedSnapshot;
        }

        private void HandleApprovedCommand(NetEnvelope env)
        {
            if (env == null) return;

            switch (env.Type)
            {
                case NetMsgType.RequestResync:
                    if (_router.IsHost)
                    {
                        CoopSaveSyncService.BroadcastHostFullSnapshot(new CSteamID(env.SenderSteamId));
                    }
                    break;

                case NetMsgType.CmdPlaySkill:
                    ExecutePlaySkill(NetCodec.FromJson<CmdPlaySkillPayload>(env.PayloadJson));
                    break;

                case NetMsgType.CmdDelay:
                    if (AtbBattleController.Instance != null)
                    {
                        AtbBattleController.Instance.ExecuteDelayApproved();
                    }
                    break;

                case NetMsgType.CmdToggleReady:
                    CmdReadyPayload rp = NetCodec.FromJson<CmdReadyPayload>(env.PayloadJson);
                    if (rp != null && AtbBattleController.Instance != null)
                    {
                        AtbBattleController.Instance.ExecuteReadyApproved(rp.ActorSlot, rp.Ready);
                    }
                    break;

                case NetMsgType.CmdExchange:
                    ExecuteExchange(NetCodec.FromJson<CmdExchangePayload>(env.PayloadJson));
                    break;

                case NetMsgType.CmdPopupChoice:
                    ExecutePopupChoice(NetCodec.FromJson<CmdPopupChoicePayload>(env.PayloadJson));
                    break;

                case NetMsgType.AtbStepSync:
                    AtbStepSyncPayload step = NetCodec.FromJson<AtbStepSyncPayload>(env.PayloadJson);
                    if (step != null && AtbBattleController.Instance != null && !_router.IsHost)
                    {
                        AtbBattleController.Instance.EnqueueHostAtbStep(step);
                    }
                    break;
            }
        }

        private void ExecutePlaySkill(CmdPlaySkillPayload cmd)
        {
            BattleSystem bs = BattleSystem.instance;
            AtbBattleController ctrl = AtbBattleController.Instance;
            if (cmd == null || bs == null || ctrl == null) return;

            Skill skill = ResolveSkill(bs, cmd);
            if (skill == null)
            {
                Debug.LogWarning($"[ChronoArkATBCoop] 重放 CmdPlaySkill 未找到技能: key={cmd.SkillKey}, handIdx={cmd.HandIndex}, basic={cmd.IsBasicSkill}");
                return;
            }

            bs.SelectedSkill = skill;
            bs.ActionAlly = skill.Master as BattleAlly;

            switch (cmd.TargetKind)
            {
                case NetTargetKind.Enemy:
                    if (bs.EnemyList != null && cmd.TargetIndex >= 0 && cmd.TargetIndex < bs.EnemyList.Count)
                    {
                        bs.SkillTargetAdd(bs.EnemyList[cmd.TargetIndex]);
                    }
                    break;

                case NetTargetKind.Ally:
                    if (bs.AllyList != null && cmd.TargetIndex >= 0 && cmd.TargetIndex < bs.AllyList.Count)
                    {
                        bs.SkillTargetAdd(bs.AllyList[cmd.TargetIndex]);
                    }
                    break;

                case NetTargetKind.HandSkill:
                    if (bs.AllyTeam != null && bs.AllyTeam.Skills != null && cmd.TargetIndex >= 0 && cmd.TargetIndex < bs.AllyTeam.Skills.Count)
                    {
                        bs.SkillTargetAdd(bs.AllyTeam.Skills[cmd.TargetIndex]);
                    }
                    else
                    {
                        bs.SkillTargetAdd(skill);
                    }
                    break;

                default:
                    bs.SkillTargetAdd(skill);
                    break;
            }
        }

        private Skill ResolveSkill(BattleSystem bs, CmdPlaySkillPayload cmd)
        {
            if (cmd.IsBasicSkill)
            {
                if (bs.AllyList != null && cmd.ActorSlot >= 0 && cmd.ActorSlot < bs.AllyList.Count)
                {
                    BattleAlly ally = bs.AllyList[cmd.ActorSlot];
                    if (ally != null && ally.MyBasicSkill != null)
                    {
                        return ally.MyBasicSkill.buttonData;
                    }
                }
                return null;
            }

            if (bs.AllyTeam == null || bs.AllyTeam.Skills == null) return null;

            if (cmd.HandIndex >= 0 && cmd.HandIndex < bs.AllyTeam.Skills.Count)
            {
                Skill candidate = bs.AllyTeam.Skills[cmd.HandIndex];
                if (candidate != null && (string.IsNullOrEmpty(cmd.SkillKey) ||
                    (candidate.MySkill != null && candidate.MySkill.KeyID == cmd.SkillKey)))
                {
                    return candidate;
                }
            }

            // 索引偏移兜底按 SkillKey 检索
            if (!string.IsNullOrEmpty(cmd.SkillKey))
            {
                for (int i = 0; i < bs.AllyTeam.Skills.Count; i++)
                {
                    Skill s = bs.AllyTeam.Skills[i];
                    if (s != null && s.MySkill != null && s.MySkill.KeyID == cmd.SkillKey)
                    {
                        return s;
                    }
                }
            }

            return null;
        }

        private void ExecuteExchange(CmdExchangePayload cmd)
        {
            BattleSystem bs = BattleSystem.instance;
            if (cmd == null || bs == null || bs.AllyTeam == null || bs.AllyTeam.Skills == null) return;

            Skill target = null;
            if (cmd.HandIndex >= 0 && cmd.HandIndex < bs.AllyTeam.Skills.Count)
            {
                target = bs.AllyTeam.Skills[cmd.HandIndex];
            }
            if (target == null && !string.IsNullOrEmpty(cmd.SkillKey))
            {
                target = bs.AllyTeam.Skills.Find(s => s != null && s.MySkill != null && s.MySkill.KeyID == cmd.SkillKey);
            }

            if (target != null && target.MyButton != null)
            {
                target.MyButton.UseWaste();
            }
        }

        private void ExecutePopupChoice(CmdPopupChoicePayload cmd)
        {
            if (cmd == null) return;
            if (cmd.PopupKind == "SelectSkillList")
            {
                SelectSkillList popup = UnityEngine.Object.FindObjectOfType<SelectSkillList>();
                if (popup != null && popup.Align != null)
                {
                    SkillButton[] buttons = popup.Align.GetComponentsInChildren<SkillButton>();
                    if (buttons != null && cmd.OptionIndex >= 0 && cmd.OptionIndex < buttons.Length && buttons[cmd.OptionIndex] != null)
                    {
                        buttons[cmd.OptionIndex].Click();
                        return;
                    }
                }
                if (SelectSkillList.ButtonList != null && cmd.OptionIndex >= 0 && cmd.OptionIndex < SelectSkillList.ButtonList.Count)
                {
                    Skill s = SelectSkillList.ButtonList[cmd.OptionIndex];
                    if (s != null && s.MyButton != null)
                    {
                        s.MyButton.Click();
                    }
                }
            }
        }
    }
}
