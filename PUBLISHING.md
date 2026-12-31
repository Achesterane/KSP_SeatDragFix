# 发布清单 / Publishing checklist

发布前需替换的占位符：
- `YOUR_GITHUB_USER`：你的 GitHub 用户名 —— 在 `GameData/SeatDragFix/SeatDragFix.version`（3 处）和 `netkan/SeatDragFix.netkan`（3 处）
- `YOUR_NAME`：作者名 —— 在 `netkan/SeatDragFix.netkan`

> 注意：`GameData/SeatDragFix/SeatDragFix.version` 会被打进发布 zip，改完用户名后 zip 的 size / hash 会变化，
> 必须重新运行 `build.bat` 并用新的 hash 更新 `netkan/SeatDragFix.netkan`（当前 netkan 里的 hash 对应占位符版本）。

## 1. GitHub 仓库
1. 新建仓库 `KSP_SeatDragFix`（公开，MIT）
2. 把本目录内容推上去（至少 `GameData/`、`src/`、`netkan/`、`LICENSE`、`README.md`、`build.bat`）
3. 替换上面的占位符后重新运行 `build.bat`，用 `python -c "import hashlib;d=open(r'dist/SeatDragFix-1.0.0.zip','rb').read();print(len(d),hashlib.sha1(d).hexdigest(),hashlib.sha256(d).hexdigest())"` 取得新 size/hash 并更新 netkan
4. 创建 Release，tag `v1.0.0`，把 `dist\SeatDragFix-1.0.0.zip` 作为附件上传

## 2. SpaceDock（CKAN 常用来源，可选，推荐）
- 登录 spacedock.info → 上传 `dist\SeatDragFix-1.0.0.zip` → 游戏选 Kerbal Space Program → 版本填 1.12.5（或 1.12.x）→ License 选 MIT → 填描述/主页
- 上传后记下 mod id，可改用 SpaceDock 版 netkan（`"$kref": "#/ckan/spacemod/<id>"`），之后版本更新全自动
- 如果改用 `$kref`，可以删掉 netkan 里的 `download` / `download_size` / `download_hash` 字段

## 3. 提交 CKAN（NetKAN）
1. Fork `KSP-CKAN/NetKAN`
2. 在 `NetKAN/` 下加入 `netkan/SeatDragFix.netkan`（替换好用户名；如用直链还需更新 hash/size）
3. 提交 PR；CI 会校验安装规则和依赖（本模组依赖 `Harmony2`）
4. 合并后即可 `ckan install SeatDragFix` 搜到

## 4. 升级版本时
- 改 `src/AssemblyInfo.cs`、`GameData/SeatDragFix/SeatDragFix.version`、`build.bat` 里的 `VERSION`
- 重跑 `build.bat`，更新 `SeatDragFix.netkan` 的 `version` / `download` / `download_size` / `download_hash`（或改用 `$kref` 自动获取）
- GitHub 发新 Release、SpaceDock 传新 zip

## 本地测试
- `build.bat` 会把 DLL 编到 `GameData\SeatDragFix\SeatDragFix.dll` 并打包 `dist\SeatDragFix-1.0.0.zip`
- 把 `GameData\SeatDragFix\` 复制到 `D:\steam\SteamApps\common\Kerbal Space Program\GameData\SeatDragFix\`
- 进游戏后检查 `KSP.log`：
  - `[SeatDragFix] Harmony patches applied (v2)`
  - 座椅上的 Kerbal 进入关闭整流罩时会打印 `[SeatDragFix] kerbalEVA part '...' parent='...' parentShielded=True applied=True`
  - 如果诊断行是 `parentShielded=False`，说明该座椅本身没被整流罩判定为包裹，需要另查该 craft 的结构
- 修复机制：Harmony Prefix/Postfix 挂在 `FlightIntegrator.UpdateAerodynamics(Part)`；**不要**改回只挂 `Part.get_ShieldedFromAirstream` 的方案（Mono JIT 会内联该 getter，实测无效）
