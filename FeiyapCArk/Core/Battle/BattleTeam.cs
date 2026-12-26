namespace FeiyapCArk.Core.Battle;

public sealed class BattleTeam
{
    public bool IsAlly { get; }
    public BattleSystem Battle { get; }

    public List<BattleChar> Chars { get; } = new();
    public List<BattleChar> AliveChars => Chars.Where(c => !c.IsDead && !c.IsDummy).ToList();

    public List<Skill> Skills { get; } = new();          // Hand (max 10)
    public List<Skill> SkillsDeck { get; } = new();      // Draw pile
    public List<Skill> SkillsUsedDeck { get; } = new();  // Discard pile
    public List<Skill> SkillsExcept { get; } = new();    // Exiled pile

    public int MaxHandSize { get; set; } = 10;
    public int MaxAP { get; set; } = 5;
    public int AP { get; set; } = 5;
    public int WaitCount { get; set; } = 1;              // Exchange / redraw charges per turn
    public int TurnActionNum { get; set; }
    public int UsedDeckToDeckNum { get; set; }
    public int PartyBarrierHP { get; set; }

    public BattleChar DummyChar { get; }

    public BattleTeam(bool isAlly, BattleSystem battle)
    {
        IsAlly = isAlly;
        Battle = battle;
        DummyChar = new BattleChar
        {
            Key = isAlly ? "AllyDummy" : "EnemyDummy",
            Name = isAlly ? "露西" : "敌方系统",
            IsDummy = true,
            Battle = battle,
            MyTeam = this
        };
    }

    public void ShuffleDeck()
    {
        for (int i = SkillsDeck.Count - 1; i > 0; i--)
        {
            int j = Battle.Rng.Next(i + 1);
            (SkillsDeck[i], SkillsDeck[j]) = (SkillsDeck[j], SkillsDeck[i]);
        }
    }

    public void UsedDeckToDeck()
    {
        if (SkillsUsedDeck.Count == 0) return;
        SkillsDeck.AddRange(SkillsUsedDeck);
        SkillsUsedDeck.Clear();
        ShuffleDeck();
        UsedDeckToDeckNum++;

        foreach (var h in Battle.IReturnAll<IP_UsedDeckToDeck>())
            h.UsedDeckToDeck();

        Battle.Log($"牌库重洗（第 {UsedDeckToDeckNum} 次）。");
    }

    public Skill? DrawOne()
    {
        if (Skills.Count >= MaxHandSize)
        {
            Battle.Emit(new BattleEvent(BattleEventType.TextPopup, DummyChar, "手牌已满"));
            return null;
        }
        if (SkillsDeck.Count == 0)
        {
            UsedDeckToDeck();
            if (SkillsDeck.Count == 0) return null;
        }

        // Skip dead character skills if needed (or draw normal)
        Skill? drawn = SkillsDeck.FirstOrDefault(s => s.IsLucySkill || !s.Master.IsDead);
        if (drawn == null) return null;

        SkillsDeck.Remove(drawn);
        Skills.Add(drawn);
        foreach (var ext in drawn.AllExtendeds) ext.HandInit();
        return drawn;
    }

    public List<Skill> Draw(int count = 1)
    {
        var result = new List<Skill>();
        for (int i = 0; i < count; i++)
        {
            var s = DrawOne();
            if (s != null) result.Add(s);
            else break;
        }
        return result;
    }

    public Skill? CharacterDraw(BattleChar targetChar)
    {
        if (Skills.Count >= MaxHandSize) return null;
        if (SkillsDeck.Count == 0) UsedDeckToDeck();

        var found = SkillsDeck.FirstOrDefault(s => s.Master == targetChar);
        if (found == null)
        {
            UsedDeckToDeck();
            found = SkillsDeck.FirstOrDefault(s => s.Master == targetChar);
        }
        if (found == null) return null;

        SkillsDeck.Remove(found);
        Skills.Add(found);
        foreach (var ext in found.AllExtendeds) ext.HandInit();
        return found;
    }

    public bool AddToHand(Skill skill, bool isTemp = true)
    {
        if (Skills.Count >= MaxHandSize) return false;
        skill.IsCreatedInBattle = isTemp;
        skill.MyTeam = this;
        Skills.Add(skill);
        foreach (var ext in skill.AllExtendeds) ext.HandInit();
        return true;
    }

    public void DiscardSkill(Skill skill, bool except = false)
    {
        Skills.Remove(skill);
        if (except || skill.Except)
        {
            SkillsExcept.Add(skill);
            foreach (var h in Battle.IReturnAll<IP_OnSkillExcept>())
                h.OnSkillExcept(skill);
            return;
        }
        if (skill.EffectiveDisposable || skill.IsCreatedInBattle)
            return;
        SkillsUsedDeck.Add(skill);
    }

    public bool ExchangeSkill(Skill handSkill)
    {
        if (WaitCount <= 0) return false;
        if (!Skills.Contains(handSkill)) return false;
        if (handSkill.MySkill.NotChuck) return false;

        WaitCount--;
        Skills.Remove(handSkill);
        if (!handSkill.EffectiveDisposable && !handSkill.IsCreatedInBattle)
            SkillsUsedDeck.Add(handSkill);

        DrawOne();
        Battle.Log($"交换手牌「{handSkill.Name}」，抽取了 1 张新技能。");
        return true;
    }
}
