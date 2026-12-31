# 发布清单 / Publishing checklist

## 当前发布状态

- GitHub 仓库：https://github.com/Achesterane/KSP_SeatDragFix （公开，MIT，`main` 分支）
- Release：https://github.com/Achesterane/KSP_SeatDragFix/releases/tag/v1.0.0
  - 附件：`SeatDragFix-1.0.0.zip`（5849 字节）
  - SHA1：`5575e179d6d4c1c87cbea68cfff69f033330cd99`
  - SHA256：`9cc5160ceb267187f322133063a7dfc5f1829536ef6dfe9396f68164906c08ee`
- `GameData/SeatDragFix/SeatDragFix.version` 与 `netkan/SeatDragFix.netkan` 的
  `YOUR_GITHUB_USER` / `YOUR_NAME` 占位符均已替换为 `Achesterane`，netkan 的
  `download_size` / `download_hash` 已与上面的 zip 对齐。
- CKAN NetKAN：已 fork `KSP-CKAN/NetKAN`，分支 `add-SeatDragFix` 已提交
  `NetKAN/SeatDragFix.netkan`，**待手动创建 PR**：
  https://github.com/KSP-CKAN/NetKAN/compare/master...Achesterane:NetKAN:add-SeatDragFix?expand=1
  （自动创建 PR 时 GitHub API 返回 403，fine-grained token 无权在他人仓库开 PR）

## 1. 本地产出（已完成）

1. `build.bat` 编译 `src\SeatDragFix.cs` + `src\AssemblyInfo.cs`，把 DLL 写到
   `GameData\SeatDragFix\SeatDragFix.dll`，并复制 `LICENSE` / `README.md`，最后打包
   `dist\SeatDragFix-1.0.0.zip`（zip 根目录是 `GameData/`）
2. 计算 zip 的 size / sha1 / sha256 并同步到 `netkan/SeatDragFix.netkan`
3. 把 `GameData/SeatDragFix/` 复制到 KSP 的 `GameData\SeatDragFix\` 本地测试

> 注意：`GameData/SeatDragFix/SeatDragFix.version` 会被打进 zip，它的任何修改都会改变
> zip 的 size / hash。改完 `.version` 后必须重跑 `build.bat` 并用新 hash 更新 netkan。
> `build.bat` 每次重新编译 DLL 会改变 DLL 字节（PE 时间戳），同样会改变 zip hash。

## 2. GitHub 仓库与 Release（已完成）

1. 仓库 `Achesterane/KSP_SeatDragFix` 公开，分支 `main`
2. Release tag `v1.0.0`，附件 `dist\SeatDragFix-1.0.0.zip`（必须手动上传为 asset，
   GitHub 自动生成的 Source code zip 不算）
3. 下载地址需与 netkan 的 `download` 字段一致：
   `https://github.com/Achesterane/KSP_SeatDragFix/releases/download/v1.0.0/SeatDragFix-1.0.0.zip`

## 3. SpaceDock（可选，尚未上传）

- 登录 spacedock.info → 上传 `dist\SeatDragFix-1.0.0.zip` → 游戏选 Kerbal Space Program
  → 版本填 1.12.5（或 1.12.x）→ License 选 MIT → 填描述/主页
- 上传后记下 mod id，可改用 SpaceDock 版 netkan（`"$kref": "#/ckan/spacemod/<id>"`），
  之后版本更新全自动

## 4. CKAN 提交（待完成）

1. 打开上面的 compare 链接，点 **Create pull request**（title 可用 `Add SeatDragFix`）
2. 等待 CKAN 机器人校验（安装规则、依赖 `Harmony2`、下载 hash 等）
3. 合并后玩家即可 `ckan install SeatDragFix`
4. 之后若不想每次手改 hash，可删除 netkan 里 `download` / `download_size` / `download_hash`
   三个字段，改用 `"$kref": "#/ckan/github/Achesterane/KSP_SeatDragFix"`

## 5. 升级版本时

1. 改三处版本号：`src/AssemblyInfo.cs`、`GameData/SeatDragFix/SeatDragFix.version`、
   `build.bat` 里的 `VERSION`
2. 重跑 `build.bat`，用下面的命令重新计算 size / hash 并更新 `netkan/SeatDragFix.netkan`：
   `python -c "import hashlib;d=open(r'dist/SeatDragFix-1.0.0.zip','rb').read();print(len(d),hashlib.sha1(d).hexdigest(),hashlib.sha256(d).hexdigest())"`
3. GitHub 发新 tag（如 `v1.0.1`）并上传新 zip；SpaceDock 传新版本；NetKAN 提 PR 或等 `$kref` 自动获取

## 本地测试

- `build.bat` 会把 DLL 编到 `GameData\SeatDragFix\SeatDragFix.dll` 并打包
  `dist\SeatDragFix-1.0.0.zip`
- 把 `GameData\SeatDragFix\` 复制到 `D:\steam\SteamApps\common\Kerbal Space Program\GameData\SeatDragFix\`
- 进游戏后检查 `KSP.log`：
  - `[SeatDragFix] Harmony patches applied (v2)`
  - 座椅上的 Kerbal 进入关闭整流罩时会打印
    `[SeatDragFix] kerbalEVA part '...' parent='...' parentShielded=True applied=True`
  - 如果诊断行是 `parentShielded=False`，说明该座椅本身没被整流罩判定为包裹，需要另查该 craft 的结构
- 修复机制：Harmony Prefix/Postfix 挂在 `FlightIntegrator.UpdateAerodynamics(Part)`；
  **不要**改回只挂 `Part.get_ShieldedFromAirstream` 的方案（Mono JIT 会内联该 getter，实测无效）
