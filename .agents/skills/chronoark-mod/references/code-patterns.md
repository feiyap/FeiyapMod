# 代码模式

命名空间等于模组 id。注释用简体中文。需要签名时先查索引；索引没有方法体时再反编译 `Assembly-CSharp.dll`。

## 插件与定义

```csharp
[PluginConfig("{ModId}", "{ModId}", "0.1.0")]
public class {ModId}_Plugin : ChronoArkPlugin
{
    public override void Initialize()
    {
        this.harmony = new Harmony(this.GetGuid());
        this.harmony.PatchAll(Assembly.GetExecutingAssembly());
    }
}
```

`ModDefinition.ModItemKeysType` 返回 `typeof(ModItemKeys)`。

`ModItemKeys` 的字段名是种类前缀加键，值是键本身：`Buff_B_{ModId}_Mark = "B_{ModId}_Mark"`。

## 被动

被动只继承 `Passive_Char`。要在某个时机做事，再实现那个 `IP_*`。开战、回合开始、受伤可以写在被动上，也可以写在增益或技能扩展上，三者没有固定搭配。

```csharp
public class P_{ModId} : Passive_Char
{
    public override void Init()
    {
        base.Init();
        this.OnePassive = true;
    }
}
```

接口签名和写法见 [interfaces.md](interfaces.md)。

## 技能

数据能表达的伤害不要在 C# 里再结算一遍。

```csharp
public class S_{ModId}_0 : Skill_Extended
{
    public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
    {
        base.SkillUseSingle(SkillD, Targets);
    }
}
```

临时打出另一张牌：

```csharp
Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_{ModId}_1, this.BChar, this.BChar.MyTeam);
skill.PlusHit = true;
skill.FreeUse = true;
skill.NotCount = true;
```

## 增益

层数用 `BuffReturn` 和 `StackNum`。叠层是多次 `BuffAdd`。常驻数值写在 `PlusStat` / `PlusPerStat`，并在 `FixedUpdate` 里按当前层数重算。这些数值会由 `Misc.StatString` 自动变成说明里的一行（`PlusStat.DMGTaken` 会显示「受到伤害量 +N%」），`Description` 里不要再写同一句。对照表见 [localization-audio.md](localization-audio.md)。描述要随状态变化时重写 `DescExtended`，只返回属性表达不了的那句。

时机接口见 [interfaces.md](interfaces.md)。一张增益可以同时实现多个接口，也可以一个都不实现。

## Harmony

只有结算结果已经算完、增益接口改不到时才打补丁。例如闪避：给 `BattleChar.DodgeCheck` 写后缀，队友打来的攻击不改结果，原本就会闪的不重复处理，条件成立时把 `__result` 改成 true。

补丁类可以放在插件文件里。`Dispose` 里 `UnpatchSelf`。

## 工程

- 目标框架 `v4.7.2`，`ReferencePath` 指向 `ChronoArk_Data/Managed`。
- `Assembly-CSharp` 等游戏引用 `Private` 为 false。
- Harmony、MonoMod、Mono.Cecil 指向创意工坊 `3345774100/Assemblies`。
- 前置模组只在清单的 `Dependencies` 里声明。C# 要调用它时，再按那个模组的 DLL 加引用，`Private` 为 false。
- 新文件必须进 `Compile Include`。
- `CopyToModAssemblies` 把编译产物覆盖为模组 `Assemblies/{ModId}.dll`，并删除同目录其他 `{ModId}*.dll`。不要把临时文件名留在 `Assemblies`，也不要删除 `{ModId}.dll`。
