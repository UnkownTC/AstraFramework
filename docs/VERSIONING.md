# 版本策略

> 版本号是发布产物，不是开发进度条。日常提交不修改版本号；对外推送 / 发布时统一决定一次。

## 1. 什么时候 bump

- 本地提交、功能分支、合并到 `main`：**不 bump**。代码可以领先版本号。
- 对外发布（push `main` + tag / GitHub Release）：汇总上次 tag 以来的全部变更，按下表选择一个版本，更新全部版本落点后打 tag。
- 一个发布批次只 bump 一次；不因单个 commit 或单个 `BREAKING` 连续 bump。
- 发布前应先确认工作树干净；不要把未完成功能混进发布 tag。

## 2. 版本级别

| 级别 | 范围 | 示例 |
|---|---|---|
| `MAJOR` | 不兼容变更 | 删除 / 改名公开类型或成员；修改公开方法签名、参数或返回类型；给已有公开接口增加成员；删除枚举值；改变默认行为导致现有调用结果变化 |
| `MINOR` | 向后兼容的新能力 | 新增公开类型 / 方法 / 重载 / 可选参数；新增并列接口或基类；新增枚举值；新增功能 |
| `PATCH` | 无公开 API 变化 | 缺陷修复；内部重构；文档 / 注释；依赖更新不改变公开行为 |

## 3. 尽量用 MINOR，不要频繁 MAJOR

- 优先「新增」而不是「修改」：新增重载、新类型、并列接口；需要替换旧成员时先保留并标记过时，给出过渡期。
- **不要给已发布的公开接口直接加成员**；需要扩展时新建并列接口（例如 `ISpawnOnRoundStart : ISpawnDefinition`）或使用扩展方法 / 抽象基类。
- 内部重构、命名整理、注释调整不算 `MAJOR`，不要因为内部改动改公开签名。
- 破坏性变更集中到版本列车，攒批后一次 `MAJOR`；不要每个 breaking commit 都发版。
- 文档、构建脚本、README、示例等非 API 变更默认 `PATCH`，可并入下一次发布。
- 不确定时按「对现有使用方是否需要改代码」判断：需要改代码 → `MAJOR`；不需要且能直接用 → `MINOR`。

## 4. 发布检查单

1. `git status` 干净；用 `git log <上次tag>..HEAD --oneline` 汇总变更。
2. 判断级别：有任一 `MAJOR` → `MAJOR`；否则有 `MINOR` → `MINOR`；否则 `PATCH`。
3. 更新版本落点：
   - `Directory.Build.props` 的 `<Version>`
   - `src/Astra.Framework/AstraPlugin.cs` 的 `Version`
   - `src/Astra.Framework/Properties/AssemblyInfo.cs` 的 `AssemblyVersion` / `AssemblyFileVersion`
   - `docs/API.md` 手写头「适用版本」
   - `README.md` 版本徽章与「当前版本」
   - `docs/STANDARD.md` 版本基线
   - `CHANGELOG.md` 增加对应版本条目
4. 构建：`python tools/vsbuild.py src/Astra.Framework/Astra.Framework.csproj -p:Configuration=Release -p:Platform=x64 '-t:Restore;Build'`。
5. 文档：`dotnet run tools/ApiDoc.cs`，再 `dotnet run tools/ApiDoc.cs -- --check`。
6. 提交版本提交（如 `chore(release): X.Y.Z`），打 annotated tag `vX.Y.Z`，push `main` 与 tag，创建 GitHub Release（只附编译产物，不附依赖）。
7. 若任一步失败，回退版本修改，不发布半成品。

## 5. 当前状态

- 历史版本线：`8.0.0` 及更早的 tag 保留为历史；旧 GitHub Release 已按 0.1.0 发布要求清理，tag 不删除、不移动。
- 当前开发线自 2026-11-28 起重置为 `0.1.0`；工作区允许领先版本号，首个新线发布从 `0.1.0` 开始。
- 下一次发布按本文规则判断：有 `MAJOR` 变更 → 一次升 `MAJOR`；否则优先 `MINOR`。
