# 设施界面修复 · Facility UI Fix

《逃离鸭科夫》（Escape from Duckov）的一个纯 UI 修复模组。

原版里，基地的**比特币矿机、陈列柜、枪械展示架**以及摆出来的**假人**，界面下半部分会互相挤压：
展位/显卡插槽的容器高度被写死，第二、三行会被裁掉；物品格又和展位共用一个滚动条，
导致"想看的格子看不到，能滚的区域又只滚一点点"。本模组把这几处重新排版。

![预览](FacilityUIFix/preview.png)

## 修复内容

| 设施 | 原版问题 | 修复后 |
| --- | --- | --- |
| 比特币矿机 | "取置位"显卡槽区只有 12 px 高，12 个槽只露出第一行 | 槽位区按网格实际高度撑开（3 列 × 4 行），12 个显卡槽全部可见 |
| 陈列柜 | 12 个展位第三行被裁，展位与物品格共用滚动 | 展位 4 列 × 3 行全部显示；物品区独立滚动条 |
| 枪械展示架 | 同陈列柜 | 同上 |
| 假人 1 号 | 7 个装备位被裁 | 枪械 ×2、近战、头部、身体、面部、耳机全部显示 |

细节：

- 展位/槽位不再随物品区一起滚走，固定在面板顶部；
- 物品区单独一个 `ScrollRect` + 遮罩 + 右侧滚动条（样式沿用原面板，自动隐藏）；
- 顶部留白、展位与物品区间距、底部留白可配置（见下）。

## 安装

### 方式一：手动安装（本地）

1. 关闭游戏；
2. 把 `FacilityUIFix` 整个文件夹复制到：

   ```
   <游戏目录>\Duckov_Data\Mods\FacilityUIFix\
   ```

   复制完成后应存在 `FacilityUIFix.dll`、`info.ini`、`FacilityUIFix.json`、`preview.png`；
3. 启动游戏，在模组管理器里启用「设施界面修复」（或确认已自动启用）；
4. 打开上述任一设施即可看到效果。

> 游戏本体目录通常为 `.../steamapps/common/Escape from Duckov`。

### 方式二：创意工坊

[设施界面修复 — Steam 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3849463462)

订阅后由 Steam 自动下载，游戏启动时自动加载，无需手动放置文件。

## 配置

与 `FacilityUIFix.dll` 同目录的 `FacilityUIFix.json`（首次运行会自动生成）：

```json
{
  "topInset": 16.0,
  "gap": 18.0,
  "bottomInset": 16.0,
  "verbose": false
}
```

| 字段 | 含义 | 默认值 |
| --- | --- | --- |
| `topInset` | 面板顶部到展位第一行的留白（UI 单位） | `16` |
| `gap` | 展位区与下方物品区的间距 | `18` |
| `bottomInset` | 物品区底部到面板底边的留白 | `16` |

- 三个留白数值范围 0 ~ 200，超出会被夹取；
- 只影响陈列柜 / 枪械展示架 / 假人三种界面；
- 改完保存，重启游戏（或重新进入基地场景）生效；
- 若 JSON 写坏，模组会退回默认值并在 `Player.log` 里输出一条警告，不会影响游戏启动；
- 加载成功时固定输出一条 `[FacilityUIFix] v1.0.0 加载成功…`，可据此确认模组是否生效；
- 除这条加载信息外，运行期只记录错误/警告，不会持续写 `Player.log`；排查布局问题时可把 `verbose` 设为 `true`，会额外输出每次打开界面时的槽位高度、滚动区高度等一行摘要。

## 兼容性

- 游戏版本：**2.3.30**（Steam）实测通过；其它版本未验证，但只涉及 UI 层级，风险较低；
- **不依赖 Harmony**，不修改任何游戏 DLL，不写入存档数据，只调整打开界面时的临时 UI 结构；
- 与"修改 `ShowcaseView` / `BitcoinMinerView` 预制体或在其上再叠一层布局"的模组可能互相覆盖，遇到请只保留一个；
- 与背包、仓库、物品信息类模组无冲突（它们操作的是 `InventoryDisplay` 内容，本模组只改外层容器）。

## 已知限制

- 物品区顶部的「物品 (0/60)」标题条在滚动区内部，会跟随列表一起滚动（原版结构如此）；
- 假人没有 60 格物品栏，因此下方区域保持空白，这是原版设计；
- 选中物品后在左侧详情面板里的 5 个插槽沿用原版布局，本次未改动；
- 矿机是"撑高槽位区"而非给槽位加滚动（槽位数量固定为 12，撑高后无需滚动）。

## 从源码构建

```bash
# 需要 .NET SDK（netstandard2.1 目标）与游戏本体
dotnet build src/FacilityUIFix.csproj -c Release
```

`src/FacilityUIFix.csproj` 中的 `DuckovPath` 指向你的游戏目录，请按实际情况修改：

```xml
<DuckovPath>C:\\SteamLibrary\\steamapps\\common\\Escape from Duckov</DuckovPath>
```

产物为 `bin/Release/netstandard2.1/FacilityUIFix.dll`，复制到模组文件夹即可。
工程遵循社区规范：`netstandard2.1`、关闭隐式 using、引用游戏程序集时 `Private=false`（不复制游戏 DLL）。

## 目录结构

```
FacilityUIFix/
├── FacilityUIFix/            # 直接复制到 Duckov_Data/Mods/ 的内容
│   ├── FacilityUIFix.dll
│   ├── FacilityUIFix.json    # 可配置留白
│   ├── info.ini
│   └── preview.png
├── src/                      # 源码（C#，netstandard2.1）
│   ├── FacilityUIFix.csproj
│   ├── ModBehaviour.cs       # 模组入口
│   ├── Fixer.cs              # 监听界面打开事件
│   ├── ShowcaseFix.cs        # 陈列柜 / 枪械展示架 / 假人
│   ├── MinerFix.cs           # 比特币矿机
│   ├── LayoutMath.cs         # 按网格实测所需高度
│   ├── Refl.cs               # 读取游戏私有字段
│   └── Config.cs             # JSON 配置
├── .gitignore
├── LICENSE
└── README.md
```

## 版本历史

- **1.0.0** — 首个版本：修复四个设施的槽位裁切，物品区独立滚动，留白可配置；日志默认只输出错误/警告。

## 许可

MIT License。可自由修改、再分发；转载/整合请保留出处与作者信息。

## 反馈

遇到布局错位请附上：
1. 游戏版本号；
2. 出问题的设施与截图；
3. `%USERPROFILE%\AppData\LocalLow\TeamSoda\Duckov\Player.log` 中带 `[FacilityUIFix]` 的几行。
