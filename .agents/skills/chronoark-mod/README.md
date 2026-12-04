# Chrono Ark Mod Skill

超时空方舟角色模组 Skill。流程是发现路径、建立索引、查询现成实现，再按数据目录和 C# 工程生成角色空壳。

```powershell
Copy-Item config.example.json config.json
pwsh -File scripts/discover-roots.ps1
pwsh -File scripts/build-index.ps1
pwsh -File scripts/query-index.ps1 -Type api -Keyword "IP_Hit"
pwsh -File scripts/create-character.ps1 -Name "Example" -DisplayName "示例" -Role Role_DPS
```

`config.json`、`cache/` 只属于本机。发布 Skill 时不要带上它们，也不要带反编译源码。
